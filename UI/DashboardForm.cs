using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FAMS.Models;
using FAMS.BL;
using FAMS.Helpers;

namespace FAMS.UI
{
    public class DashboardForm : Form
    {
        private User _currentUser;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private FlowLayoutPanel navPanel;
        private string _activeNav = "btnDashboard";

        public DashboardForm(User user)
        {
            _currentUser = user;
            InitializeUI();
            ApplyRolePermissions();
        }

        private void InitializeUI()
        {
            this.Text = "FAMS — Dashboard";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 650);
            this.BackColor = ThemeHelper.ColorBack;
            this.ForeColor = ThemeHelper.ColorTextPrimary;
            this.Font = new Font("Segoe UI", 10F);

            ThemeHelper.ApplyFormTheme(this);

            // ═══════════════════════════════════════
            // SIDEBAR
            // ═══════════════════════════════════════
            pnlSidebar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(250, this.ClientSize.Height),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = ThemeHelper.ColorSidebarTop
            };
            ThemeHelper.PaintSidebarGradient(pnlSidebar);
            this.Controls.Add(pnlSidebar);

            // Logo section
            Panel pnlLogo = new Panel
            {
                Dock = DockStyle.Top, Height = 70,
                BackColor = Color.Transparent
            };
            pnlLogo.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Font f = new Font("Segoe UI Semibold", 20F, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(Color.White))
                    pe.Graphics.DrawString("◈ FAMS", f, b, 28, 20);
            };
            pnlSidebar.Controls.Add(pnlLogo);

            // User info section
            Panel pnlUser = new Panel
            {
                Dock = DockStyle.Top, Height = 60,
                BackColor = Color.Transparent
            };
            pnlUser.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Avatar circle
                using (SolidBrush b = new SolidBrush(ThemeHelper.ColorPrimary))
                    pe.Graphics.FillEllipse(b, 28, 10, 36, 36);
                string initial = _currentUser.Name.Length > 0 ? _currentUser.Name.Substring(0, 1).ToUpper() : "U";
                using (Font f = new Font("Segoe UI", 14F, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(Color.White))
                {
                    SizeF sz = pe.Graphics.MeasureString(initial, f);
                    pe.Graphics.DrawString(initial, f, b, 28 + (36 - sz.Width) / 2, 10 + (36 - sz.Height) / 2);
                }
                // Name + role
                using (Font nf = new Font("Segoe UI Semibold", 10F))
                using (SolidBrush nb = new SolidBrush(ThemeHelper.ColorTextPrimary))
                    pe.Graphics.DrawString(_currentUser.Name, nf, nb, 74, 12);
                using (Font rf = new Font("Segoe UI", 8.5F))
                using (SolidBrush rb = new SolidBrush(ThemeHelper.ColorTextMuted))
                    pe.Graphics.DrawString(_currentUser.Role, rf, rb, 74, 32);
                // Bottom divider
                using (Pen p = new Pen(Color.FromArgb(60, 255, 255, 255)))
                    pe.Graphics.DrawLine(p, 28, 55, 220, 55);
            };
            pnlSidebar.Controls.Add(pnlUser);

            // Navigation
            navPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 130),
                Size = new Size(250, pnlSidebar.Height - 190),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 5, 0, 5)
            };
            pnlSidebar.Controls.Add(navPanel);

            // Section: Master Data
            AddNavSectionLabel(navPanel, "MASTER DATA");
            AddNavButton(navPanel, "btnVendors", "  Vendors", VendorsClick);
            AddNavButton(navPanel, "btnMaterials", "  Raw Materials", MaterialsClick);
            AddNavButton(navPanel, "btnProducts", "  Products", ProductsClick);
            AddNavButton(navPanel, "btnCustomers", "  Customers", CustomersClick);

            AddNavSpacer(navPanel);
            AddNavSectionLabel(navPanel, "TRANSACTIONS");
            AddNavButton(navPanel, "btnPurchases", "  Purchases", PurchasesClick);
            AddNavButton(navPanel, "btnSales", "  Sales", SalesClick);
            AddNavButton(navPanel, "btnProduction", "  Production", ProductionClick);
            AddNavButton(navPanel, "btnStock", "  Stock Tracking", StockClick);

            AddNavSpacer(navPanel);
            AddNavSectionLabel(navPanel, "FINANCE");
            AddNavButton(navPanel, "btnExpenses", "  Expenses", ExpensesClick);
            AddNavButton(navPanel, "btnSalaries", "  Salaries", SalariesClick);
            AddNavButton(navPanel, "btnPayments", "  Payments", PaymentsClick);
            AddNavButton(navPanel, "btnReports", "  Reports", ReportsClick);

            AddNavSpacer(navPanel);
            AddNavSectionLabel(navPanel, "ADMIN");
            AddNavButton(navPanel, "btnUsers", "  User Management", UsersClick);
            AddNavButton(navPanel, "btnAudit", "  Audit Log", AuditClick);

            // Logout
            Panel pnlLogout = new Panel
            {
                Dock = DockStyle.Bottom, Height = 52,
                BackColor = Color.Transparent
            };
            pnlLogout.Paint += (s, pe) =>
            {
                using (Pen p = new Pen(Color.FromArgb(50, 255, 255, 255)))
                    pe.Graphics.DrawLine(p, 20, 0, 230, 0);
            };
            Button btnLogout = new Button
            {
                Text = "  Sign Out",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                ForeColor = ThemeHelper.ColorDanger,
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(22, 0, 0, 0),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 255, 107, 107);
            btnLogout.Click += LogoutClick;
            pnlLogout.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(pnlLogout);

            // ═══════════════════════════════════════
            // MAIN CONTENT
            // ═══════════════════════════════════════
            pnlContent = new Panel
            {
                Location = new Point(250, 0),
                Size = new Size(this.ClientSize.Width - 250, this.ClientSize.Height),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = ThemeHelper.ColorBack,
                Padding = new Padding(36, 28, 36, 20),
                AutoScroll = true
            };
            this.Controls.Add(pnlContent);

            // Welcome header
            Label lblWelcome = new Label
            {
                Text = string.Format("Welcome back, {0}", _currentUser.Name),
                Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold),
                ForeColor = ThemeHelper.ColorTextPrimary,
                Location = new Point(36, 28),
                AutoSize = true
            };
            pnlContent.Controls.Add(lblWelcome);

            Label lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd yyyy"),
                Font = new Font("Segoe UI", 11F),
                ForeColor = ThemeHelper.ColorTextSecondary,
                Location = new Point(36, 65),
                AutoSize = true
            };
            pnlContent.Controls.Add(lblDate);

            // KPI Cards
            try
            {
                ReportService rptSvc = new ReportService();
                DateTime monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime monthEnd = monthStart.AddMonths(1).AddSeconds(-1);
                FinancialReport rpt = rptSvc.GenerateReport(monthStart, monthEnd);

                pnlContent.Controls.Add(ThemeHelper.CreateKPICard(
                    "Revenue", string.Format("Rs. {0:N0}", rpt.TotalSales),
                    ThemeHelper.ColorSuccess, 36, 110));

                pnlContent.Controls.Add(ThemeHelper.CreateKPICard(
                    "Purchases", string.Format("Rs. {0:N0}", rpt.TotalPurchases),
                    ThemeHelper.ColorInfo, 252, 110));

                pnlContent.Controls.Add(ThemeHelper.CreateKPICard(
                    "Expenses", string.Format("Rs. {0:N0}", rpt.TotalExpenses + rpt.TotalSalaries),
                    ThemeHelper.ColorWarning, 468, 110));

                pnlContent.Controls.Add(ThemeHelper.CreateKPICard(
                    "Net Profit", string.Format("Rs. {0:N0}", rpt.NetProfit),
                    rpt.NetProfit >= 0 ? ThemeHelper.ColorSuccess : ThemeHelper.ColorDanger, 684, 110));
            }
            catch
            {
                pnlContent.Controls.Add(ThemeHelper.CreateKPICard(
                    "Status", "Database Error", ThemeHelper.ColorDanger, 36, 110));
            }

            // Info
            Label lblInfo = new Label
            {
                Text = "Roshan Fertilizer, Faisalabad  |  Use the sidebar to navigate between modules",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = ThemeHelper.ColorTextMuted,
                Location = new Point(36, 225),
                AutoSize = true
            };
            pnlContent.Controls.Add(lblInfo);

            // Backup button (Admin only)
            if (_currentUser.Role == UserRole.Admin)
            {
                Button btnBackup = ThemeHelper.MakeBtn("Backup Database", ThemeHelper.ColorWarning, new Point(36, 270));
                btnBackup.Size = new Size(180, 40);
                btnBackup.Click += (s, ev) =>
                {
                    DatabaseBackupService backupSvc = new DatabaseBackupService();
                    backupSvc.BackupDatabase();
                };
                pnlContent.Controls.Add(btnBackup);
            }
        }

        // ═══════════════════════════════════════
        // NAVIGATION HELPERS
        // ═══════════════════════════════════════
        private void AddNavSectionLabel(FlowLayoutPanel panel, string text)
        {
            Label lbl = new Label
            {
                Text = text,
                Height = 28, Width = 248,
                Font = new Font("Segoe UI Semibold", 8F),
                ForeColor = ThemeHelper.ColorTextMuted,
                Padding = new Padding(28, 10, 0, 0)
            };
            panel.Controls.Add(lbl);
        }

        private void AddNavSpacer(FlowLayoutPanel panel)
        {
            Panel spacer = new Panel { Size = new Size(248, 8) };
            panel.Controls.Add(spacer);
        }

        private void AddNavButton(FlowLayoutPanel panel, string name, string text, EventHandler onClick)
        {
            Button btn = new Button
            {
                Name = name,
                Text = text,
                Height = 40, Width = 248,
                FlatStyle = FlatStyle.Flat,
                ForeColor = ThemeHelper.ColorTextSecondary,
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 0, 0),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 255, 255, 255);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 255, 255, 255);

            btn.Click += onClick;
            btn.MouseEnter += (s, e) => { if (btn.Name != _activeNav) btn.ForeColor = Color.White; };
            btn.MouseLeave += (s, e) => { if (btn.Name != _activeNav) btn.ForeColor = ThemeHelper.ColorTextSecondary; };

            panel.Controls.Add(btn);
        }

        private void ApplyRolePermissions()
        {
            if (navPanel == null) return;
            foreach (Control c in navPanel.Controls)
            {
                Button b = c as Button;
                if (b == null) continue;

                if ((b.Name == "btnUsers" || b.Name == "btnAudit") && _currentUser.Role != UserRole.Admin)
                    b.Visible = false;

                if (_currentUser.Role == UserRole.Manager)
                {
                    if (b.Name == "btnVendors" || b.Name == "btnMaterials" ||
                        b.Name == "btnProducts" || b.Name == "btnCustomers" || b.Name == "btnUsers" ||
                        b.Name == "btnPurchases" || b.Name == "btnSales" || b.Name == "btnProduction" ||
                        b.Name == "btnExpenses" || b.Name == "btnSalaries" || b.Name == "btnPayments")
                        b.Visible = false;
                }
            }
        }

        // ═══════════════════════════════════════
        // NAVIGATION EVENTS
        // ═══════════════════════════════════════
        private void VendorsClick(object sender, EventArgs e) { new VendorForm().ShowDialog(); }
        private void MaterialsClick(object sender, EventArgs e) { new RawMaterialForm().ShowDialog(); }
        private void ProductsClick(object sender, EventArgs e) { new ProductForm().ShowDialog(); }
        private void CustomersClick(object sender, EventArgs e) { new CustomerForm().ShowDialog(); }
        private void PurchasesClick(object sender, EventArgs e) { new PurchaseForm().ShowDialog(); }
        private void SalesClick(object sender, EventArgs e) { new SalesForm().ShowDialog(); }
        private void ProductionClick(object sender, EventArgs e) { new ProductionForm().ShowDialog(); }
        private void StockClick(object sender, EventArgs e) { new StockTrackingForm().ShowDialog(); }
        private void ExpensesClick(object sender, EventArgs e) { new ExpenseForm().ShowDialog(); }
        private void SalariesClick(object sender, EventArgs e) { new SalaryForm().ShowDialog(); }
        private void ReportsClick(object sender, EventArgs e) { new ReportsForm().ShowDialog(); }
        private void UsersClick(object sender, EventArgs e) { new UserManagementForm().ShowDialog(); }
        private void PaymentsClick(object sender, EventArgs e) { new PaymentForm().ShowDialog(); }
        private void AuditClick(object sender, EventArgs e) { new AuditLogsForm().ShowDialog(); }

        private void LogoutClick(object sender, EventArgs e)
        {
            AuthManager.Instance.Logout();
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (AuthManager.Instance.IsLoggedIn)
                AuthManager.Instance.Logout();
        }
    }
}
