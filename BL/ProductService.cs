using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class ProductService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM products ORDER BY product_id");
        }

        public bool Add(Product p, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(p.Name)) { error = "Product name is required."; return false; }
            try
            {
                object count = DatabaseManager.Instance.ExecuteScalar("SELECT COUNT(*) FROM products");
                if (Convert.ToInt32(count) >= Product.MAX_PRODUCTS)
                { error = string.Format("Maximum {0} products allowed.", Product.MAX_PRODUCTS); return false; }
                
                int id = DatabaseManager.Instance.ExecuteInsert(
                    "INSERT INTO products (name,unit,selling_price,current_stock,total_cost_value) VALUES (@n,@u,@sp,@stock,0)",
                    new SqlParameter("@n", p.Name.Trim()),
                    new SqlParameter("@u", p.Unit ?? ""),
                    new SqlParameter("@sp", p.SellingPrice),
                    new SqlParameter("@stock", p.CurrentStock));
                
                AuditService.Instance.Log("INSERT", "products", id, "Added product: " + p.Name.Trim());
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Update(Product p, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(p.Name)) { error = "Product name is required."; return false; }
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE products SET name=@n,unit=@u,selling_price=@sp,current_stock=@stock WHERE product_id=@id",
                    new SqlParameter("@n", p.Name.Trim()),
                    new SqlParameter("@u", p.Unit ?? ""),
                    new SqlParameter("@sp", p.SellingPrice),
                    new SqlParameter("@stock", p.CurrentStock),
                    new SqlParameter("@id", p.ProductId));
                
                AuditService.Instance.Log("UPDATE", "products", p.ProductId, "Updated product: " + p.Name.Trim());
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
                    "SELECT COUNT(*) FROM sales WHERE product_id=@id", new SqlParameter("@id", id));
                if (Convert.ToInt32(count) > 0) { error = "Cannot delete product with sales history."; return false; }
                
                DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM products WHERE product_id=@id", new SqlParameter("@id", id));
                
                AuditService.Instance.Log("DELETE", "products", id, "Deleted product ID: " + id);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
