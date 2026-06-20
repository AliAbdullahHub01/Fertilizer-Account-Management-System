using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public partial class VendorForm : Form
    {
        private VendorService _svc = new VendorService();
        private int _selectedId = -1;

        public VendorForm()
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

            // Add Excel export button with options
            ThemeHelper.AddExportButtonCustom(this, pnlTitleBar, BtnExport_Click);

            // Grid
            ThemeHelper.StyleGrid(dgv);

            // Input card
            pnlInput.BackColor = ThemeHelper.ColorBack;

            // Labels
            foreach (Control c in pnlInput.Controls)
            {
                if (c is Label lbl) lbl.ForeColor = ThemeHelper.ColorTextSecondary;
            }

            // TextBoxes — wrap in bordered panels
            WrapTextBox(txtName);
            WrapTextBox(txtContact);
            WrapTextBox(txtAddress);
            WrapTextBox(txtNtn);

            // Buttons
            StyleAsPrimary(btnAdd);
            StyleAsOutline(btnUpdate, ThemeHelper.ColorInfo);
            StyleAsOutline(btnDelete, ThemeHelper.ColorDanger);
            StyleAsOutline(btnClear, ThemeHelper.ColorTextMuted);
        }

        private void WrapTextBox(TextBox txt)
        {
            Panel wrapper = new Panel
            {
                Location = txt.Location,
                Size = new Size(txt.Width, ThemeHelper.InputHeight),
                BackColor = ThemeHelper.ColorCard
            };
            wrapper.Paint += (s, pe) =>
            {
                Rectangle rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
                Color bc = txt.Focused ? ThemeHelper.ColorBorderFocus : ThemeHelper.ColorBorder;
                using (Pen pen = new Pen(bc, 1.2f))
                    pe.Graphics.DrawRectangle(pen, rect);
            };

            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = ThemeHelper.ColorCard;
            txt.ForeColor = ThemeHelper.ColorTextPrimary;
            txt.Font = new Font("Segoe UI", 11F);
            txt.Location = new Point(8, 7);
            txt.Size = new Size(wrapper.Width - 16, ThemeHelper.InputHeight - 14);

            txt.Enter += (s, e) => { txt.BackColor = ThemeHelper.ColorCardHover; wrapper.BackColor = ThemeHelper.ColorCardHover; wrapper.Invalidate(); };
            txt.Leave += (s, e) => { txt.BackColor = ThemeHelper.ColorCard; wrapper.BackColor = ThemeHelper.ColorCard; wrapper.Invalidate(); };

            pnlInput.Controls.Remove(txt);
            wrapper.Controls.Add(txt);
            pnlInput.Controls.Add(wrapper);
        }

        private void StyleAsPrimary(Button btn)
        {
            btn.BackColor = ThemeHelper.ColorPrimary;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ThemeHelper.ColorPrimaryLight;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 88, 220);
        }

        private void StyleAsOutline(Button btn, Color accent)
        {
            btn.BackColor = ThemeHelper.ColorCard;
            btn.ForeColor = ThemeHelper.ColorTextPrimary;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, accent);
            btn.MouseEnter += (s, e) => btn.ForeColor = accent;
            btn.MouseLeave += (s, e) => btn.ForeColor = ThemeHelper.ColorTextPrimary;
        }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); }
        private void ClearFields() { txtName.Clear(); txtContact.Clear(); txtAddress.Clear(); txtNtn.Clear(); _selectedId = -1; dgv.ClearSelection(); }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgv.SelectedRows[0];
            _selectedId = Convert.ToInt32(row.Cells["vendor_id"].Value);
            txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
            txtContact.Text = row.Cells["contact_number"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["address"].Value?.ToString() ?? "";
            txtNtn.Text = row.Cells["ntn"].Value?.ToString() ?? "";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string error;
            Vendor v = new Vendor { Name = txtName.Text, ContactNumber = txtContact.Text, Address = txtAddress.Text, Ntn = txtNtn.Text };
            if (_svc.Add(v, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a vendor first."); return; }
            string error;
            Vendor v = new Vendor { VendorId = _selectedId, Name = txtName.Text, ContactNumber = txtContact.Text, Address = txtAddress.Text, Ntn = txtNtn.Text };
            if (_svc.Update(v, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a vendor first."); return; }
            if (MessageBox.Show("Delete this vendor?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string error;
            if (_svc.Delete(_selectedId, out error)) { LoadData(); ClearFields(); }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            ContextMenuStrip menu = new ContextMenuStrip
            {
                BackColor = ThemeHelper.ColorCard,
                ForeColor = ThemeHelper.ColorTextPrimary,
                RenderMode = ToolStripRenderMode.Professional
            };

            menu.Items.Add("Export Vendor List", null, (s, ev) =>
            {
                ExportHelper.ExportToCsv(dgv, "Vendor_List.csv");
            });

            menu.Items.Add("Export Vendor Supplies Report", null, (s, ev) =>
            {
                try
                {
                    DataTable dt = _svc.GetVendorSuppliesReport();
                    ExportHelper.ExportToCsv(dt, "Vendor_Supplies_Report.csv");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating supplies report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });

            Button btn = sender as Button;
            if (btn != null)
            {
                menu.Show(btn, new Point(0, btn.Height));
            }
        }
    }
}
