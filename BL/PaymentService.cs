using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;

namespace FAMS.BL
{
    public class PaymentService
    {
        public DataTable GetCustomerPayments()
        {
            return DatabaseManager.Instance.ExecuteQuery(@"
                SELECT cp.payment_id, c.name AS Customer, cp.amount, cp.payment_date, cp.mode, cp.recorded_by
                FROM customer_payments cp
                JOIN customers c ON cp.customer_id = c.customer_id
                ORDER BY cp.payment_date DESC");
        }

        public DataTable GetVendorPayments()
        {
            return DatabaseManager.Instance.ExecuteQuery(@"
                SELECT vp.payment_id, v.name AS Vendor, vp.amount, vp.payment_date, vp.reference, vp.recorded_by
                FROM vendor_payments vp
                JOIN vendors v ON vp.vendor_id = v.vendor_id
                ORDER BY vp.payment_date DESC");
        }

        public bool RecordCustomerPayment(int customerId, decimal amount, DateTime date, string mode, out string error)
        {
            error = "";
            if (amount <= 0) { error = "Payment amount must be greater than zero."; return false; }

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string user = AuthManager.Instance.CurrentUser != null ? AuthManager.Instance.CurrentUser.Name : "System";

                        // Insert payment record
                        int paymentId;
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO customer_payments (customer_id, amount, payment_date, mode, recorded_by)
                              VALUES (@cid, @amt, @dt, @mode, @by); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@cid", customerId);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@dt", date);
                            cmd.Parameters.AddWithValue("@mode", (object)mode ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@by", user);
                            paymentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Update customer balance (receivables)
                        using (SqlCommand cmdUpdate = new SqlCommand(
                            "UPDATE customers SET outstanding_receivable = outstanding_receivable - @amt WHERE customer_id = @cid", conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@amt", amount);
                            cmdUpdate.Parameters.AddWithValue("@cid", customerId);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        trans.Commit();

                        // Log to Audit Trail
                        AuditService.Instance.Log("INSERT", "customer_payments", paymentId, 
                            string.Format("Received partial payment of Rs. {0:N2} from Customer ID {1} (Mode: {2})", amount, customerId, mode));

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

        public bool RecordVendorPayment(int vendorId, decimal amount, DateTime date, string reference, out string error)
        {
            error = "";
            if (amount <= 0) { error = "Payment amount must be greater than zero."; return false; }

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string user = AuthManager.Instance.CurrentUser != null ? AuthManager.Instance.CurrentUser.Name : "System";

                        // Insert payment record
                        int paymentId;
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO vendor_payments (vendor_id, amount, payment_date, reference, recorded_by)
                              VALUES (@vid, @amt, @dt, @ref, @by); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@vid", vendorId);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@dt", date);
                            cmd.Parameters.AddWithValue("@ref", (object)reference ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@by", user);
                            paymentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Update vendor outstanding balance
                        using (SqlCommand cmdUpdate = new SqlCommand(
                            "UPDATE vendors SET outstanding_balance = outstanding_balance - @amt WHERE vendor_id = @vid", conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@amt", amount);
                            cmdUpdate.Parameters.AddWithValue("@vid", vendorId);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        trans.Commit();

                        // Log to Audit Trail
                        AuditService.Instance.Log("INSERT", "vendor_payments", paymentId, 
                            string.Format("Made partial payment of Rs. {0:N2} to Vendor ID {1} (Ref: {2})", amount, vendorId, reference));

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
