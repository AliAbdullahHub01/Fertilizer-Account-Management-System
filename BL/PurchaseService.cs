using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class PurchaseService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery(@"
                SELECT p.purchase_id, v.name AS Vendor, m.name AS Material,
                       p.quantity, p.unit_cost, p.total_cost, p.date, p.invoice_no, p.recorded_by
                FROM purchases p
                JOIN vendors v ON p.vendor_id = v.vendor_id
                JOIN raw_materials m ON p.material_id = m.material_id
                ORDER BY p.date DESC");
        }

        public bool Add(PurchaseRecord pr, out string error)
        {
            error = "";
            if (pr.Quantity <= 0) { error = "Quantity must be greater than zero."; return false; }
            if (pr.UnitCost <= 0) { error = "Unit cost must be greater than zero."; return false; }
            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        pr.TotalCost = pr.Quantity * pr.UnitCost;
                        string user = AuthManager.Instance.CurrentUser != null ? AuthManager.Instance.CurrentUser.Name : "System";
                        int purchaseId;

                        // Insert purchase
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO purchases (vendor_id,material_id,quantity,unit_cost,total_cost,date,invoice_no,recorded_by)
                              VALUES (@vid,@mid,@qty,@uc,@tc,@dt,@inv,@by); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@vid", pr.VendorId);
                            cmd.Parameters.AddWithValue("@mid", pr.MaterialId);
                            cmd.Parameters.AddWithValue("@qty", pr.Quantity);
                            cmd.Parameters.AddWithValue("@uc", pr.UnitCost);
                            cmd.Parameters.AddWithValue("@tc", pr.TotalCost);
                            cmd.Parameters.AddWithValue("@dt", pr.Date);
                            cmd.Parameters.AddWithValue("@inv", (object)pr.InvoiceNo ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@by", user);
                            purchaseId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Update raw material stock using weighted average cost
                        using (SqlCommand cmd = new SqlCommand(
                            @"UPDATE raw_materials
                              SET current_qty   = current_qty + @qty,
                                  current_value = current_value + @tc
                              WHERE material_id = @mid", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@qty", pr.Quantity);
                            cmd.Parameters.AddWithValue("@tc", pr.TotalCost);
                            cmd.Parameters.AddWithValue("@mid", pr.MaterialId);
                            cmd.ExecuteNonQuery();
                        }

                        // Update vendor outstanding balance
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE vendors SET outstanding_balance = outstanding_balance + @tc WHERE vendor_id = @vid", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@tc", pr.TotalCost);
                            cmd.Parameters.AddWithValue("@vid", pr.VendorId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        
                        AuditService.Instance.Log("INSERT", "purchases", purchaseId, 
                            string.Format("Recorded purchase of {0:F2} qty of Material ID {1} from Vendor ID {2} (Total: Rs. {3:N2})", pr.Quantity, pr.MaterialId, pr.VendorId, pr.TotalCost));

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
