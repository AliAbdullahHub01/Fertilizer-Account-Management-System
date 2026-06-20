namespace FAMS.UI
{
    partial class StockTrackingForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMatHeader = new System.Windows.Forms.Label();
            this.dgvMat = new System.Windows.Forms.DataGridView();
            this.lblProdHeader = new System.Windows.Forms.Label();
            this.dgvProd = new System.Windows.Forms.DataGridView();
            this.pnlTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProd)).BeginInit();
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
            this.lblTitle.Text = "Stock Tracking";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblMatHeader
            this.lblMatHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMatHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblMatHeader.Location = new System.Drawing.Point(0, 52);
            this.lblMatHeader.Name = "lblMatHeader"; this.lblMatHeader.Size = new System.Drawing.Size(1000, 30);
            this.lblMatHeader.Text = "  Raw Material Stock";
            this.lblMatHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMatHeader.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            // dgvMat
            this.dgvMat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMat.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvMat.Location = new System.Drawing.Point(0, 82); this.dgvMat.Name = "dgvMat";
            this.dgvMat.Size = new System.Drawing.Size(1000, 260);
            // lblProdHeader
            this.lblProdHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProdHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblProdHeader.Location = new System.Drawing.Point(0, 342);
            this.lblProdHeader.Name = "lblProdHeader"; this.lblProdHeader.Size = new System.Drawing.Size(1000, 30);
            this.lblProdHeader.Text = "  Finished Goods Stock";
            this.lblProdHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProdHeader.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            // dgvProd
            this.dgvProd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProd.Location = new System.Drawing.Point(0, 372); this.dgvProd.Name = "dgvProd";
            // StockTrackingForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.dgvProd);
            this.Controls.Add(this.lblProdHeader);
            this.Controls.Add(this.dgvMat);
            this.Controls.Add(this.lblMatHeader);
            this.Controls.Add(this.pnlTitleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "StockTrackingForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FAMS — Stock Tracking";
            this.pnlTitleBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProd)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMatHeader, lblProdHeader;
        private System.Windows.Forms.DataGridView dgvMat, dgvProd;
    }
}
