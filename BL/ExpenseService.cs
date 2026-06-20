using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class ExpenseService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM expenses ORDER BY date DESC");
        }

        public DataTable GetByMonth(int month, int year)
        {
            return DatabaseManager.Instance.ExecuteQuery(
                "SELECT * FROM expenses WHERE month=@m AND year=@y ORDER BY date DESC",
                new SqlParameter("@m", month), new SqlParameter("@y", year));
        }

        public decimal GetTotalByMonth(int month, int year)
        {
            object result = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(amount),0) FROM expenses WHERE month=@m AND year=@y",
                new SqlParameter("@m", month), new SqlParameter("@y", year));
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }

        public bool Add(ExpenseRecord exp, out string error)
        {
            error = "";
            if (exp.Amount <= 0) { error = "Amount must be greater than zero."; return false; }
            try
            {
                int id = DatabaseManager.Instance.ExecuteInsert(
                    @"INSERT INTO expenses (date,category,sub_category,description,amount,paid_by,month,year)
                      VALUES (@dt,@cat,@sub,@desc,@amt,@by,@m,@y)",
                    new SqlParameter("@dt", exp.Date),
                    new SqlParameter("@cat", exp.Category),
                    new SqlParameter("@sub", (object)exp.SubCategory ?? DBNull.Value),
                    new SqlParameter("@desc", (object)exp.Description ?? DBNull.Value),
                    new SqlParameter("@amt", exp.Amount),
                    new SqlParameter("@by", (object)exp.PaidBy ?? DBNull.Value),
                    new SqlParameter("@m", exp.Month),
                    new SqlParameter("@y", exp.Year));
                
                AuditService.Instance.Log("INSERT", "expenses", id, 
                    string.Format("Recorded expense: Category: {0}, Amount: Rs. {1:N2}", exp.Category, exp.Amount));
                
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Delete(int id, out string error)
        {
            error = "";
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM expenses WHERE expense_id=@id", new SqlParameter("@id", id));
                
                AuditService.Instance.Log("DELETE", "expenses", id, "Deleted expense record ID: " + id);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
