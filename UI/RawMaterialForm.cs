using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public partial class RawMaterialForm : Form
    {
        private MaterialService _svc = new MaterialService();
        private int _selectedId = -1;

        public RawMaterialForm()
        {
            InitializeComponent();
            ApplyTheme();
            LoadData();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            pnlTitleBar.BackColor = ThemeHelper.ColorCard;
            pnlTitleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, pnlTitleBar.Height - 1, pnlTitleBar.Width, pnlTitleBar.Height - 1); };
            lblTitle.ForeColor = ThemeHelper.ColorTextPrimary;

            // Add Excel export button
            ThemeHelper.AddExportButton(this, pnlTitleBar, dgv, "Raw_Materials_List.csv");

            ThemeHelper.StyleGrid(dgv);
            pnlInput.BackColor = ThemeHelper.ColorBack;
            foreach (Control c in pnlInput.Controls) { if (c is Label lbl) lbl.ForeColor = ThemeHelper.ColorTextSecondary; }
            WrapTextBox(txtName); WrapTextBox(txtUnit); WrapTextBox(txtCategory); WrapTextBox(txtReorder); WrapTextBox(txtCurrentQty);
            StyleAsPrimary(btnAdd); StyleAsOutline(btnUpdate, ThemeHelper.ColorInfo); StyleAsOutline(btnDelete, ThemeHelper.ColorDanger); StyleAsOutline(btnClear, ThemeHelper.ColorTextMuted);
        }

        private void WrapTextBox(TextBox txt)
        {
            Panel wrapper = new Panel { Location = txt.Location, Size = new Size(txt.Width, ThemeHelper.InputHeight), BackColor = ThemeHelper.ColorCard };
            wrapper.Paint += (s, pe) => { var rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1); Color bc = txt.Focused ? ThemeHelper.ColorBorderFocus : ThemeHelper.ColorBorder; using (Pen pen = new Pen(bc, 1.2f)) pe.Graphics.DrawRectangle(pen, rect); };
            txt.BorderStyle = BorderStyle.None; txt.BackColor = ThemeHelper.ColorCard; txt.ForeColor = ThemeHelper.ColorTextPrimary; txt.Font = new Font("Segoe UI", 11F);
            txt.Location = new Point(8, 7); txt.Size = new Size(wrapper.Width - 16, ThemeHelper.InputHeight - 14);
            txt.Enter += (s, e) => { txt.BackColor = ThemeHelper.ColorCardHover; wrapper.BackColor = ThemeHelper.ColorCardHover; wrapper.Invalidate(); };
            txt.Leave += (s, e) => { txt.BackColor = ThemeHelper.ColorCard; wrapper.BackColor = ThemeHelper.ColorCard; wrapper.Invalidate(); };
            pnlInput.Controls.Remove(txt); wrapper.Controls.Add(txt); pnlInput.Controls.Add(wrapper);
        }
        private void StyleAsPrimary(Button btn) { btn.BackColor = ThemeHelper.ColorPrimary; btn.ForeColor = Color.White; btn.FlatAppearance.BorderSize = 0; btn.FlatAppearance.MouseOverBackColor = ThemeHelper.ColorPrimaryLight; }
        private void StyleAsOutline(Button btn, Color accent) { btn.BackColor = ThemeHelper.ColorCard; btn.ForeColor = ThemeHelper.ColorTextPrimary; btn.FlatAppearance.BorderSize = 1; btn.FlatAppearance.BorderColor = accent; btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, accent); btn.MouseEnter += (s, e) => btn.ForeColor = accent; btn.MouseLeave += (s, e) => btn.ForeColor = ThemeHelper.ColorTextPrimary; }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); }
        private void ClearFields() { txtName.Clear(); txtUnit.Clear(); txtCategory.Clear(); txtReorder.Clear(); txtCurrentQty.Clear(); _selectedId = -1; dgv.ClearSelection(); }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgv.SelectedRows[0];
            _selectedId = Convert.ToInt32(row.Cells["material_id"].Value);
            txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
            txtUnit.Text = row.Cells["unit"].Value?.ToString() ?? "";
            txtCategory.Text = row.Cells["category"].Value?.ToString() ?? "";
            txtReorder.Text = Convert.ToDecimal(row.Cells["reorder_level"].Value).ToString("F2");
            txtCurrentQty.Text = Convert.ToDecimal(row.Cells["current_qty"].Value).ToString("F2");
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            decimal reorder = 0; decimal.TryParse(txtReorder.Text, out reorder);
            decimal qty = 0; decimal.TryParse(txtCurrentQty.Text, out qty);
            string error;
            RawMaterial m = new RawMaterial { Name = txtName.Text, Unit = txtUnit.Text, Category = txtCategory.Text, ReorderLevel = reorder, CurrentQty = qty };
            if (_svc.Add(m, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a material first."); return; }
            decimal reorder = 0; decimal.TryParse(txtReorder.Text, out reorder);
            decimal qty = 0; decimal.TryParse(txtCurrentQty.Text, out qty);
            string error;
            RawMaterial m = new RawMaterial { MaterialId = _selectedId, Name = txtName.Text, Unit = txtUnit.Text, Category = txtCategory.Text, ReorderLevel = reorder, CurrentQty = qty };
            if (_svc.Update(m, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a material first."); return; }
            if (MessageBox.Show("Delete this material?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string error;
            if (_svc.Delete(_selectedId, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnClear_Click(object sender, EventArgs e) { ClearFields(); }
    }
}
