using System;
using System.Data;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class StockService
    {
        public DataTable GetMaterialStock()
        {
            return DatabaseManager.Instance.ExecuteQuery(
                "SELECT material_id, name, unit, current_qty, current_value, reorder_level FROM raw_materials ORDER BY material_id");
        }

        public DataTable GetProductStock()
        {
            return DatabaseManager.Instance.ExecuteQuery(
                "SELECT product_id, name, unit, current_stock, selling_price, total_cost_value FROM products ORDER BY product_id");
        }

        public StockRecord GetSummary()
        {
            DataTable dt = DatabaseManager.Instance.ExecuteQuery("SELECT * FROM stock_summary WHERE id=1");
            if (dt.Rows.Count == 0) return new StockRecord();
            DataRow r = dt.Rows[0];
            return new StockRecord
            {
                StoreValue = Convert.ToDecimal(r["store_value"]),
                ProcessValue = Convert.ToDecimal(r["process_value"]),
                SoldValue = Convert.ToDecimal(r["sold_value"]),
                LastUpdated = r["last_updated"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["last_updated"])
            };
        }
    }
}
