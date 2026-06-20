using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class ReportService
    {
        public FinancialReport GenerateReport(DateTime start, DateTime end)
        {
            var rpt = new FinancialReport { PeriodStart = start, PeriodEnd = end };

            object v;
            v = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(total_amount),0) FROM sales WHERE date >= @s AND date <= @e",
                new SqlParameter("@s", start), new SqlParameter("@e", end));
            rpt.TotalSales = v != null && v != DBNull.Value ? Convert.ToDecimal(v) : 0;

            v = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(total_cost),0) FROM purchases WHERE date >= @s AND date <= @e",
                new SqlParameter("@s", start), new SqlParameter("@e", end));
            rpt.TotalPurchases = v != null && v != DBNull.Value ? Convert.ToDecimal(v) : 0;

            v = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(amount),0) FROM expenses WHERE date >= @s AND date <= @e",
                new SqlParameter("@s", start), new SqlParameter("@e", end));
            rpt.TotalExpenses = v != null && v != DBNull.Value ? Convert.ToDecimal(v) : 0;

            v = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(paid_amount),0) FROM salaries WHERE payment_date >= @s AND payment_date <= @e",
                new SqlParameter("@s", start), new SqlParameter("@e", end));
            rpt.TotalSalaries = v != null && v != DBNull.Value ? Convert.ToDecimal(v) : 0;

            v = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(total_cogm),0) FROM production_batches WHERE date >= @s AND date <= @e",
                new SqlParameter("@s", start), new SqlParameter("@e", end));
            rpt.TotalCogm = v != null && v != DBNull.Value ? Convert.ToDecimal(v) : 0;

            rpt.GrossProfit = rpt.TotalSales - rpt.TotalCogm;
            rpt.NetProfit = rpt.GrossProfit - rpt.TotalExpenses - rpt.TotalSalaries;
            return rpt;
        }
    }
}
