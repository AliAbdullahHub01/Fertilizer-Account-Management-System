using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public class PaymentForm : Form
    {
        private PaymentService _svc = new PaymentService();
        private CustomerService _custSvc = new CustomerService();
        private VendorService _vendorSvc = new VendorService();

        private Panel pnlCustomerView, pnlVendorView;
        private Button btnToggleCustomer, btnToggleVendor;
        private DataGridView dgvCustomer, dgvVendor;

        // Customer Inputs
        private ComboBox cmbCustomer;
        private TextBox txtCustAmount;
        private ComboBox cmbCustMode;
        private DateTimePicker dtpCustDate;

        // Vendor Inputs
        private ComboBox cmbVendor;
        private TextBox txtVendorAmount;
        private TextBox txtVendorRef;
        private DateTimePicker dtpVendorDate;

        private bool _isCustomerActive = true;

        public PaymentForm()
        {
            InitializeUI();
            LoadCustomerData();
            LoadVendorData();
            SwitchView(true);
        }

        private void InitializeUI()
        {
            this.Text = "FAMS — Payment Management";
            this.Size = new Size(1100, 720);
            this.BackColor = ThemeHelper.ColorBack;
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            ThemeHelper.ApplyFormTheme(this);

            // 1. Title bar
            Panel titleBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = ThemeHelper.ColorCard };
            titleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, 51, titleBar.Width, 51); };
            Label lblTitle = new Label
            {
                Text = "Payment Management (Outstanding Balances)",
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                ForeColor = ThemeHelper.ColorTextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            titleBar.Controls.Add(lblTitle);
            this.Controls.Add(titleBar);

            // 2. Toggle Bar
            Panel toggleBar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = ThemeHelper.ColorBack, Padding = new Padding(20, 6, 20, 6) };
            btnToggleCustomer = ThemeHelper.MakeBtn("Customer Payments (Receivables)", ThemeHelper.ColorPrimary, new Point(20, 6));
            btnToggleCustomer.Size = new Size(240, 36);
            btnToggleCustomer.Click += (s, e) => SwitchView(true);
            toggleBar.Controls.Add(btnToggleCustomer);

            btnToggleVendor = ThemeHelper.MakeBtn("Vendor Payments (Payables)", ThemeHelper.ColorTextMuted, new Point(270, 6));
            btnToggleVendor.Size = new Size(240, 36);
            btnToggleVendor.Click += (s, e) => SwitchView(false);
            toggleBar.Controls.Add(btnToggleVendor);

            this.Controls.Add(toggleBar);

            // 3. Views Container
            Panel pnlViewsContainer = new Panel { Dock = DockStyle.Fill, BackColor = ThemeHelper.ColorBack };
            this.Controls.Add(pnlViewsContainer);

            // ═══════════════════════════════════════
            // CUSTOMER VIEW PANEL
            // ═══════════════════════════════════════
            pnlCustomerView = new Panel { Dock = DockStyle.Fill, BackColor = ThemeHelper.ColorBack };
            pnlViewsContainer.Controls.Add(pnlCustomerView);

            dgvCustomer = new DataGridView();
            ThemeHelper.StyleGrid(dgvCustomer);
            dgvCustomer.Dock = DockStyle.Top;
            dgvCustomer.Height = 280;
            pnlCustomerView.Controls.Add(dgvCustomer);

            Panel inputCustCard = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 15, 20, 15), BackColor = ThemeHelper.ColorBack };
            pnlCustomerView.Controls.Add(inputCustCard);

            int col1 = 20, col2 = 280, col3 = 540, col4 = 800;
            int row1 = 15;

            cmbCustomer = ThemeHelper.AddLabeledCombo(inputCustCard, "Select Customer (Balance)", col1, row1, 240);
            txtCustAmount = ThemeHelper.AddLabeledField(inputCustCard, "Payment Amount (Rs.)", col2, row1, 240);
            
            int row2 = row1 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            cmbCustMode = ThemeHelper.AddLabeledCombo(inputCustCard, "Payment Mode", col1, row2, 240);
            cmbCustMode.Items.AddRange(new string[] { "Cash", "Bank Transfer", "Cheque", "Online" });
            cmbCustMode.SelectedIndex = 0;

            dtpCustDate = ThemeHelper.AddLabeledDate(inputCustCard, "Payment Date", col2, row2, 240);

            Button btnRecordCust = ThemeHelper.MakePrimaryBtn("Record Payment", new Point(col3, row1 + 24), 220);
            btnRecordCust.Click += BtnRecordCust_Click;
            inputCustCard.Controls.Add(btnRecordCust);

            Button btnClearCust = ThemeHelper.MakeBtn("Clear", ThemeHelper.ColorTextMuted, new Point(col3, row2 + 24));
            btnClearCust.Size = new Size(220, 38);
            btnClearCust.Click += (s, e) => ClearCustomerInputs();
            inputCustCard.Controls.Add(btnClearCust);

            // ═══════════════════════════════════════
            // VENDOR VIEW PANEL
            // ═══════════════════════════════════════
            pnlVendorView = new Panel { Dock = DockStyle.Fill, BackColor = ThemeHelper.ColorBack, Visible = false };
            pnlViewsContainer.Controls.Add(pnlVendorView);

            dgvVendor = new DataGridView();
            ThemeHelper.StyleGrid(dgvVendor);
            dgvVendor.Dock = DockStyle.Top;
            dgvVendor.Height = 280;
            pnlVendorView.Controls.Add(dgvVendor);

            Panel inputVendorCard = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 15, 20, 15), BackColor = ThemeHelper.ColorBack };
            pnlVendorView.Controls.Add(inputVendorCard);

            cmbVendor = ThemeHelper.AddLabeledCombo(inputVendorCard, "Select Vendor (Outstanding Balance)", col1, row1, 240);
            txtVendorAmount = ThemeHelper.AddLabeledField(inputVendorCard, "Payment Amount (Rs.)", col2, row1, 240);

            txtVendorRef = ThemeHelper.AddLabeledField(inputVendorCard, "Reference / Receipt No", col1, row2, 240);
            dtpVendorDate = ThemeHelper.AddLabeledDate(inputVendorCard, "Payment Date", col2, row2, 240);

            Button btnRecordVendor = ThemeHelper.MakePrimaryBtn("Record Payment", new Point(col3, row1 + 24), 220);
            btnRecordVendor.Click += BtnRecordVendor_Click;
            inputVendorCard.Controls.Add(btnRecordVendor);

            Button btnClearVendor = ThemeHelper.MakeBtn("Clear", ThemeHelper.ColorTextMuted, new Point(col3, row2 + 24));
            btnClearVendor.Size = new Size(220, 38);
            btnClearVendor.Click += (s, e) => ClearVendorInputs();
            inputVendorCard.Controls.Add(btnClearVendor);

            // 4. Excel export integration
            ThemeHelper.AddExportButtonCustom(this, titleBar, (s, e) =>
            {
                if (_isCustomerActive)
                    ExportHelper.ExportToCsv(dgvCustomer, "Customer_Payments_Log.csv");
                else
                    ExportHelper.ExportToCsv(dgvVendor, "Vendor_Payments_Log.csv");
            });

            titleBar.BringToFront();
            toggleBar.BringToFront();
            pnlViewsContainer.BringToFront();
        }

        private void SwitchView(bool showCustomer)
        {
            _isCustomerActive = showCustomer;
            pnlCustomerView.Visible = showCustomer;
            pnlVendorView.Visible = !showCustomer;

            if (showCustomer)
            {
                btnToggleCustomer.BackColor = ThemeHelper.ColorPrimary;
                btnToggleCustomer.ForeColor = Color.White;
                btnToggleVendor.BackColor = ThemeHelper.ColorCard;
                btnToggleVendor.ForeColor = ThemeHelper.ColorTextSecondary;
            }
            else
            {
                btnToggleVendor.BackColor = ThemeHelper.ColorPrimary;
                btnToggleVendor.ForeColor = Color.White;
                btnToggleCustomer.BackColor = ThemeHelper.ColorCard;
                btnToggleCustomer.ForeColor = ThemeHelper.ColorTextSecondary;
            }
        }

        private void LoadCustomerData()
        {
            // Load customer payments log
            dgvCustomer.DataSource = _svc.GetCustomerPayments();
            if (dgvCustomer.Columns.Count > 0)
            {
                dgvCustomer.Columns["payment_id"].HeaderText = "ID";
                dgvCustomer.Columns["payment_id"].Width = 60;
                dgvCustomer.Columns["Customer"].HeaderText = "Customer Name";
                dgvCustomer.Columns["Customer"].Width = 180;
                dgvCustomer.Columns["amount"].HeaderText = "Amount Paid";
                dgvCustomer.Columns["amount"].DefaultCellStyle.Format = "Rs. #,##0.00";
                dgvCustomer.Columns["amount"].Width = 130;
                dgvCustomer.Columns["payment_date"].HeaderText = "Date Received";
                dgvCustomer.Columns["payment_date"].Width = 140;
                dgvCustomer.Columns["mode"].HeaderText = "Payment Mode";
                dgvCustomer.Columns["mode"].Width = 130;
                dgvCustomer.Columns["recorded_by"].HeaderText = "Recorded By";
                dgvCustomer.Columns["recorded_by"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            // Load customer dropdown items
            DataTable dt = _custSvc.GetAll();
            cmbCustomer.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["customer_id"]);
                string name = row["name"].ToString();
                decimal bal = Convert.ToDecimal(row["outstanding_receivable"]);
                cmbCustomer.Items.Add(new IdNameBalance(id, name, bal));
            }
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
        }

        private void LoadVendorData()
        {
            // Load vendor payments log
            dgvVendor.DataSource = _svc.GetVendorPayments();
            if (dgvVendor.Columns.Count > 0)
            {
                dgvVendor.Columns["payment_id"].HeaderText = "ID";
                dgvVendor.Columns["payment_id"].Width = 60;
                dgvVendor.Columns["Vendor"].HeaderText = "Vendor Name";
                dgvVendor.Columns["Vendor"].Width = 180;
                dgvVendor.Columns["amount"].HeaderText = "Amount Paid";
                dgvVendor.Columns["amount"].DefaultCellStyle.Format = "Rs. #,##0.00";
                dgvVendor.Columns["amount"].Width = 130;
                dgvVendor.Columns["payment_date"].HeaderText = "Payment Date";
                dgvVendor.Columns["payment_date"].Width = 140;
                dgvVendor.Columns["reference"].HeaderText = "Ref / Receipt";
                dgvVendor.Columns["reference"].Width = 150;
                dgvVendor.Columns["recorded_by"].HeaderText = "Recorded By";
                dgvVendor.Columns["recorded_by"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            // Load vendor dropdown items
            DataTable dt = _vendorSvc.GetAll();
            cmbVendor.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["vendor_id"]);
                string name = row["name"].ToString();
                decimal bal = Convert.ToDecimal(row["outstanding_balance"]);
                cmbVendor.Items.Add(new IdNameBalance(id, name, bal));
            }
            if (cmbVendor.Items.Count > 0) cmbVendor.SelectedIndex = 0;
        }

        private void BtnRecordCust_Click(object sender, EventArgs e)
        {
            var selected = cmbCustomer.SelectedItem as IdNameBalance;
            if (selected == null) { MessageBox.Show("Select a valid customer."); return; }

            decimal amount;
            if (!decimal.TryParse(txtCustAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid payment amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mode = cmbCustMode.SelectedItem?.ToString();
            string error;
            if (_svc.RecordCustomerPayment(selected.Id, amount, dtpCustDate.Value, mode, out error))
            {
                MessageBox.Show("Customer payment recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCustomerInputs();
                LoadCustomerData();
            }
            else
            {
                MessageBox.Show("Error recording payment: " + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRecordVendor_Click(object sender, EventArgs e)
        {
            var selected = cmbVendor.SelectedItem as IdNameBalance;
            if (selected == null) { MessageBox.Show("Select a valid vendor."); return; }

            decimal amount;
            if (!decimal.TryParse(txtVendorAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid payment amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string error;
            if (_svc.RecordVendorPayment(selected.Id, amount, dtpVendorDate.Value, txtVendorRef.Text.Trim(), out error))
            {
                MessageBox.Show("Vendor payment recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearVendorInputs();
                LoadVendorData();
            }
            else
            {
                MessageBox.Show("Error recording payment: " + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCustomerInputs()
        {
            txtCustAmount.Clear();
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
            cmbCustMode.SelectedIndex = 0;
            dtpCustDate.Value = DateTime.Now;
        }

        private void ClearVendorInputs()
        {
            txtVendorAmount.Clear();
            txtVendorRef.Clear();
            if (cmbVendor.Items.Count > 0) cmbVendor.SelectedIndex = 0;
            dtpVendorDate.Value = DateTime.Now;
        }

        private class IdNameBalance
        {
            public int Id;
            public string Name;
            public decimal Balance;
            public IdNameBalance(int id, string name, decimal balance)
            {
                Id = id;
                Name = name;
                Balance = balance;
            }
            public override string ToString()
            {
                return string.Format("{0} (Rs. {1:N2})", Name, Balance);
            }
        }
    }
}
