using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class VendorService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM vendors ORDER BY vendor_id");
        }

        public DataTable GetVendorSuppliesReport()
        {
            return DatabaseManager.Instance.ExecuteQuery(@"
                SELECT 
                    v.vendor_id AS [Vendor ID],
                    v.name AS [Vendor Name],
                    v.contact_number AS [Contact Number],
                    v.address AS [Address],
                    v.ntn AS [NTN],
                    v.outstanding_balance AS [Outstanding Balance],
                    ISNULL(m.name, 'No materials supplied') AS [Material Name],
                    SUM(p.quantity) AS [Total Quantity Supplied],
                    AVG(p.unit_cost) AS [Average Unit Cost],
                    SUM(p.total_cost) AS [Total Cost]
                FROM vendors v
                LEFT JOIN purchases p ON v.vendor_id = p.vendor_id
                LEFT JOIN raw_materials m ON p.material_id = m.material_id
                GROUP BY v.vendor_id, v.name, v.contact_number, v.address, v.ntn, v.outstanding_balance, m.name
                ORDER BY v.name, m.name");
        }

        public bool Add(Vendor v, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(v.Name)) { error = "Vendor name is required."; return false; }
            try
            {
                int id = DatabaseManager.Instance.ExecuteInsert(
                    "INSERT INTO vendors (name,contact_number,address,ntn,outstanding_balance) VALUES (@n,@c,@a,@t,0)",
                    new SqlParameter("@n", v.Name.Trim()),
                    new SqlParameter("@c", (object)v.ContactNumber ?? DBNull.Value),
                    new SqlParameter("@a", (object)v.Address ?? DBNull.Value),
                    new SqlParameter("@t", (object)v.Ntn ?? DBNull.Value));
                
                AuditService.Instance.Log("INSERT", "vendors", id, "Added vendor: " + v.Name.Trim());
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Update(Vendor v, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(v.Name)) { error = "Vendor name is required."; return false; }
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE vendors SET name=@n,contact_number=@c,address=@a,ntn=@t WHERE vendor_id=@id",
                    new SqlParameter("@n", v.Name.Trim()),
                    new SqlParameter("@c", (object)v.ContactNumber ?? DBNull.Value),
                    new SqlParameter("@a", (object)v.Address ?? DBNull.Value),
                    new SqlParameter("@t", (object)v.Ntn ?? DBNull.Value),
                    new SqlParameter("@id", v.VendorId));
                
                AuditService.Instance.Log("UPDATE", "vendors", v.VendorId, "Updated vendor details: " + v.Name.Trim());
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
                    "SELECT COUNT(*) FROM purchases WHERE vendor_id=@id", new SqlParameter("@id", id));
                if (Convert.ToInt32(count) > 0) { error = "Cannot delete vendor with existing purchases."; return false; }
                
                DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM vendors WHERE vendor_id=@id", new SqlParameter("@id", id));
                
                AuditService.Instance.Log("DELETE", "vendors", id, "Deleted vendor ID: " + id);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
