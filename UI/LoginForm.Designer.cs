namespace FAMS.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // ── lblEmail ──
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = FAMS.Helpers.ThemeHelper.ColorTextSecondary;
            this.lblEmail.Location = new System.Drawing.Point(100, 200);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.AutoSize = true;
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email Address";

            // ── txtEmail ──
            this.txtEmail.BackColor = FAMS.Helpers.ThemeHelper.ColorCard;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtEmail.ForeColor = FAMS.Helpers.ThemeHelper.ColorTextPrimary;
            this.txtEmail.Location = new System.Drawing.Point(100, 224);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(300, 22);
            this.txtEmail.TabIndex = 4;

            // ── lblPassword ──
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = FAMS.Helpers.ThemeHelper.ColorTextSecondary;
            this.lblPassword.Location = new System.Drawing.Point(100, 278);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.AutoSize = true;
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";

            // ── txtPassword ──
            this.txtPassword.BackColor = FAMS.Helpers.ThemeHelper.ColorCard;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPassword.ForeColor = FAMS.Helpers.ThemeHelper.ColorTextPrimary;
            this.txtPassword.Location = new System.Drawing.Point(100, 302);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '\u25CF';
            this.txtPassword.Size = new System.Drawing.Size(300, 22);
            this.txtPassword.TabIndex = 6;

            // ── btnLogin ──
            this.btnLogin.BackColor = FAMS.Helpers.ThemeHelper.ColorPrimary;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(100, 356);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(300, 44);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "Sign In";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // ── lblError ──
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = FAMS.Helpers.ThemeHelper.ColorDanger;
            this.lblError.Location = new System.Drawing.Point(100, 414);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(300, 40);
            this.lblError.TabIndex = 8;
            this.lblError.Text = "";
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── lblFooter ──
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFooter.ForeColor = FAMS.Helpers.ThemeHelper.ColorTextMuted;
            this.lblFooter.Location = new System.Drawing.Point(0, 490);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(500, 30);
            this.lblFooter.TabIndex = 9;
            this.lblFooter.Text = "Default: admin@fams.com / 12345678";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── LoginForm ──
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 540);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FAMS — Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblFooter;
    }
}
