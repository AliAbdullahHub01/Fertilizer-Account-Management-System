using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class SalesService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery(@"
                SELECT s.sale_id, c.name AS Customer, p.name AS Product,
                       s.quantity, s.unit_price, s.total_amount, s.date, s.invoice_no, s.recorded_by
                FROM sales s
                JOIN customers c ON s.customer_id = c.customer_id
                JOIN products p ON s.product_id = p.product_id
                ORDER BY s.date DESC");
        }

        public bool Add(SalesRecord sr, out string error)
        {
            error = "";
            if (sr.Quantity <= 0) { error = "Quantity must be greater than zero."; return false; }
            if (sr.UnitPrice <= 0) { error = "Unit price must be greater than zero."; return false; }
            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // Check stock
                        decimal available = 0;
                        using (SqlCommand cmd = new SqlCommand("SELECT current_stock FROM products WHERE product_id=@id", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", sr.ProductId);
                            object stock = cmd.ExecuteScalar();
                            available = stock != null && stock != DBNull.Value ? Convert.ToDecimal(stock) : 0;
                        }

                        if (sr.Quantity > available)
                        {
                            error = string.Format("Insufficient stock. Available: {0:F2}", available);
                            trans.Rollback();
                            return false;
                        }

                        sr.TotalAmount = sr.Quantity * sr.UnitPrice;
                        string user = AuthManager.Instance.CurrentUser != null ? AuthManager.Instance.CurrentUser.Name : "System";

                        // Get avg cost for COGS
                        DataTable pt = new DataTable();
                        using (SqlCommand cmd = new SqlCommand("SELECT total_cost_value, current_stock FROM products WHERE product_id=@id", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", sr.ProductId);
                            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            {
                                da.Fill(pt);
                            }
                        }

                        decimal avgCost = 0;
                        if (pt.Rows.Count > 0)
                        {
                            decimal tcv = Convert.ToDecimal(pt.Rows[0]["total_cost_value"]);
                            decimal cs = Convert.ToDecimal(pt.Rows[0]["current_stock"]);
                            avgCost = cs > 0 ? tcv / cs : 0;
                        }
                        decimal cogsSold = avgCost * sr.Quantity;
                        int saleId;

                        // Insert sale
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO sales (customer_id,product_id,quantity,unit_price,total_amount,date,invoice_no,recorded_by)
                              VALUES (@cid,@pid,@qty,@up,@ta,@dt,@inv,@by); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@cid", sr.CustomerId);
                            cmd.Parameters.AddWithValue("@pid", sr.ProductId);
                            cmd.Parameters.AddWithValue("@qty", sr.Quantity);
                            cmd.Parameters.AddWithValue("@up", sr.UnitPrice);
                            cmd.Parameters.AddWithValue("@ta", sr.TotalAmount);
                            cmd.Parameters.AddWithValue("@dt", sr.Date);
                            cmd.Parameters.AddWithValue("@inv", (object)sr.InvoiceNo ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@by", user);
                            saleId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Reduce product stock
                        using (SqlCommand cmd = new SqlCommand(
                            @"UPDATE products SET current_stock = current_stock - @qty,
                                                   total_cost_value = total_cost_value - @cogs
                              WHERE product_id=@id", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@qty", sr.Quantity);
                            cmd.Parameters.AddWithValue("@cogs", cogsSold);
                            cmd.Parameters.AddWithValue("@id", sr.ProductId);
                            cmd.ExecuteNonQuery();
                        }

                        // Update customer outstanding receivable
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE customers SET outstanding_receivable = outstanding_receivable + @ta WHERE customer_id=@cid", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ta", sr.TotalAmount);
                            cmd.Parameters.AddWithValue("@cid", sr.CustomerId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();

                        AuditService.Instance.Log("INSERT", "sales", saleId, 
                            string.Format("Recorded sale of {0:F2} qty of Product ID {1} to Customer ID {2} (Total: Rs. {3:N2})", sr.Quantity, sr.ProductId, sr.CustomerId, sr.TotalAmount));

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
