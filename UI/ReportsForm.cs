using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public partial class ReportsForm : Form
    {
        private ReportService _svc = new ReportService();

        public ReportsForm()
        {
            InitializeComponent();
            dtpStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ApplyTheme();
            BtnGenerate_Click(null, null);
        }

        private void ApplyTheme()
        {
            ThemeHelper.ApplyFormTheme(this);
            pnlTitleBar.BackColor = ThemeHelper.ColorCard;
            pnlTitleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, pnlTitleBar.Height - 1, pnlTitleBar.Width, pnlTitleBar.Height - 1); };
            lblTitle.ForeColor = ThemeHelper.ColorTextPrimary;
            pnlFilter.BackColor = ThemeHelper.ColorCard;
            lblFrom.ForeColor = ThemeHelper.ColorTextSecondary;
            lblTo.ForeColor = ThemeHelper.ColorTextSecondary;
            pnlReport.BackColor = ThemeHelper.ColorCard;
            StyleAsOutline(btnGenerate, ThemeHelper.ColorPrimary);

            // Add custom export button
            ThemeHelper.AddExportButtonCustom(this, pnlTitleBar, BtnExport_Click);
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                FinancialReport rpt = _svc.GenerateReport(dtpStart.Value, dtpEnd.Value.AddDays(1).AddSeconds(-1));
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Financial Summary Report");
                sb.AppendLine(string.Format("Period: {0:dd-MMM-yyyy} to {1:dd-MMM-yyyy}", rpt.PeriodStart, rpt.PeriodEnd));
                sb.AppendLine();
                sb.AppendLine("Metric,Value");
                sb.AppendLine(string.Format("Total Sales (Revenue),{0:F2}", rpt.TotalSales));
                sb.AppendLine(string.Format("Total COGM (Cost of Goods),{0:F2}", rpt.TotalCogm));
                sb.AppendLine(string.Format("Gross Profit,{0:F2}", rpt.GrossProfit));
                sb.AppendLine(string.Format("Total Raw Material Purchases,{0:F2}", rpt.TotalPurchases));
                sb.AppendLine(string.Format("Total Expenses,{0:F2}", rpt.TotalExpenses));
                sb.AppendLine(string.Format("Total Salaries,{0:F2}", rpt.TotalSalaries));
                sb.AppendLine(string.Format("Net Profit / (Loss),{0:F2}", rpt.NetProfit));

                ExportHelper.ExportCustomCsv(sb.ToString(), "Financial_Report.csv");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report export: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StyleAsOutline(Button btn, Color accent)
        {
            btn.BackColor = ThemeHelper.ColorCard; btn.ForeColor = ThemeHelper.ColorTextPrimary;
            btn.FlatAppearance.BorderSize = 1; btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, accent);
            btn.MouseEnter += (s, e) => btn.ForeColor = accent;
            btn.MouseLeave += (s, e) => btn.ForeColor = ThemeHelper.ColorTextPrimary;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            pnlReport.Controls.Clear();
            try
            {
                FinancialReport rpt = _svc.GenerateReport(dtpStart.Value, dtpEnd.Value.AddDays(1).AddSeconds(-1));
                int y = 20;
                AddRow(pnlReport, "Period", string.Format("{0:dd-MMM-yyyy}  to  {1:dd-MMM-yyyy}", rpt.PeriodStart, rpt.PeriodEnd), ThemeHelper.ColorTextSecondary, ref y, true);
                AddSep(pnlReport, ref y);
                AddRow(pnlReport, "Total Sales (Revenue)", string.Format("Rs. {0:N2}", rpt.TotalSales), ThemeHelper.ColorPrimary, ref y);
                AddRow(pnlReport, "Total COGM (Cost of Goods)", string.Format("Rs. {0:N2}", rpt.TotalCogm), ThemeHelper.ColorWarning, ref y);
                AddRow(pnlReport, "Gross Profit", string.Format("Rs. {0:N2}", rpt.GrossProfit), rpt.GrossProfit >= 0 ? ThemeHelper.ColorSuccess : ThemeHelper.ColorDanger, ref y, true);
                AddSep(pnlReport, ref y);
                AddRow(pnlReport, "Total Raw Material Purchases", string.Format("Rs. {0:N2}", rpt.TotalPurchases), ThemeHelper.ColorWarning, ref y);
                AddRow(pnlReport, "Total Expenses", string.Format("Rs. {0:N2}", rpt.TotalExpenses), ThemeHelper.ColorDanger, ref y);
                AddRow(pnlReport, "Total Salaries", string.Format("Rs. {0:N2}", rpt.TotalSalaries), ThemeHelper.ColorDanger, ref y);
                AddSep(pnlReport, ref y);
                AddRow(pnlReport, "NET PROFIT / (LOSS)", string.Format("Rs. {0:N2}", rpt.NetProfit), rpt.NetProfit >= 0 ? ThemeHelper.ColorSuccess : ThemeHelper.ColorDanger, ref y, true);
            }
            catch (Exception ex)
            {
                pnlReport.Controls.Add(new Label { Text = "Error: " + ex.Message, ForeColor = ThemeHelper.ColorDanger, Dock = DockStyle.Top, Height = 30 });
            }
        }

        private void AddRow(Panel p, string label, string value, Color valColor, ref int y, bool bold = false)
        {
            Font f = bold ? new Font("Segoe UI", 11F, FontStyle.Bold) : new Font("Segoe UI", 10F);
            p.Controls.Add(new Label { Text = label, Location = new Point(30, y), Size = new Size(320, 26), ForeColor = ThemeHelper.ColorTextSecondary, Font = f });
            p.Controls.Add(new Label { Text = value, Location = new Point(370, y), Size = new Size(300, 26), ForeColor = valColor, Font = f });
            y += 32;
        }
        private void AddSep(Panel p, ref int y)
        {
            Panel sep = new Panel { Location = new Point(30, y), Size = new Size(640, 1), BackColor = ThemeHelper.ColorBorder };
            p.Controls.Add(sep); y += 15;
        }
    }
}
