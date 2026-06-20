using System;
using System.Data;
using System.Data.SqlClient;
using FAMS.DL;

namespace FAMS.BL
{
    public class AuditService
    {
        private static AuditService _instance;
        public static AuditService Instance => _instance ?? (_instance = new AuditService());

        public void Log(string actionType, string tableName, int? recordId, string details)
        {
            try
            {
                string userName = AuthManager.Instance.CurrentUser != null ? AuthManager.Instance.CurrentUser.Name : "System";
                DatabaseManager.Instance.ExecuteNonQuery(
                    "INSERT INTO audit_logs (action_time, user_name, action_type, table_name, record_id, details) VALUES (GETDATE(), @user, @type, @table, @rec, @det)",
                    new SqlParameter("@user", userName),
                    new SqlParameter("@type", actionType),
                    new SqlParameter("@table", tableName),
                    new SqlParameter("@rec", (object)recordId ?? DBNull.Value),
                    new SqlParameter("@det", (object)details ?? DBNull.Value));
            }
            catch
            {
                // Suppress audit logging exceptions to prevent breaking critical business transactions
            }
        }

        public DataTable GetAll()
        {
            return DatabaseManager.Instance.ExecuteQuery("SELECT * FROM audit_logs ORDER BY action_time DESC");
        }

        public DataTable GetFiltered(string userFilter, string actionFilter, string tableFilter)
        {
            string sql = "SELECT * FROM audit_logs WHERE 1=1";
            var parameters = new System.Collections.Generic.List<SqlParameter>();
            
            if (!string.IsNullOrWhiteSpace(userFilter))
            {
                sql += " AND user_name LIKE @user";
                parameters.Add(new SqlParameter("@user", "%" + userFilter.Trim() + "%"));
            }
            if (!string.IsNullOrWhiteSpace(actionFilter) && actionFilter != "ALL")
            {
                sql += " AND action_type = @action";
                parameters.Add(new SqlParameter("@action", actionFilter.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(tableFilter))
            {
                sql += " AND table_name LIKE @table";
                parameters.Add(new SqlParameter("@table", "%" + tableFilter.Trim() + "%"));
            }
            
            sql += " ORDER BY action_time DESC";
            return DatabaseManager.Instance.ExecuteQuery(sql, parameters.ToArray());
        }
    }
}
