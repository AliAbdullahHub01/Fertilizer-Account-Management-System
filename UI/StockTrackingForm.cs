using System;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.BL;

namespace FAMS.UI
{
    public partial class StockTrackingForm : Form
    {
        private StockService _svc = new StockService();

        public StockTrackingForm()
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
            lblMatHeader.BackColor = ThemeHelper.ColorBack;
            lblMatHeader.ForeColor = ThemeHelper.ColorWarning;
            lblProdHeader.BackColor = ThemeHelper.ColorBack;
            lblProdHeader.ForeColor = ThemeHelper.ColorPrimary;
            ThemeHelper.StyleGrid(dgvMat);
            ThemeHelper.StyleGrid(dgvProd);
        }

        private void LoadData()
        {
            dgvMat.DataSource = _svc.GetMaterialStock();
            dgvProd.DataSource = _svc.GetProductStock();
        }
    }
}
