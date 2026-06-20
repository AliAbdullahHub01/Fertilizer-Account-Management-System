using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public class ExpenseForm : Form
    {
        private ExpenseService _svc = new ExpenseService();
        private DataGridView dgv;
        private ComboBox cmbCategory;
        private TextBox txtSubCat, txtDesc, txtAmount;
        private DateTimePicker dtpDate;
        private NumericUpDown nudMonth, nudYear;
        private Button btnFilter, btnAdd, btnDelete;
        private Label lblTotal;

        public ExpenseForm() { InitializeUI(); LoadData(); }

        private void InitializeUI()
        {
            this.Text = "FAMS — Expense Management";
            this.Size = new Size(1000, 700);
            this.BackColor = ThemeHelper.ColorBack;
            this.Font = new Font("Segoe UI", 10F);
            ThemeHelper.ApplyFormTheme(this);

            // Title bar
            Panel titleBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = ThemeHelper.ColorCard };
            titleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, 51, titleBar.Width, 51); };
            Label lblTitle = new Label
            {
                Text = "Expense Management",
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
            dgv.Dock = DockStyle.Top; dgv.Height = 280;
            this.Controls.Add(dgv);

            // Input card
            Panel inputCard = new Panel { Dock = DockStyle.Fill, BackColor = ThemeHelper.ColorBack, Padding = new Padding(20, 16, 20, 16) };
            this.Controls.Add(inputCard);

            int col1 = 28, col2 = 280, col3 = 530;
            int row1 = 16;

            inputCard.Controls.Add(ThemeHelper.CreateFieldLabel("Category", col1, row1));
            cmbCategory = ThemeHelper.CreateComboField(col1, row1 + ThemeHelper.LabelHeight + 4, 220);
            cmbCategory.Items.AddRange(ExpenseRecord.Categories);
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            inputCard.Controls.Add(cmbCategory);

            txtSubCat = ThemeHelper.AddLabeledField(inputCard, "Sub-Category", col2, row1, 220);
            txtAmount = ThemeHelper.AddLabeledField(inputCard, "Amount (Rs.)", col3, row1, 160);

            int row2 = row1 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtDesc = ThemeHelper.AddLabeledField(inputCard, "Description", col1, row2, 470);
            dtpDate = ThemeHelper.AddLabeledDate(inputCard, "Date", col3, row2, 160);

            // Buttons
            int row3 = row2 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight + 8;
            btnAdd = ThemeHelper.MakePrimaryBtn("Record Expense", new Point(col1, row3), 180);
            btnAdd.Click += BtnAdd_Click; inputCard.Controls.Add(btnAdd);

            btnDelete = ThemeHelper.MakeBtn("Delete Selected", ThemeHelper.ColorDanger, new Point(col1 + 200, row3));
            btnDelete.Size = new Size(160, 40); btnDelete.Click += BtnDelete_Click; inputCard.Controls.Add(btnDelete);

            // Add Excel export button
            ThemeHelper.AddExportButton(this, titleBar, dgv, "Expenses_Log.csv");

            titleBar.BringToFront(); filterPanel.BringToFront(); dgv.BringToFront(); inputCard.BringToFront();
        }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); UpdateTotal(); }
        private void LoadFiltered()
        {
            dgv.DataSource = _svc.GetByMonth((int)nudMonth.Value, (int)nudYear.Value);
            decimal total = _svc.GetTotalByMonth((int)nudMonth.Value, (int)nudYear.Value);
            lblTotal.Text = string.Format("Total: Rs. {0:N2}", total);
        }
        private void UpdateTotal()
        {
            decimal total = _svc.GetTotalByMonth(DateTime.Now.Month, DateTime.Now.Year);
            lblTotal.Text = string.Format("This Month: Rs. {0:N2}", total);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
            { MessageBox.Show("Enter a valid amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            string error;
            ExpenseRecord r = new ExpenseRecord
            {
                Category = cmbCategory.SelectedItem?.ToString() ?? "",
                SubCategory = txtSubCat.Text, Description = txtDesc.Text,
                Amount = amount, Date = dtpDate.Value
            };
            if (_svc.Add(r, out error)) { txtSubCat.Clear(); txtDesc.Clear(); txtAmount.Clear(); LoadData(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Select an expense record."); return; }
            if (MessageBox.Show("Delete this expense?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["expense_id"].Value);
            string error;
            _svc.Delete(id, out error);
            LoadData();
        }
    }
}
