using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public class SalaryForm : Form
    {
        private SalaryService _svc = new SalaryService();
        private DataGridView dgv;
        private TextBox txtName, txtDesignation, txtDept, txtMonthlySalary, txtPaidAmount;
        private DateTimePicker dtpDate;
        private NumericUpDown nudMonth, nudYear;
        private Button btnAdd, btnDelete, btnFilter;
        private Label lblTotal;

        public SalaryForm() { InitializeUI(); LoadData(); }

        private void InitializeUI()
        {
            this.Text = "FAMS — Salary Management";
            this.Size = new Size(1000, 700);
            this.BackColor = ThemeHelper.ColorBack;
            this.Font = new Font("Segoe UI", 10F);
            ThemeHelper.ApplyFormTheme(this);

            // Title bar
            Panel titleBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = ThemeHelper.ColorCard };
            titleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, 51, titleBar.Width, 51); };
            Label lblTitle = new Label
            {
                Text = "Salary Management",
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                ForeColor = ThemeHelper.ColorTextPrimary,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            titleBar.Controls.Add(lblTitle);
            this.Controls.Add(titleBar);

            // Filter row
            Panel filterPanel = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = ThemeHelper.ColorBack, Padding = new Padding(20, 8, 20, 8) };
            filterPanel.Controls.Add(new Label { Text = "Month:", Location = new Point(5, 12), AutoSize = true, ForeColor = ThemeHelper.ColorTextSecondary });
            nudMonth = new NumericUpDown { Location = new Point(60, 8), Size = new Size(55, 30), Minimum = 1, Maximum = 12, Value = DateTime.Now.Month,
                BackColor = ThemeHelper.ColorCard, ForeColor = ThemeHelper.ColorTextPrimary };
            filterPanel.Controls.Add(nudMonth);
            filterPanel.Controls.Add(new Label { Text = "Year:", Location = new Point(125, 12), AutoSize = true, ForeColor = ThemeHelper.ColorTextSecondary });
            nudYear = new NumericUpDown { Location = new Point(165, 8), Size = new Size(70, 30), Minimum = 2020, Maximum = 2040, Value = DateTime.Now.Year,
                BackColor = ThemeHelper.ColorCard, ForeColor = ThemeHelper.ColorTextPrimary };
            filterPanel.Controls.Add(nudYear);
            btnFilter = ThemeHelper.MakeBtn("Filter", ThemeHelper.ColorPrimary, new Point(248, 5));
            btnFilter.Size = new Size(80, 32); btnFilter.Click += (s, e) => LoadFiltered();
            filterPanel.Controls.Add(btnFilter);
            lblTotal = new Label { Text = "Total: Rs. 0.00", Location = new Point(345, 12), AutoSize = true,
                ForeColor = ThemeHelper.ColorWarning, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold) };
            filterPanel.Controls.Add(lblTotal);
            this.Controls.Add(filterPanel);

            // Grid
            dgv = new DataGridView();
            ThemeHelper.StyleGrid(dgv);
            dgv.Dock = DockStyle.Top; dgv.Height = 260;
            this.Controls.Add(dgv);

            // Input card
            Panel inputCard = new Panel { Dock = DockStyle.Fill, BackColor = ThemeHelper.ColorBack, Padding = new Padding(20, 16, 20, 16) };
            this.Controls.Add(inputCard);

            int col1 = 28, col2 = 280, col3 = 530;
            int row1 = 16;

            txtName        = ThemeHelper.AddLabeledField(inputCard, "Employee Name", col1, row1, 220);
            txtDesignation = ThemeHelper.AddLabeledField(inputCard, "Designation", col2, row1, 220);

            int row2 = row1 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtDept          = ThemeHelper.AddLabeledField(inputCard, "Department", col1, row2, 220);
            txtMonthlySalary = ThemeHelper.AddLabeledField(inputCard, "Monthly Salary (Rs.)", col2, row2, 220);

            int row3 = row2 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtPaidAmount = ThemeHelper.AddLabeledField(inputCard, "Paid Amount (Rs.)", col1, row3, 220);
            dtpDate       = ThemeHelper.AddLabeledDate(inputCard, "Payment Date", col2, row3, 200);

            // Buttons
            btnAdd = ThemeHelper.MakePrimaryBtn("Record Payment", new Point(col3, row1 + 24), 180);
            btnAdd.Click += BtnAdd_Click; inputCard.Controls.Add(btnAdd);

            btnDelete = ThemeHelper.MakeBtn("Delete Selected", ThemeHelper.ColorDanger, new Point(col3, row1 + 72));
            btnDelete.Size = new Size(180, 38); btnDelete.Click += BtnDelete_Click; inputCard.Controls.Add(btnDelete);

            // Add Excel export button
            ThemeHelper.AddExportButton(this, titleBar, dgv, "Salaries_Log.csv");

            titleBar.BringToFront(); filterPanel.BringToFront(); dgv.BringToFront(); inputCard.BringToFront();
        }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); UpdateTotal(); }
        private void LoadFiltered() { dgv.DataSource = _svc.GetByMonth((int)nudMonth.Value, (int)nudYear.Value); decimal t = _svc.GetTotalByMonth((int)nudMonth.Value, (int)nudYear.Value); lblTotal.Text = string.Format("Total: Rs. {0:N2}", t); }
        private void UpdateTotal() { decimal t = _svc.GetTotalByMonth(DateTime.Now.Month, DateTime.Now.Year); lblTotal.Text = string.Format("This Month: Rs. {0:N2}", t); }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            decimal monthly = 0, paid;
            decimal.TryParse(txtMonthlySalary.Text, out monthly);
            if (!decimal.TryParse(txtPaidAmount.Text, out paid) || paid <= 0) { MessageBox.Show("Enter a valid paid amount."); return; }
            string error;
            SalaryRecord s = new SalaryRecord { EmployeeName = txtName.Text, Designation = txtDesignation.Text, Department = txtDept.Text, MonthlySalary = monthly, PaidAmount = paid, PaymentDate = dtpDate.Value, Month = dtpDate.Value.Month, Year = dtpDate.Value.Year };
            if (_svc.Add(s, out error)) { txtName.Clear(); txtDesignation.Clear(); txtDept.Clear(); txtMonthlySalary.Clear(); txtPaidAmount.Clear(); LoadData(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select a salary record."); return; }
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["salary_id"].Value);
            string error; _svc.Delete(id, out error); LoadData();
        }
    }
}
