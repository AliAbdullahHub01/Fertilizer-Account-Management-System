namespace FAMS.UI
{
    partial class UserManagementForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnResetPass = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.pnlTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.SuspendLayout();
            // pnlTitleBar
            this.pnlTitleBar.Controls.Add(this.lblTitle);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Name = "pnlTitleBar"; this.pnlTitleBar.Size = new System.Drawing.Size(1000, 52);
            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblTitle.Text = "User Management (Admin Only)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // dgv
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgv.Location = new System.Drawing.Point(0, 52); this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1000, 280); this.dgv.TabIndex = 1;
            this.dgv.SelectionChanged += new System.EventHandler(this.Dgv_SelectionChanged);
            // pnlInput
            this.pnlInput.Controls.Add(this.lblName); this.pnlInput.Controls.Add(this.txtName);
            this.pnlInput.Controls.Add(this.lblEmail); this.pnlInput.Controls.Add(this.txtEmail);
            this.pnlInput.Controls.Add(this.lblPassword); this.pnlInput.Controls.Add(this.txtPassword);
            this.pnlInput.Controls.Add(this.lblRole); this.pnlInput.Controls.Add(this.cmbRole);
            this.pnlInput.Controls.Add(this.chkActive);
            this.pnlInput.Controls.Add(this.btnAdd); this.pnlInput.Controls.Add(this.btnUpdate);
            this.pnlInput.Controls.Add(this.btnResetPass); this.pnlInput.Controls.Add(this.btnDelete);
            this.pnlInput.Controls.Add(this.btnClear);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInput.Location = new System.Drawing.Point(0, 332); this.pnlInput.Name = "pnlInput";
            this.pnlInput.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            // Row 1
            this.lblName.AutoSize = true; this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblName.Location = new System.Drawing.Point(28, 16); this.lblName.Text = "Full Name";
            this.txtName.Location = new System.Drawing.Point(28, 40); this.txtName.Size = new System.Drawing.Size(240, 36); this.txtName.TabIndex = 1;
            this.lblEmail.AutoSize = true; this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblEmail.Location = new System.Drawing.Point(300, 16); this.lblEmail.Text = "Email Address";
            this.txtEmail.Location = new System.Drawing.Point(300, 40); this.txtEmail.Size = new System.Drawing.Size(240, 36); this.txtEmail.TabIndex = 3;
            // Row 2
            this.lblPassword.AutoSize = true; this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPassword.Location = new System.Drawing.Point(28, 84); this.lblPassword.Text = "Password";
            this.txtPassword.Location = new System.Drawing.Point(28, 108); this.txtPassword.Size = new System.Drawing.Size(240, 36);
            this.txtPassword.PasswordChar = '\u25CF'; this.txtPassword.TabIndex = 5;
            this.lblRole.AutoSize = true; this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblRole.Location = new System.Drawing.Point(300, 84); this.lblRole.Text = "Role";
            this.cmbRole.Location = new System.Drawing.Point(300, 108); this.cmbRole.Size = new System.Drawing.Size(240, 36);
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FlatStyle = System.Windows.Forms.FlatStyle.Popup; this.cmbRole.TabIndex = 7;
            // Row 3
            this.chkActive.Location = new System.Drawing.Point(28, 160); this.chkActive.Text = "Account Active";
            this.chkActive.Checked = true; this.chkActive.AutoSize = true; this.chkActive.TabIndex = 8;
            // Buttons
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAdd.Location = new System.Drawing.Point(620, 20); this.btnAdd.Size = new System.Drawing.Size(180, 40); this.btnAdd.Text = "Add User";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnUpdate.Location = new System.Drawing.Point(620, 68); this.btnUpdate.Size = new System.Drawing.Size(180, 38); this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);
            this.btnResetPass.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnResetPass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetPass.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnResetPass.Location = new System.Drawing.Point(620, 112); this.btnResetPass.Size = new System.Drawing.Size(180, 38); this.btnResetPass.Text = "Reset Password";
            this.btnResetPass.Click += new System.EventHandler(this.BtnResetPass_Click);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnDelete.Location = new System.Drawing.Point(620, 156); this.btnDelete.Size = new System.Drawing.Size(180, 38); this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnClear.Location = new System.Drawing.Point(620, 200); this.btnClear.Size = new System.Drawing.Size(180, 38); this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // UserManagementForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.pnlInput); this.Controls.Add(this.dgv); this.Controls.Add(this.pnlTitleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "UserManagementForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FAMS — User Management (Admin Only)";
            this.pnlTitleBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.pnlInput.ResumeLayout(false); this.pnlInput.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblName, lblEmail, lblPassword, lblRole;
        private System.Windows.Forms.TextBox txtName, txtEmail, txtPassword;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnResetPass, btnDelete, btnClear;
    }
}
