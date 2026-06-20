using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FAMS.Helpers;

namespace FAMS.UI
{
    public class WelcomeForm : Form
    {
        private Timer _pulseTimer;
        private float _promptAlpha = 1.0f;
        private bool _pulseDown = true;

        public WelcomeForm()
        {
            this.Text = "FAMS — Welcome";
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = ThemeHelper.ColorBack;
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;

            _pulseTimer = new Timer { Interval = 25 };
            _pulseTimer.Tick += PulseTimer_Tick;
            _pulseTimer.Start();

            this.Click += WelcomeForm_Click;
            this.KeyDown += WelcomeForm_KeyDown;
        }

        private void PulseTimer_Tick(object sender, EventArgs e)
        {
            if (_pulseDown)
            {
                _promptAlpha -= 0.02f;
                if (_promptAlpha <= 0.2f) { _promptAlpha = 0.2f; _pulseDown = false; }
            }
            else
            {
                _promptAlpha += 0.02f;
                if (_promptAlpha >= 1.0f) { _promptAlpha = 1.0f; _pulseDown = true; }
            }
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = this.Width;
            int h = this.Height;

            // Soft radial glow — violet
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(w / 4, h / 4, w / 2, h / 2);
                using (PathGradientBrush pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(35, ThemeHelper.ColorPrimary);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pgb, w / 4, h / 4, w / 2, h / 2);
                }
            }

            // Logo
            string logoText = "◈ FAMS";
            using (Font logoFont = new Font("Segoe UI Semibold", 72F, FontStyle.Bold))
            {
                SizeF logoSize = g.MeasureString(logoText, logoFont);
                float lx = (w - logoSize.Width) / 2;
                float ly = h / 2 - logoSize.Height - 10;
                using (SolidBrush b = new SolidBrush(Color.White))
                    g.DrawString(logoText, logoFont, b, lx, ly);
            }

            // Subtitle
            string subText = "Finance & Accounts Management System";
            using (Font subFont = new Font("Segoe UI Semibold", 18F))
            {
                SizeF subSize = g.MeasureString(subText, subFont);
                float sx = (w - subSize.Width) / 2;
                using (SolidBrush b = new SolidBrush(ThemeHelper.ColorAccent))
                    g.DrawString(subText, subFont, b, sx, h / 2 + 15);
            }

            // Brand
            string brandText = "Roshan Fertilizer, Faisalabad";
            using (Font brandFont = new Font("Segoe UI", 11F, FontStyle.Italic))
            {
                SizeF brandSize = g.MeasureString(brandText, brandFont);
                float bx = (w - brandSize.Width) / 2;
                using (SolidBrush b = new SolidBrush(ThemeHelper.ColorTextSecondary))
                    g.DrawString(brandText, brandFont, b, bx, h / 2 + 55);
            }

            // Pulsing prompt
            string promptText = "CLICK ANYWHERE TO CONTINUE";
            using (Font promptFont = new Font("Segoe UI", 12F, FontStyle.Bold))
            {
                SizeF promptSize = g.MeasureString(promptText, promptFont);
                float px = (w - promptSize.Width) / 2;
                int pAlpha = (int)(_promptAlpha * 255);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(pAlpha, ThemeHelper.ColorTextMuted)))
                    g.DrawString(promptText, promptFont, b, px, h - 150);
            }
        }

        private void WelcomeForm_Click(object sender, EventArgs e) { EnterLogin(); }
        private void WelcomeForm_KeyDown(object sender, KeyEventArgs e) { EnterLogin(); }

        private void EnterLogin()
        {
            _pulseTimer.Stop();
            Timer fadeOut = new Timer { Interval = 10 };
            fadeOut.Tick += (s, ev) =>
            {
                if (this.Opacity <= 0)
                {
                    fadeOut.Stop(); fadeOut.Dispose();
                    this.Hide();
                    using (LoginForm login = new LoginForm()) { login.ShowDialog(); }
                    this.Close();
                }
                else { this.Opacity -= 0.08; }
            };
            fadeOut.Start();
        }
    }
}
