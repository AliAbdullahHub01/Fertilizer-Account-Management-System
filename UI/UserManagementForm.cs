using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FAMS.DL;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public partial class UserManagementForm : Form
    {
        private int _selectedId = -1;

        public UserManagementForm()
        {
            InitializeComponent();
            ApplyTheme();
            cmbRole.Items.AddRange(new string[] { UserRole.Admin, UserRole.Accountant, UserRole.Manager });
            cmbRole.SelectedIndex = 1;
            LoadData();
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            pnlTitleBar.BackColor = ThemeHelper.ColorCard;
            pnlTitleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, pnlTitleBar.Height - 1, pnlTitleBar.Width, pnlTitleBar.Height - 1); };
            lblTitle.ForeColor = ThemeHelper.ColorTextPrimary;
            ThemeHelper.StyleGrid(dgv);
            pnlInput.BackColor = ThemeHelper.ColorBack;
            foreach (Control c in pnlInput.Controls) { if (c is Label lbl) lbl.ForeColor = ThemeHelper.ColorTextSecondary; }
            chkActive.ForeColor = ThemeHelper.ColorTextPrimary;
            WrapTextBox(txtName); WrapTextBox(txtEmail); WrapTextBox(txtPassword);
            cmbRole.BackColor = ThemeHelper.ColorCard; cmbRole.ForeColor = ThemeHelper.ColorTextPrimary;
            StyleAsPrimary(btnAdd); StyleAsOutline(btnUpdate, ThemeHelper.ColorInfo);
            StyleAsOutline(btnResetPass, ThemeHelper.ColorWarning); StyleAsOutline(btnDelete, ThemeHelper.ColorDanger);
            StyleAsOutline(btnClear, ThemeHelper.ColorTextMuted);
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

        private void LoadData()
        {
            dgv.DataSource = DatabaseManager.Instance.ExecuteQuery(
                "SELECT user_id, name, email, role, is_active, failed_login_attempts, created_date, last_login_date FROM users ORDER BY user_id");
        }
        private void ClearFields() { txtName.Clear(); txtEmail.Clear(); txtPassword.Clear(); cmbRole.SelectedIndex = 1; chkActive.Checked = true; _selectedId = -1; dgv.ClearSelection(); }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) return;
            DataGridViewRow row = dgv.SelectedRows[0];
            _selectedId = Convert.ToInt32(row.Cells["user_id"].Value);
            txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["email"].Value?.ToString() ?? "";
            txtPassword.Text = "";
            string role = row.Cells["role"].Value?.ToString() ?? UserRole.Accountant;
            cmbRole.SelectedItem = role;
            chkActive.Checked = Convert.ToBoolean(row.Cells["is_active"].Value);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            { MessageBox.Show("Name, email and password are required."); return; }
            try
            {
                string hash = PasswordHelper.Hash(txtPassword.Text);
                DatabaseManager.Instance.ExecuteNonQuery(
                    "INSERT INTO users (name,email,password_hash,role,is_active,failed_login_attempts,created_date) VALUES (@n,@e,@p,@r,@a,0,@d)",
                    new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@e", txtEmail.Text.Trim()),
                    new SqlParameter("@p", hash), new SqlParameter("@r", cmbRole.SelectedItem.ToString()),
                    new SqlParameter("@a", chkActive.Checked ? 1 : 0), new SqlParameter("@d", DateTime.Now));
                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a user first."); return; }
            try
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    "UPDATE users SET name=@n,email=@e,role=@r,is_active=@a,failed_login_attempts=0 WHERE user_id=@id",
                    new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@e", txtEmail.Text.Trim()),
                    new SqlParameter("@r", cmbRole.SelectedItem.ToString()), new SqlParameter("@a", chkActive.Checked ? 1 : 0),
                    new SqlParameter("@id", _selectedId));
                MessageBox.Show("User updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnResetPass_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a user first."); return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Enter a new password."); return; }
            string hash = PasswordHelper.Hash(txtPassword.Text);
            DatabaseManager.Instance.ExecuteNonQuery(
                "UPDATE users SET password_hash=@p, failed_login_attempts=0 WHERE user_id=@id",
                new SqlParameter("@p", hash), new SqlParameter("@id", _selectedId));
            MessageBox.Show("Password reset successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields(); LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId < 0) { MessageBox.Show("Select a user first."); return; }
            if (_selectedId == AuthManager.Instance.CurrentUser.UserId) { MessageBox.Show("Cannot delete your own account."); return; }
            if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM users WHERE user_id=@id", new SqlParameter("@id", _selectedId));
            ClearFields(); LoadData();
        }

        private void BtnClear_Click(object sender, EventArgs e) { ClearFields(); }
    }
}
