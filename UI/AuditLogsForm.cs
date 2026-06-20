using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.BL;

namespace FAMS.UI
{
    public class AuditLogsForm : Form
    {
        private AuditService _svc = AuditService.Instance;
        private DataGridView dgv;
        private TextBox txtUser, txtTable;
        private ComboBox cmbAction;
        private Button btnFilter, btnClear;

        public AuditLogsForm()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "FAMS — Audit Trail / Transaction Log";
            this.Size = new Size(1100, 700);
            this.BackColor = ThemeHelper.ColorBack;
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            ThemeHelper.ApplyFormTheme(this);

            // Title bar
            Panel titleBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = ThemeHelper.ColorCard };
            titleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, 51, titleBar.Width, 51); };
            Label lblTitle = new Label
            {
                Text = "Audit Trail / Transaction Log",
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                ForeColor = ThemeHelper.ColorTextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            titleBar.Controls.Add(lblTitle);
            this.Controls.Add(titleBar);

            // Filter Panel
            Panel filterPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = ThemeHelper.ColorBack, Padding = new Padding(20, 10, 20, 10) };
            
            // User Filter
            filterPanel.Controls.Add(new Label { Text = "User Name:", Location = new Point(10, 18), AutoSize = true, ForeColor = ThemeHelper.ColorTextSecondary });
            txtUser = new TextBox { Location = new Point(95, 14), Size = new Size(130, 26), BackColor = ThemeHelper.ColorCard, ForeColor = ThemeHelper.ColorTextPrimary, BorderStyle = BorderStyle.FixedSingle };
            filterPanel.Controls.Add(txtUser);

            // Action Filter
            filterPanel.Controls.Add(new Label { Text = "Action:", Location = new Point(245, 18), AutoSize = true, ForeColor = ThemeHelper.ColorTextSecondary });
            cmbAction = new ComboBox { Location = new Point(300, 14), Size = new Size(110, 28), BackColor = ThemeHelper.ColorCard, ForeColor = ThemeHelper.ColorTextPrimary, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbAction.Items.AddRange(new string[] { "ALL", "INSERT", "UPDATE", "DELETE" });
            cmbAction.SelectedIndex = 0;
            filterPanel.Controls.Add(cmbAction);

            // Table Filter
            filterPanel.Controls.Add(new Label { Text = "Table Name:", Location = new Point(430, 18), AutoSize = true, ForeColor = ThemeHelper.ColorTextSecondary });
            txtTable = new TextBox { Location = new Point(520, 14), Size = new Size(130, 26), BackColor = ThemeHelper.ColorCard, ForeColor = ThemeHelper.ColorTextPrimary, BorderStyle = BorderStyle.FixedSingle };
            filterPanel.Controls.Add(txtTable);

            // Buttons
            btnFilter = ThemeHelper.MakeBtn("Search", ThemeHelper.ColorPrimary, new Point(670, 10));
            btnFilter.Size = new Size(85, 32);
            btnFilter.Click += (s, e) => LoadFiltered();
            filterPanel.Controls.Add(btnFilter);

            btnClear = ThemeHelper.MakeBtn("Reset", ThemeHelper.ColorTextMuted, new Point(765, 10));
            btnClear.Size = new Size(85, 32);
            btnClear.Click += (s, e) => ResetFilters();
            filterPanel.Controls.Add(btnClear);

            this.Controls.Add(filterPanel);

            // Grid Panel
            Panel gridPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20) };
            dgv = new DataGridView();
            ThemeHelper.StyleGrid(dgv);
            dgv.Dock = DockStyle.Fill;
            gridPanel.Controls.Add(dgv);
            this.Controls.Add(gridPanel);

            // Add Excel Export button to title bar
            ThemeHelper.AddExportButton(this, titleBar, dgv, "FAMS_Audit_Trail.csv");

            // Bring sections to front to resolve docking order issues
            titleBar.BringToFront();
            filterPanel.BringToFront();
            gridPanel.BringToFront();
        }

        private void LoadData()
        {
            DataTable dt = _svc.GetAll();
            FormatGridColumns(dt);
        }

        private void LoadFiltered()
        {
            DataTable dt = _svc.GetFiltered(txtUser.Text, cmbAction.SelectedItem.ToString(), txtTable.Text);
            FormatGridColumns(dt);
        }

        private void ResetFilters()
        {
            txtUser.Clear();
            txtTable.Clear();
            cmbAction.SelectedIndex = 0;
            LoadData();
        }

        private void FormatGridColumns(DataTable dt)
        {
            dgv.DataSource = dt;
            if (dgv.Columns.Count > 0)
            {
                dgv.Columns["log_id"].HeaderText = "Log ID";
                dgv.Columns["log_id"].Width = 80;

                dgv.Columns["action_time"].HeaderText = "Timestamp";
                dgv.Columns["action_time"].Width = 160;
                dgv.Columns["action_time"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";

                dgv.Columns["user_name"].HeaderText = "Performed By";
                dgv.Columns["user_name"].Width = 140;

                dgv.Columns["action_type"].HeaderText = "Action";
                dgv.Columns["action_type"].Width = 100;

                dgv.Columns["table_name"].HeaderText = "Table Name";
                dgv.Columns["table_name"].Width = 120;

                dgv.Columns["record_id"].HeaderText = "Record ID";
                dgv.Columns["record_id"].Width = 90;

                dgv.Columns["details"].HeaderText = "Description / Details";
                dgv.Columns["details"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
    }
}
