using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;
using FAMS.Models;

namespace FAMS.BL
{
    public class SalaryService
    {
        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM salaries ORDER BY payment_date DESC");
        }

        public DataTable GetByMonth(int month, int year)
        {
            return DatabaseManager.Instance.ExecuteQuery(
                "SELECT * FROM salaries WHERE month=@m AND year=@y ORDER BY employee_name",
                new SqlParameter("@m", month), new SqlParameter("@y", year));
        }

        public decimal GetTotalByMonth(int month, int year)
        {
            object result = DatabaseManager.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(paid_amount),0) FROM salaries WHERE month=@m AND year=@y",
                new SqlParameter("@m", month), new SqlParameter("@y", year));
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }

        public bool Add(SalaryRecord s, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(s.EmployeeName)) { error = "Employee name is required."; return false; }
            if (s.PaidAmount <= 0) { error = "Paid amount must be greater than zero."; return false; }
            try
            {
                int id = DatabaseManager.Instance.ExecuteInsert(
                    @"INSERT INTO salaries (employee_name,designation,department,monthly_salary,paid_amount,payment_date,month,year)
                      VALUES (@en,@des,@dept,@ms,@pa,@pd,@m,@y)",
                    new SqlParameter("@en", s.EmployeeName.Trim()),
                    new SqlParameter("@des", (object)s.Designation ?? DBNull.Value),
                    new SqlParameter("@dept", (object)s.Department ?? DBNull.Value),
                    new SqlParameter("@ms", s.MonthlySalary),
                    new SqlParameter("@pa", s.PaidAmount),
                    new SqlParameter("@pd", s.PaymentDate),
                    new SqlParameter("@m", s.Month),
                    new SqlParameter("@y", s.Year));
                
                AuditService.Instance.Log("INSERT", "salaries", id, 
                    string.Format("Recorded salary payment to {0}: Rs. {1:N2}", s.EmployeeName.Trim(), s.PaidAmount));
                
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public bool Delete(int id, out string error)
        {
            error = "";
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM salaries WHERE salary_id=@id", new SqlParameter("@id", id));
                
                AuditService.Instance.Log("DELETE", "salaries", id, "Deleted salary payment record ID: " + id);
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }
    }
}
