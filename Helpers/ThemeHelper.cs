using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FAMS.Helpers
{
    public static class ThemeHelper
    {
        // ═══════════════════════════════════════════════════════════
        // REFINED DARK PALETTE — Premium Slate + Soft Violet
        // ═══════════════════════════════════════════════════════════
        public static readonly Color ColorBack       = Color.FromArgb(18, 18, 24);       // Rich dark slate
        public static readonly Color ColorCard       = Color.FromArgb(26, 27, 38);       // Card surface
        public static readonly Color ColorCardHover  = Color.FromArgb(34, 36, 50);       // Card hover/input focus
        public static readonly Color ColorHeader     = Color.FromArgb(22, 22, 32);       // Header bar
        public static readonly Color ColorBorder     = Color.FromArgb(48, 50, 65);       // Subtle borders
        public static readonly Color ColorBorderFocus= Color.FromArgb(124, 108, 255);    // Focus border (soft violet)

        public static readonly Color ColorPrimary    = Color.FromArgb(124, 108, 255);    // Soft Violet (primary)
        public static readonly Color ColorPrimaryLight= Color.FromArgb(160, 148, 255);   // Lighter violet
        public static readonly Color ColorAccent     = Color.FromArgb(255, 193, 77);     // Warm Gold accent
        public static readonly Color ColorSuccess    = Color.FromArgb(72, 199, 142);     // Muted Emerald
        public static readonly Color ColorDanger     = Color.FromArgb(255, 107, 107);    // Soft Rose
        public static readonly Color ColorWarning    = Color.FromArgb(255, 193, 77);     // Amber
        public static readonly Color ColorInfo       = Color.FromArgb(100, 181, 246);     // Soft Sky Blue

        public static readonly Color ColorTextPrimary  = Color.FromArgb(232, 234, 246);  // Clean white
        public static readonly Color ColorTextSecondary= Color.FromArgb(148, 152, 176);  // Muted gray
        public static readonly Color ColorTextMuted    = Color.FromArgb(98, 102, 126);   // Dimmed

        // Sidebar gradient
        public static readonly Color ColorSidebarTop   = Color.FromArgb(44, 36, 80);     // Deep purple
        public static readonly Color ColorSidebarBot   = Color.FromArgb(22, 22, 32);     // Fading to dark

        // Legacy aliases (so old code doesn't break during transition)
        public static readonly Color ColorPrimaryNeon    = ColorPrimary;
        public static readonly Color ColorSecondaryNeon  = Color.FromArgb(199, 128, 255); // Soft Lavender
        public static readonly Color ColorRoyalGold      = ColorAccent;
        public static readonly Color ColorNeonGreen      = ColorSuccess;
        public static readonly Color ColorNeonRed        = ColorDanger;
        public static readonly Color ColorNeonOrange     = ColorWarning;

        // Dimensions
        public const int InputHeight    = 36;
        public const int RowSpacing     = 48;
        public const int LabelHeight    = 20;
        public const int CardPadding    = 20;
        public const int CardRadius     = 8;

        // ═══════════════════════════════════════════════════════════
        // FORM THEME
        // ═══════════════════════════════════════════════════════════
        public static void ApplyFormTheme(Form form)
        {
            form.BackColor = ColorBack;
            form.ForeColor = ColorTextPrimary;
            form.Font = new Font("Segoe UI", 10F);
            form.StartPosition = FormStartPosition.CenterParent;

            EnableDoubleBuffer(form);

            // Fade-in
            form.Opacity = 0;
            Timer fadeTimer = new Timer { Interval = 15 };
            fadeTimer.Tick += (s, ev) =>
            {
                if (form.Opacity >= 1.0)
                { fadeTimer.Stop(); fadeTimer.Dispose(); }
                else
                { form.Opacity += 0.08; }
            };
            form.Load += (s, ev) => fadeTimer.Start();
        }

        private static void EnableDoubleBuffer(Control c)
        {
            try
            {
                typeof(Control).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.SetProperty |
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic,
                    null, c, new object[] { true });
            }
            catch { }
            foreach (Control child in c.Controls)
                EnableDoubleBuffer(child);
        }

        // ═══════════════════════════════════════════════════════════
        // STANDARD FORM LAYOUT BUILDER
        // Creates: Title bar → DataGridView → Input card (bottom)
        // ═══════════════════════════════════════════════════════════
        public static void BuildFormLayout(
            Form form, string title, int gridHeight,
            out DataGridView dgv, out Panel inputCard)
        {
            form.Text = "FAMS — " + title;
            form.Size = new Size(1000, 680);
            form.BackColor = ColorBack;
            form.Font = new Font("Segoe UI", 10F);
            ApplyFormTheme(form);

            // Title bar
            Panel titleBar = new Panel
            {
                Name = "pnlTitleBar",
                Dock = DockStyle.Top, Height = 52,
                BackColor = ColorCard, Padding = new Padding(20, 0, 0, 0)
            };
            titleBar.Paint += (s, pe) =>
            {
                // Bottom border line
                using (Pen p = new Pen(ColorBorder))
                    pe.Graphics.DrawLine(p, 0, titleBar.Height - 1, titleBar.Width, titleBar.Height - 1);
            };
            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                ForeColor = ColorTextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            titleBar.Controls.Add(lblTitle);
            form.Controls.Add(titleBar);

            // Grid
            dgv = new DataGridView();
            StyleGrid(dgv);
            dgv.Dock = DockStyle.Top;
            dgv.Height = gridHeight;
            dgv.Margin = new Padding(0);
            form.Controls.Add(dgv);

            // Input card (fills bottom)
            inputCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorBack,
                Padding = new Padding(20, 16, 20, 16)
            };
            inputCard.Paint += PaintCardBorder;
            form.Controls.Add(inputCard);

            // Correct Z-order (WinForms Dock requires reverse order)
            titleBar.BringToFront();
            dgv.BringToFront();
            inputCard.BringToFront();
        }

        private static void PaintCardBorder(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            using (Pen pen = new Pen(ColorBorder))
            {
                e.Graphics.DrawRectangle(pen, 
                    p.Padding.Left - 1, 6,
                    p.Width - p.Padding.Left - p.Padding.Right + 1,
                    p.Height - 14);
            }
        }

        // ═══════════════════════════════════════════════════════════
        // INPUT FIELD CREATION (label-above-field style)
        // ═══════════════════════════════════════════════════════════
        public static Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = ColorTextSecondary
            };
        }

        public static TextBox CreateTextField(int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, InputHeight),
                BackColor = ColorCard,
                ForeColor = ColorTextPrimary,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.None
            };

            // Wrapper panel for consistent height + border
            Panel wrapper = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, InputHeight),
                BackColor = ColorCard
            };

            wrapper.Paint += (s, pe) =>
            {
                Rectangle rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
                Color bc = txt.Focused ? ColorBorderFocus : ColorBorder;
                using (Pen pen = new Pen(bc, 1.2f))
                    pe.Graphics.DrawRectangle(pen, rect);
            };

            txt.Location = new Point(8, 7);
            txt.Size = new Size(width - 16, InputHeight - 14);
            wrapper.Controls.Add(txt);

            txt.Enter += (s, e) => { txt.BackColor = ColorCardHover; wrapper.BackColor = ColorCardHover; wrapper.Invalidate(); };
            txt.Leave += (s, e) => { txt.BackColor = ColorCard; wrapper.BackColor = ColorCard; wrapper.Invalidate(); };

            // Store wrapper reference so caller can add it
            txt.Tag = wrapper;
            return txt;
        }

        /// <summary>
        /// Add a label-above-field pair to a panel.
        /// Returns the TextBox. The wrapper panel is auto-added to the parent.
        /// </summary>
        public static TextBox AddLabeledField(Panel parent, string labelText, int x, int y, int width)
        {
            parent.Controls.Add(CreateFieldLabel(labelText, x, y));
            TextBox txt = CreateTextField(x, y + LabelHeight + 4, width);
            Panel wrapper = txt.Tag as Panel;
            if (wrapper != null)
                parent.Controls.Add(wrapper);
            else
                parent.Controls.Add(txt);
            return txt;
        }

        public static ComboBox CreateComboField(int x, int y, int width)
        {
            ComboBox cmb = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, InputHeight),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Popup,
                BackColor = ColorCard,
                ForeColor = ColorTextPrimary,
                Font = new Font("Segoe UI", 10F)
            };
            return cmb;
        }

        public static ComboBox AddLabeledCombo(Panel parent, string labelText, int x, int y, int width)
        {
            parent.Controls.Add(CreateFieldLabel(labelText, x, y));
            ComboBox cmb = CreateComboField(x, y + LabelHeight + 4, width);
            parent.Controls.Add(cmb);
            return cmb;
        }

        public static DateTimePicker AddLabeledDate(Panel parent, string labelText, int x, int y, int width)
        {
            parent.Controls.Add(CreateFieldLabel(labelText, x, y));
            DateTimePicker dtp = new DateTimePicker
            {
                Location = new Point(x, y + LabelHeight + 4),
                Size = new Size(width, InputHeight),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10F)
            };
            parent.Controls.Add(dtp);
            return dtp;
        }

        // ═══════════════════════════════════════════════════════════
        // BUTTONS
        // ═══════════════════════════════════════════════════════════
        public static Button MakeBtn(string text, Color accentColor, Point location)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(160, 38),
                BackColor = ColorCard,
                ForeColor = ColorTextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = accentColor;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, accentColor);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, accentColor);

            btn.MouseEnter += (s, e) => { btn.ForeColor = accentColor; };
            btn.MouseLeave += (s, e) => { btn.ForeColor = ColorTextPrimary; };
            return btn;
        }

        public static Button MakePrimaryBtn(string text, Point location, int width = 180)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(width, 40),
                BackColor = ColorPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ColorPrimaryLight;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 88, 220);
            return btn;
        }

        // ═══════════════════════════════════════════════════════════
        // GRID
        // ═══════════════════════════════════════════════════════════
        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = ColorCard;
            g.ForeColor = ColorTextPrimary;
            g.GridColor = ColorBorder;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 32, 48);
            g.ColumnHeadersDefaultCellStyle.ForeColor = ColorTextSecondary;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 32, 48);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorTextSecondary;
            g.ColumnHeadersHeight = 38;

            g.DefaultCellStyle.BackColor = ColorCard;
            g.DefaultCellStyle.ForeColor = ColorTextPrimary;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(48, 50, 78);
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);

            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 32, 44);
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(48, 50, 78);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = true;
            g.RowHeadersWidth = 45;
            g.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            g.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 32, 48);
            g.RowHeadersDefaultCellStyle.ForeColor = ColorTextSecondary;
            g.RowHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(48, 50, 78);
            g.RowHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            g.RowPostPaint += (s, e) =>
            {
                var grid = (DataGridView)s;
                string rowNum = (e.RowIndex + 1).ToString();
                using (var brush = new SolidBrush(grid.RowHeadersDefaultCellStyle.ForeColor))
                using (var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    var bounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
                    e.Graphics.DrawString(rowNum, grid.RowHeadersDefaultCellStyle.Font ?? grid.DefaultCellStyle.Font, brush, bounds, format);
                }
            };
            g.AllowUserToAddRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.RowTemplate.Height = 34;
        }

        // ═══════════════════════════════════════════════════════════
        // KPI CARD (Dashboard)
        // ═══════════════════════════════════════════════════════════
        public static Panel CreateKPICard(string title, string value, Color accent, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(200, 95),
                BackColor = ColorCard
            };
            card.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Left accent bar
                using (SolidBrush b = new SolidBrush(accent))
                    pe.Graphics.FillRectangle(b, 0, 0, 4, card.Height);
                // Border
                using (Pen p = new Pen(ColorBorder))
                    pe.Graphics.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
            };

            Label lblT = new Label
            {
                Text = title, Location = new Point(16, 14),
                AutoSize = true, Font = new Font("Segoe UI", 9F),
                ForeColor = ColorTextSecondary
            };
            card.Controls.Add(lblT);

            Label lblV = new Label
            {
                Text = value, Location = new Point(16, 42),
                AutoSize = true, Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold),
                ForeColor = accent
            };
            card.Controls.Add(lblV);

            return card;
        }

        // ═══════════════════════════════════════════════════════════
        // SIDEBAR
        // ═══════════════════════════════════════════════════════════
        public static void PaintSidebarGradient(Panel sidebar)
        {
            sidebar.Paint += (s, pe) =>
            {
                if (sidebar.Width <= 0 || sidebar.Height <= 0) return;
                using (LinearGradientBrush lgb = new LinearGradientBrush(
                    new Point(0, 0), new Point(0, sidebar.Height),
                    ColorSidebarTop, ColorSidebarBot))
                {
                    pe.Graphics.FillRectangle(lgb, sidebar.ClientRectangle);
                }
                // Right border
                using (Pen p = new Pen(ColorBorder))
                    pe.Graphics.DrawLine(p, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };
        }

        // ═══════════════════════════════════════════════════════════
        // LEGACY SUPPORT — old MakeTxt/AddField still work
        // ═══════════════════════════════════════════════════════════
        public static void StyleTextBox(TextBox txt)
        {
            if (txt.Tag != null && txt.Tag.ToString() == "Styled") return;
            txt.BorderStyle = BorderStyle.None;
            txt.BackColor = ColorCard;
            txt.ForeColor = ColorTextPrimary;
            txt.Font = new Font("Segoe UI", 11F);
            txt.Tag = "Styled";
        }

        public static void AddField(Panel p, string labelText, ref TextBox txt, ref int y, int txtWidth = 300)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Location = new Point(24, y),
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9F),
                ForeColor = ColorTextSecondary
            };
            p.Controls.Add(lbl);

            txt = new TextBox
            {
                Location = new Point(24, y + LabelHeight + 4),
                Size = new Size(txtWidth, InputHeight)
            };
            // Local copy for lambda capture (C# cannot capture ref params)
            TextBox localTxt = txt;
            // Use wrapper approach
            Panel wrapper = new Panel
            {
                Location = localTxt.Location,
                Size = new Size(txtWidth, InputHeight),
                BackColor = ColorCard
            };
            wrapper.Paint += (s, pe) =>
            {
                Rectangle rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
                Color bc = localTxt.Focused ? ColorBorderFocus : ColorBorder;
                using (Pen pen = new Pen(bc, 1.2f))
                    pe.Graphics.DrawRectangle(pen, rect);
            };
            localTxt.Location = new Point(8, 7);
            localTxt.Size = new Size(txtWidth - 16, InputHeight - 14);
            localTxt.BorderStyle = BorderStyle.None;
            localTxt.BackColor = ColorCard;
            localTxt.ForeColor = ColorTextPrimary;
            localTxt.Font = new Font("Segoe UI", 11F);

            localTxt.Enter += (s, e) => { localTxt.BackColor = ColorCardHover; wrapper.BackColor = ColorCardHover; wrapper.Invalidate(); };
            localTxt.Leave += (s, e) => { localTxt.BackColor = ColorCard; wrapper.BackColor = ColorCard; wrapper.Invalidate(); };

            wrapper.Controls.Add(localTxt);
            p.Controls.Add(wrapper);
            y += RowSpacing + LabelHeight;
        }

        // ═══════════════════════════════════════════════════════════
        // EXPORT TO EXCEL BUTTON INTEGRATION
        // ═══════════════════════════════════════════════════════════
        public static void AddExportButton(Form form, Panel titleBar, DataGridView dgv, string defaultFileName)
        {
            Button btnExport = new Button
            {
                Text = "Export to Excel",
                Size = new Size(130, 32),
                Location = new Point(titleBar.Width - 150, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 9F),
                BackColor = ColorCard,
                ForeColor = ColorTextPrimary
            };
            btnExport.FlatAppearance.BorderSize = 1;
            btnExport.FlatAppearance.BorderColor = ColorSuccess;
            btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, ColorSuccess);
            btnExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, ColorSuccess);

            btnExport.MouseEnter += (s, e) => btnExport.ForeColor = ColorSuccess;
            btnExport.MouseLeave += (s, e) => btnExport.ForeColor = ColorTextPrimary;

            btnExport.Click += (s, e) =>
            {
                ExportHelper.ExportToCsv(dgv, defaultFileName);
            };

            titleBar.Controls.Add(btnExport);
            btnExport.BringToFront();
        }

        public static Button AddExportButtonCustom(Form form, Panel titleBar, EventHandler onClick)
        {
            Button btnExport = new Button
            {
                Text = "Export to Excel",
                Size = new Size(130, 32),
                Location = new Point(titleBar.Width - 150, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 9F),
                BackColor = ColorCard,
                ForeColor = ColorTextPrimary
            };
            btnExport.FlatAppearance.BorderSize = 1;
            btnExport.FlatAppearance.BorderColor = ColorSuccess;
            btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, ColorSuccess);
            btnExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, ColorSuccess);

            btnExport.MouseEnter += (s, e) => btnExport.ForeColor = ColorSuccess;
            btnExport.MouseLeave += (s, e) => btnExport.ForeColor = ColorTextPrimary;

            btnExport.Click += onClick;

            titleBar.Controls.Add(btnExport);
            btnExport.BringToFront();
            return btnExport;
        }
    }
}
