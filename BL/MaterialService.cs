using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class MaterialService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM raw_materials ORDER BY material_id");
        }

        public bool Add(RawMaterial m, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(m.Name)) { error = "Material name is required."; return false; }
            try
            {
                int id = DatabaseManager.Instance.ExecuteInsert(
                    "INSERT INTO raw_materials (name,unit,category,current_qty,current_value,reorder_level) VALUES (@n,@u,@cat,@qty,0,@r)",
                    new SqlParameter("@n", m.Name.Trim()),
                    new SqlParameter("@u", m.Unit ?? ""),
                    new SqlParameter("@cat", (object)m.Category ?? DBNull.Value),
                    new SqlParameter("@qty", m.CurrentQty),
                    new SqlParameter("@r", m.ReorderLevel));
                
                AuditService.Instance.Log("INSERT", "raw_materials", id, "Added raw material: " + m.Name.Trim());
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Update(RawMaterial m, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(m.Name)) { error = "Material name is required."; return false; }
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE raw_materials SET name=@n,unit=@u,category=@cat,current_qty=@qty,reorder_level=@r WHERE material_id=@id",
                    new SqlParameter("@n", m.Name.Trim()),
                    new SqlParameter("@u", m.Unit ?? ""),
                    new SqlParameter("@cat", (object)m.Category ?? DBNull.Value),
                    new SqlParameter("@qty", m.CurrentQty),
                    new SqlParameter("@r", m.ReorderLevel),
                    new SqlParameter("@id", m.MaterialId));
                
                AuditService.Instance.Log("UPDATE", "raw_materials", m.MaterialId, "Updated raw material details: " + m.Name.Trim());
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
                    "SELECT COUNT(*) FROM purchases WHERE material_id=@id", new SqlParameter("@id", id));
                if (Convert.ToInt32(count) > 0) { error = "Cannot delete material used in purchases."; return false; }
                
                DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM raw_materials WHERE material_id=@id", new SqlParameter("@id", id));
                
                AuditService.Instance.Log("DELETE", "raw_materials", id, "Deleted raw material ID: " + id);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
