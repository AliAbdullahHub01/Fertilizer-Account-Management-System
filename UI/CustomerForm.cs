using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public partial class CustomerForm : Form
    {
        private CustomerService _svc = new CustomerService();
        private int _selectedId = -1;

        public CustomerForm()
        {
            InitializeComponent();
            ApplyTheme();
            LoadData();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            // Title bar
            pnlTitleBar.BackColor = ThemeHelper.ColorCard;
            pnlTitleBar.Paint += (s, pe) =>
            { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, pnlTitleBar.Height - 1, pnlTitleBar.Width, pnlTitleBar.Height - 1); };
            lblTitle.ForeColor = ThemeHelper.ColorTextPrimary;

            // Add Excel export button
            ThemeHelper.AddExportButton(this, pnlTitleBar, dgv, "Customers_List.csv");

            ThemeHelper.StyleGrid(dgv);
            pnlInput.BackColor = ThemeHelper.ColorBack;
            foreach (Control c in pnlInput.Controls)
            { if (c is Label lbl) lbl.ForeColor = ThemeHelper.ColorTextSecondary; }
            WrapTextBox(txtName); WrapTextBox(txtContact); WrapTextBox(txtAddress); WrapTextBox(txtCreditLimit);
            StyleAsPrimary(btnAdd);
            StyleAsOutline(btnUpdate, ThemeHelper.ColorInfo);
            StyleAsOutline(btnDelete, ThemeHelper.ColorDanger);
            StyleAsOutline(btnClear, ThemeHelper.ColorTextMuted);
        }

        private void WrapTextBox(TextBox txt)
        {
            Panel wrapper = new Panel { Location = txt.Location, Size = new Size(txt.Width, ThemeHelper.InputHeight), BackColor = ThemeHelper.ColorCard };
            wrapper.Paint += (s, pe) =>
            {
                Rectangle rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
                Color bc = txt.Focused ? ThemeHelper.ColorBorderFocus : ThemeHelper.ColorBorder;
                using (Pen pen = new Pen(bc, 1.2f)) pe.Graphics.DrawRectangle(pen, rect);
            };
            txt.BorderStyle = BorderStyle.None; txt.BackColor = ThemeHelper.ColorCard; txt.ForeColor = ThemeHelper.ColorTextPrimary; txt.Font = new Font("Segoe UI", 11F);
            txt.Location = new Point(8, 7); txt.Size = new Size(wrapper.Width - 16, ThemeHelper.InputHeight - 14);
            txt.Enter += (s, e) => { txt.BackColor = ThemeHelper.ColorCardHover; wrapper.BackColor = ThemeHelper.ColorCardHover; wrapper.Invalidate(); };
            txt.Leave += (s, e) => { txt.BackColor = ThemeHelper.ColorCard; wrapper.BackColor = ThemeHelper.ColorCard; wrapper.Invalidate(); };
            pnlInput.Controls.Remove(txt); wrapper.Controls.Add(txt); pnlInput.Controls.Add(wrapper);
        }

        private void StyleAsPrimary(Button btn) { btn.BackColor = ThemeHelper.ColorPrimary; btn.ForeColor = Color.White; btn.FlatAppearance.BorderSize = 0; btn.FlatAppearance.MouseOverBackColor = ThemeHelper.ColorPrimaryLight; }
        private void StyleAsOutline(Button btn, Color accent)
        { btn.BackColor = ThemeHelper.ColorCard; btn.ForeColor = ThemeHelper.ColorTextPrimary; btn.FlatAppearance.BorderSize = 1; btn.FlatAppearance.BorderColor = accent; btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, accent); btn.MouseEnter += (s, e) => btn.ForeColor = accent; btn.MouseLeave += (s, e) => btn.ForeColor = ThemeHelper.ColorTextPrimary; }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); }
        private void ClearFields() { txtName.Clear(); txtContact.Clear(); txtAddress.Clear(); txtCreditLimit.Clear(); _selectedId = -1; dgv.ClearSelection(); }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgv.SelectedRows[0];
            _selectedId = Convert.ToInt32(row.Cells["customer_id"].Value);
            txtName.Text = row.Cells["name"].Value.ToString();
            txtContact.Text = row.Cells["contact_number"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["address"].Value?.ToString() ?? "";
            txtCreditLimit.Text = Convert.ToDecimal(row.Cells["credit_limit"].Value).ToString("F2");
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            decimal limit = 0;
            if (!string.IsNullOrWhiteSpace(txtCreditLimit.Text) && !decimal.TryParse(txtCreditLimit.Text, out limit))
            { MessageBox.Show("Credit limit must be a number."); return; }
            string error;
            Customer c = new Customer(txtName.Text, txtContact.Text, txtAddress.Text, limit);
            if (_svc.Add(c, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a customer first."); return; }
            decimal limit = 0;
            if (!string.IsNullOrWhiteSpace(txtCreditLimit.Text) && !decimal.TryParse(txtCreditLimit.Text, out limit))
            { MessageBox.Show("Credit limit must be a number."); return; }
            string error;
            Customer c = new Customer(txtName.Text, txtContact.Text, txtAddress.Text, limit);
            c.CustomerId = _selectedId;
            if (_svc.Update(c, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a customer first."); return; }
            if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string error;
            if (_svc.Delete(_selectedId, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void CustomerForm_Load(object sender, EventArgs e)
        {

        }
    }
}
