using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FAMS.DL;
using FAMS.Models;
using FAMS.BL;
using FAMS.Helpers;

namespace FAMS.UI
{
    /// <summary>
    /// Login screen — authenticates users and redirects to role-specific dashboard.
    /// FR-AUTH-01: Login with email/password, account lockout after 5 failed attempts.
    /// </summary>
    public partial class LoginForm : Form
    {
        private AuthManager _authManager;

        public LoginForm()
        {
            InitializeComponent();
            
            ThemeHelper.ApplyFormTheme(this);

            // Wrap text fields in bordered panels
            WrapField(txtEmail);
            WrapField(txtPassword);

            // Style Sign In button
            btnLogin.BackColor = ThemeHelper.ColorPrimary;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = ThemeHelper.ColorPrimaryLight;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 88, 220);

            // Initialize database and seed default admin
            try
            {
                DatabaseManager.Instance.InitializeDatabase();
                _authManager = AuthManager.Instance;
                _authManager.CreateDefaultAdmin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Failed to initialize database:\n" + ex.Message,
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WrapField(TextBox txt)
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

            int tabIdx = txt.TabIndex;
            txt.Location = new Point(10, 8);
            txt.Size = new Size(wrapper.Width - 20, ThemeHelper.InputHeight - 16);
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = ThemeHelper.ColorCard;
            txt.ForeColor = ThemeHelper.ColorTextPrimary;

            this.Controls.Remove(txt);
            wrapper.Controls.Add(txt);
            this.Controls.Add(wrapper);
            txt.TabIndex = tabIdx;

            txt.Enter += (s, e) => { txt.BackColor = ThemeHelper.ColorCardHover; wrapper.BackColor = ThemeHelper.ColorCardHover; wrapper.Invalidate(); };
            txt.Leave += (s, e) => { txt.BackColor = ThemeHelper.ColorCard; wrapper.BackColor = ThemeHelper.ColorCard; wrapper.Invalidate(); };
        }

        /// <summary>
        /// Handles the Sign In button click.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email))
            {
                lblError.Text = "Please enter your email address.";
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "Please enter your password.";
                txtPassword.Focus();
                return;
            }

            // Attempt login
            string errorMessage;
            User user = _authManager.Login(email, password, out errorMessage);

            if (user == null)
            {
                lblError.Text = errorMessage;
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Login successful — open dashboard
            this.Hide();
            DashboardForm dashboard = new DashboardForm(user);
            dashboard.ShowDialog();

            // When dashboard closes (logout), show login again
            txtPassword.Clear();
            lblError.Text = "";
            this.Show();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = this.Width;

            // Soft radial glow at top
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(w / 4, -30, w / 2, 250);
                using (PathGradientBrush pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(30, ThemeHelper.ColorPrimary);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pgb, w / 4, -30, w / 2, 250);
                }
            }

            // Logo
            string logoText = "◈ FAMS";
            using (Font logoFont = new Font("Segoe UI Semibold", 34F, FontStyle.Bold))
            {
                SizeF logoSize = g.MeasureString(logoText, logoFont);
                float lx = (w - logoSize.Width) / 2;
                float ly = 45;
                using (SolidBrush b = new SolidBrush(Color.White))
                    g.DrawString(logoText, logoFont, b, lx, ly);
            }

            // Subtitle
            string subText = "Finance & Accounts Management System";
            using (Font subFont = new Font("Segoe UI", 10F))
            {
                SizeF subSize = g.MeasureString(subText, subFont);
                float sx = (w - subSize.Width) / 2;
                using (SolidBrush b = new SolidBrush(ThemeHelper.ColorTextSecondary))
                    g.DrawString(subText, subFont, b, sx, 100);
            }

            // Company
            string compText = "Roshan Fertilizer, Faisalabad";
            using (Font compFont = new Font("Segoe UI", 9F, FontStyle.Italic))
            {
                SizeF compSize = g.MeasureString(compText, compFont);
                float cx = (w - compSize.Width) / 2;
                using (SolidBrush b = new SolidBrush(ThemeHelper.ColorTextMuted))
                    g.DrawString(compText, compFont, b, cx, 125);
            }

            // Divider line
            using (Pen p = new Pen(ThemeHelper.ColorBorder))
                g.DrawLine(p, 100, 165, w - 100, 165);
        }
    }
}
