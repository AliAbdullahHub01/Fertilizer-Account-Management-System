using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class ProductionService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery(@"
                SELECT pb.batch_id, p.name AS Product, pb.finished_qty,
                       pb.labor_cost, pb.overhead_cost, pb.total_cogm, pb.date, pb.recorded_by
                FROM production_batches pb
                JOIN products p ON pb.product_id = p.product_id
                ORDER BY pb.date DESC");
        }

        public bool RecordBatch(ProductionBatch batch, out string error)
        {
            error = "";
            if (batch.FinishedQty <= 0) { error = "Finished quantity must be greater than zero."; return false; }
            if (batch.Materials == null || batch.Materials.Count == 0) { error = "Add at least one raw material."; return false; }

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Validate material stock and compute material costs
                        decimal totalMaterialCost = 0;
                        foreach (var line in batch.Materials)
                        {
                            DataTable mt = new DataTable();
                            using (SqlCommand cmd = new SqlCommand("SELECT current_qty, current_value FROM raw_materials WHERE material_id=@id", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", line.MaterialId);
                                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                                {
                                    da.Fill(mt);
                                }
                            }

                            if (mt.Rows.Count == 0)
                            {
                                error = "Material not found.";
                                trans.Rollback();
                                return false;
                            }
                            decimal qty = Convert.ToDecimal(mt.Rows[0]["current_qty"]);
                            decimal val = Convert.ToDecimal(mt.Rows[0]["current_value"]);
                            if (line.QuantityUsed > qty)
                            {
                                error = string.Format("Insufficient stock for material ID {0}. Available: {1:F2}", line.MaterialId, qty);
                                trans.Rollback();
                                return false;
                            }
                            decimal avgCost = qty > 0 ? val / qty : 0;
                            line.MaterialCost = avgCost * line.QuantityUsed;
                            totalMaterialCost += line.MaterialCost;
                        }

                        batch.TotalCogm = totalMaterialCost + batch.LaborCost + batch.OverheadCost;
                        string user = AuthManager.Instance.CurrentUser != null ? AuthManager.Instance.CurrentUser.Name : "System";

                        // Insert batch header
                        int batchId = -1;
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO production_batches (product_id,labor_cost,overhead_cost,finished_qty,total_cogm,date,recorded_by)
                              VALUES (@pid,@lc,@oc,@fq,@tc,@dt,@by);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@pid", batch.ProductId);
                            cmd.Parameters.AddWithValue("@lc", batch.LaborCost);
                            cmd.Parameters.AddWithValue("@oc", batch.OverheadCost);
                            cmd.Parameters.AddWithValue("@fq", batch.FinishedQty);
                            cmd.Parameters.AddWithValue("@tc", batch.TotalCogm);
                            cmd.Parameters.AddWithValue("@dt", batch.Date);
                            cmd.Parameters.AddWithValue("@by", user);
                            object res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                                batchId = Convert.ToInt32(res);
                        }

                        if (batchId < 0)
                        {
                            error = "Failed to insert production batch.";
                            trans.Rollback();
                            return false;
                        }

                        // Insert batch materials and deduct stock
                        foreach (var line in batch.Materials)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "INSERT INTO batch_materials (batch_id,material_id,quantity_used,material_cost) VALUES (@bid,@mid,@qu,@mc)", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@bid", batchId);
                                cmd.Parameters.AddWithValue("@mid", line.MaterialId);
                                cmd.Parameters.AddWithValue("@qu", line.QuantityUsed);
                                cmd.Parameters.AddWithValue("@mc", line.MaterialCost);
                                cmd.ExecuteNonQuery();
                            }

                            using (SqlCommand cmd = new SqlCommand(
                                @"UPDATE raw_materials SET current_qty   = current_qty - @qu,
                                                            current_value = current_value - @mc
                                  WHERE material_id=@mid", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@qu", line.QuantityUsed);
                                cmd.Parameters.AddWithValue("@mc", line.MaterialCost);
                                cmd.Parameters.AddWithValue("@mid", line.MaterialId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Add finished goods to product stock
                        using (SqlCommand cmd = new SqlCommand(
                            @"UPDATE products SET current_stock    = current_stock + @fq,
                                                  total_cost_value = total_cost_value + @tc
                              WHERE product_id=@pid", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@fq", batch.FinishedQty);
                            cmd.Parameters.AddWithValue("@tc", batch.TotalCogm);
                            cmd.Parameters.AddWithValue("@pid", batch.ProductId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();

                        AuditService.Instance.Log("INSERT", "production_batches", batchId, 
                            string.Format("Recorded production batch of {0:F2} qty for Product ID {1} (Total COGM: Rs. {2:N2})", batch.FinishedQty, batch.ProductId, batch.TotalCogm));

                        return true;
                    }
                    catch (Exception ex)
                    {
                        try { trans.Rollback(); } catch { }
                        error = ex.Message;
                        return false;
                    }
                }
            }
        }
    }
}
