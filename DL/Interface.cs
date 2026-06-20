using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAMS.DL
{
    internal interface Interface
    {
        string DatabaseName { get; }

        /// <summary>
        /// Gets the active connection string.
        /// </summary>
        string ConnectionString { get; }

        // ── Connection ────────────────────────────────────────────────

        /// <summary>
        /// Opens and returns a new SqlConnection to the FAMS database.
        /// Caller must dispose it (use inside a using block).
        /// </summary>
        SqlConnection GetConnection();

        // ── Schema Initialization ─────────────────────────────────────

        /// <summary>
        /// Creates the FAMS database and all tables if they don't already exist.
        /// Safe to call on every application startup.
        /// </summary>
        void InitializeDatabase();

        // ── CRUD Operations ───────────────────────────────────────────

        /// <summary>
        /// Executes an INSERT, UPDATE, or DELETE statement.
        /// Returns the number of rows affected.
        /// </summary>
        /// <param name="sql">Parameterized SQL command text.</param>
        /// <param name="parameters">Optional SqlParameter array.</param>
        int ExecuteNonQuery(string sql, params SqlParameter[] parameters);

        /// <summary>
        /// Executes a SELECT query and returns results as a DataTable.
        /// Bind directly to DataGridView or iterate rows in the BL layer.
        /// </summary>
        /// <param name="sql">Parameterized SQL query text.</param>
        /// <param name="parameters">Optional SqlParameter array.</param>
        DataTable ExecuteQuery(string sql, params SqlParameter[] parameters);

        /// <summary>
        /// Executes a scalar query and returns a single value (e.g. COUNT, SUM).
        /// Cast the returned object to the expected type in the BL layer.
        /// </summary>
        /// <param name="sql">Parameterized SQL query text.</param>
        /// <param name="parameters">Optional SqlParameter array.</param>
        object ExecuteScalar(string sql, params SqlParameter[] parameters);

        /// <summary>
        /// Executes an INSERT and returns the newly generated IDENTITY (auto-increment) value.
        /// Appends SELECT SCOPE_IDENTITY() in the same batch to avoid concurrency issues.
        /// Returns -1 if the insert failed or no identity was generated.
        /// </summary>
        /// <param name="insertSql">Parameterized INSERT statement (without SCOPE_IDENTITY).</param>
        /// <param name="parameters">Optional SqlParameter array.</param>
        int ExecuteInsert(string insertSql, params SqlParameter[] parameters);
    }
}
