using System;
using System.Data;
using System.Data.SqlClient;

namespace FAMS.DL
{
    /// <summary>
    /// Singleton class that manages all database operations using Microsoft SQL Server.
    /// OOP: Abstraction — UI interacts with high-level methods without knowing SQL details.
    /// </summary>
    public class DatabaseManager: Interface
    {
        // Singleton instance
        private static DatabaseManager _instance;
        private static readonly object _lock = new object();

        private string _connectionString;
        private string _masterConnectionString;
        private string _databaseName = "FAMS";

        /// <summary>
        /// Gets the database name.
        /// </summary>
        public string DatabaseName { get { return _databaseName; } }

        /// <summary>
        /// Gets the connection string.
        /// </summary>
        public string ConnectionString { get { return _connectionString; } }

        /// <summary>
        /// Gets the singleton instance of DatabaseManager.
        /// </summary>
        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                            _instance = new DatabaseManager();
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Private constructor — enforces singleton pattern.
        /// </summary>
        private DatabaseManager()
        {
            _masterConnectionString = @"Server=localhost\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True;";
            _connectionString = @"Server=localhost\SQLEXPRESS;Database=FAMS;Integrated Security=True;TrustServerCertificate=True;";
        }

        /// <summary>
        /// Opens and returns a new database connection.
        /// </summary>
        public SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Initializes the database — creates the FAMS database and all tables if they don't exist.
        /// </summary>
        public void InitializeDatabase()
        {
            // Step 1: Create the FAMS database if it doesn't exist
            CreateDatabaseIfNotExists();

            // Step 2: Create all tables
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    // ── Users Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('users', 'U') IS NULL
                        CREATE TABLE users (
                            user_id INT IDENTITY(1,1) PRIMARY KEY,
                            name NVARCHAR(100) NOT NULL,
                            email NVARCHAR(255) NOT NULL UNIQUE,
                            password_hash NVARCHAR(255) NOT NULL,
                            role NVARCHAR(20) NOT NULL CHECK(role IN ('Admin','Accountant','Manager')),
                            is_active BIT NOT NULL DEFAULT 1,
                            failed_login_attempts INT NOT NULL DEFAULT 0,
                            created_date DATETIME NOT NULL,
                            last_login_date DATETIME NULL
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Vendors Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('vendors', 'U') IS NULL
                        CREATE TABLE vendors (
                            vendor_id INT IDENTITY(1,1) PRIMARY KEY,
                            name NVARCHAR(100) NOT NULL,
                            contact_number NVARCHAR(20),
                            address NVARCHAR(500),
                            ntn NVARCHAR(50),
                            outstanding_balance DECIMAL(18,2) NOT NULL DEFAULT 0
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Raw Materials Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('raw_materials', 'U') IS NULL
                        CREATE TABLE raw_materials (
                            material_id INT IDENTITY(1,1) PRIMARY KEY,
                            name NVARCHAR(100) NOT NULL,
                            unit NVARCHAR(20) NOT NULL,
                            category NVARCHAR(50),
                            current_qty DECIMAL(18,2) NOT NULL DEFAULT 0,
                            current_value DECIMAL(18,2) NOT NULL DEFAULT 0,
                            reorder_level DECIMAL(18,2) NOT NULL DEFAULT 0
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Products Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('products', 'U') IS NULL
                        CREATE TABLE products (
                            product_id INT IDENTITY(1,1) PRIMARY KEY,
                            name NVARCHAR(100) NOT NULL,
                            unit NVARCHAR(20) NOT NULL,
                            selling_price DECIMAL(18,2) NOT NULL DEFAULT 0,
                            current_stock DECIMAL(18,2) NOT NULL DEFAULT 0,
                            total_cost_value DECIMAL(18,2) NOT NULL DEFAULT 0
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Customers Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('customers', 'U') IS NULL
                        CREATE TABLE customers (
                            customer_id INT IDENTITY(1,1) PRIMARY KEY,
                            name NVARCHAR(100) NOT NULL,
                            contact_number NVARCHAR(20),
                            address NVARCHAR(500),
                            credit_limit DECIMAL(18,2) NOT NULL DEFAULT 0,
                            outstanding_receivable DECIMAL(18,2) NOT NULL DEFAULT 0
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Purchases Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('purchases', 'U') IS NULL
                        CREATE TABLE purchases (
                            purchase_id INT IDENTITY(1,1) PRIMARY KEY,
                            vendor_id INT NOT NULL,
                            material_id INT NOT NULL,
                            quantity DECIMAL(18,2) NOT NULL,
                            unit_cost DECIMAL(18,2) NOT NULL,
                            total_cost DECIMAL(18,2) NOT NULL,
                            date DATETIME NOT NULL,
                            invoice_no NVARCHAR(50),
                            recorded_by NVARCHAR(100),
                            FOREIGN KEY (vendor_id) REFERENCES vendors(vendor_id),
                            FOREIGN KEY (material_id) REFERENCES raw_materials(material_id)
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Sales Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('sales', 'U') IS NULL
                        CREATE TABLE sales (
                            sale_id INT IDENTITY(1,1) PRIMARY KEY,
                            customer_id INT NOT NULL,
                            product_id INT NOT NULL,
                            quantity DECIMAL(18,2) NOT NULL,
                            unit_price DECIMAL(18,2) NOT NULL,
                            total_amount DECIMAL(18,2) NOT NULL,
                            date DATETIME NOT NULL,
                            invoice_no NVARCHAR(50),
                            recorded_by NVARCHAR(100),
                            FOREIGN KEY (customer_id) REFERENCES customers(customer_id),
                            FOREIGN KEY (product_id) REFERENCES products(product_id)
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Production Batches Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('production_batches', 'U') IS NULL
                        CREATE TABLE production_batches (
                            batch_id INT IDENTITY(1,1) PRIMARY KEY,
                            product_id INT NOT NULL,
                            labor_cost DECIMAL(18,2) NOT NULL DEFAULT 0,
                            overhead_cost DECIMAL(18,2) NOT NULL DEFAULT 0,
                            finished_qty DECIMAL(18,2) NOT NULL,
                            total_cogm DECIMAL(18,2) NOT NULL DEFAULT 0,
                            date DATETIME NOT NULL,
                            recorded_by NVARCHAR(100),
                            FOREIGN KEY (product_id) REFERENCES products(product_id)
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Batch Materials (junction table) ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('batch_materials', 'U') IS NULL
                        CREATE TABLE batch_materials (
                            id INT IDENTITY(1,1) PRIMARY KEY,
                            batch_id INT NOT NULL,
                            material_id INT NOT NULL,
                            quantity_used DECIMAL(18,2) NOT NULL,
                            material_cost DECIMAL(18,2) NOT NULL,
                            FOREIGN KEY (batch_id) REFERENCES production_batches(batch_id),
                            FOREIGN KEY (material_id) REFERENCES raw_materials(material_id)
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Expenses Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('expenses', 'U') IS NULL
                        CREATE TABLE expenses (
                            expense_id INT IDENTITY(1,1) PRIMARY KEY,
                            date DATETIME NOT NULL,
                            category NVARCHAR(50) NOT NULL,
                            sub_category NVARCHAR(50),
                            description NVARCHAR(500),
                            amount DECIMAL(18,2) NOT NULL,
                            paid_by NVARCHAR(100),
                            month INT NOT NULL,
                            year INT NOT NULL
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Salaries Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('salaries', 'U') IS NULL
                        CREATE TABLE salaries (
                            salary_id INT IDENTITY(1,1) PRIMARY KEY,
                            employee_name NVARCHAR(100) NOT NULL,
                            designation NVARCHAR(100),
                            department NVARCHAR(100),
                            monthly_salary DECIMAL(18,2) NOT NULL,
                            paid_amount DECIMAL(18,2) NOT NULL,
                            payment_date DATETIME NOT NULL,
                            month INT NOT NULL,
                            year INT NOT NULL
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Stock Summary Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('stock_summary', 'U') IS NULL
                        CREATE TABLE stock_summary (
                            id INT PRIMARY KEY DEFAULT 1 CHECK (id = 1),
                            store_value DECIMAL(18,2) NOT NULL DEFAULT 0,
                            process_value DECIMAL(18,2) NOT NULL DEFAULT 0,
                            sold_value DECIMAL(18,2) NOT NULL DEFAULT 0,
                            last_updated DATETIME
                        );";
                    cmd.ExecuteNonQuery();

                    // Seed stock_summary with initial row if empty
                    cmd.CommandText = @"
                        IF NOT EXISTS (SELECT 1 FROM stock_summary WHERE id = 1)
                            INSERT INTO stock_summary (id, store_value, process_value, sold_value, last_updated)
                            VALUES (1, 0, 0, 0, GETDATE());";
                    cmd.ExecuteNonQuery();

                    // ── Customer Payments Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('customer_payments', 'U') IS NULL
                        CREATE TABLE customer_payments (
                            payment_id INT IDENTITY(1,1) PRIMARY KEY,
                            customer_id INT NOT NULL,
                            amount DECIMAL(18,2) NOT NULL,
                            payment_date DATETIME NOT NULL,
                            mode NVARCHAR(50),
                            recorded_by NVARCHAR(100),
                            FOREIGN KEY (customer_id) REFERENCES customers(customer_id)
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Vendor Payments Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('vendor_payments', 'U') IS NULL
                        CREATE TABLE vendor_payments (
                            payment_id INT IDENTITY(1,1) PRIMARY KEY,
                            vendor_id INT NOT NULL,
                            amount DECIMAL(18,2) NOT NULL,
                            payment_date DATETIME NOT NULL,
                            reference NVARCHAR(100),
                            recorded_by NVARCHAR(100),
                            FOREIGN KEY (vendor_id) REFERENCES vendors(vendor_id)
                        );";
                    cmd.ExecuteNonQuery();

                    // ── Audit Logs Table ──
                    cmd.CommandText = @"
                        IF OBJECT_ID('audit_logs', 'U') IS NULL
                        CREATE TABLE audit_logs (
                            log_id INT IDENTITY(1,1) PRIMARY KEY,
                            action_time DATETIME NOT NULL DEFAULT GETDATE(),
                            user_name NVARCHAR(100) NOT NULL,
                            action_type NVARCHAR(50) NOT NULL,
                            table_name NVARCHAR(50) NOT NULL,
                            record_id INT NULL,
                            details NVARCHAR(MAX) NULL
                        );";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Creates the FAMS database on SQL Server if it doesn't already exist.
        /// </summary>
        private void CreateDatabaseIfNotExists()
        {
            using (SqlConnection conn = new SqlConnection(_masterConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.CommandText = string.Format(
                        "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{0}') CREATE DATABASE [{0}];",
                        _databaseName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a non-query SQL command (INSERT, UPDATE, DELETE).
        /// Returns the number of rows affected.
        /// </summary>
        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Executes a query and returns a DataTable with results.
        /// </summary>
        public DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        /// <summary>
        /// Executes a scalar query and returns a single value.
        /// </summary>
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// Executes an INSERT statement and returns the newly generated IDENTITY value.
        /// Appends SELECT SCOPE_IDENTITY() to run in the same command/connection,
        /// avoiding concurrency issues with separate calls.
        /// </summary>
        public int ExecuteInsert(string insertSql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                // Append SCOPE_IDENTITY() to the same batch so it runs in the same scope
                string sql = insertSql + "; SELECT CAST(SCOPE_IDENTITY() AS INT);";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : -1;
                }
            }
        }
    }
}
