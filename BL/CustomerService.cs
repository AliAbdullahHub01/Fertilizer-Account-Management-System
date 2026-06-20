using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class CustomerService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM customers ORDER BY customer_id");
        }

        public bool Add(Customer c, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(c.Name)) { error = "Customer name is required."; return false; }
            try
            {
                object count = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM customers");
                if (Convert.ToInt32(count) >= Customer.MAX_CUSTOMERS)
                { error = string.Format("Maximum {0} customers allowed.", Customer.MAX_CUSTOMERS); return false; }
                
                int id = DatabaseManager.Instance.ExecuteInsert(
                    "INSERT INTO customers (name,contact_number,address,credit_limit,outstanding_receivable) VALUES (@n,@c,@a,@cl,0)",
                    new SqlParameter("@n", c.Name.Trim()),
                    new SqlParameter("@c", (object)c.ContactNumber ?? DBNull.Value),
                    new SqlParameter("@a", (object)c.Address ?? DBNull.Value),
                    new SqlParameter("@cl", c.CreditLimit));
                
                AuditService.Instance.Log("INSERT", "customers", id, "Added customer: " + c.Name.Trim());
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Update(Customer c, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(c.Name)) { error = "Customer name is required."; return false; }
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE customers SET name=@n,contact_number=@c,address=@a,credit_limit=@cl WHERE customer_id=@id",
                    new SqlParameter("@n", c.Name.Trim()),
                    new SqlParameter("@c", (object)c.ContactNumber ?? DBNull.Value),
                    new SqlParameter("@a", (object)c.Address ?? DBNull.Value),
                    new SqlParameter("@cl", c.CreditLimit),
                    new SqlParameter("@id", c.CustomerId));
                
                AuditService.Instance.Log("UPDATE", "customers", c.CustomerId, "Updated customer details: " + c.Name.Trim());
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Delete(int id, out string error)
        {
            error = "";
            try
            {
                object count = DatabaseManager.Instance.ExecuteScalar(
                    "SELECT COUNT(*) FROM sales WHERE customer_id=@id", new SqlParameter("@id", id));
                if (Convert.ToInt32(count) > 0) { error = "Cannot delete customer with sales history."; return false; }
                
                DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM customers WHERE customer_id=@id", new SqlParameter("@id", id));
                
                AuditService.Instance.Log("DELETE", "customers", id, "Deleted customer ID: " + id);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
