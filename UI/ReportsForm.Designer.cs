namespace FAMS.UI
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.pnlTitleBar.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.SuspendLayout();
            // pnlTitleBar
            this.pnlTitleBar.Controls.Add(this.lblTitle);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Name = "pnlTitleBar"; this.pnlTitleBar.Size = new System.Drawing.Size(900, 52);
            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblTitle.Text = "Financial Reports";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // pnlFilter
            this.pnlFilter.Controls.Add(this.lblFrom);
            this.pnlFilter.Controls.Add(this.dtpStart);
            this.pnlFilter.Controls.Add(this.lblTo);
            this.pnlFilter.Controls.Add(this.dtpEnd);
            this.pnlFilter.Controls.Add(this.btnGenerate);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 52);
            this.pnlFilter.Name = "pnlFilter"; this.pnlFilter.Size = new System.Drawing.Size(900, 50);
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(20, 10, 20, 5);
            // lblFrom
            this.lblFrom.AutoSize = true; this.lblFrom.Location = new System.Drawing.Point(20, 16);
            this.lblFrom.Text = "From:";
            // dtpStart
            this.dtpStart.Location = new System.Drawing.Point(65, 12); this.dtpStart.Size = new System.Drawing.Size(160, 28);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // lblTo
            this.lblTo.AutoSize = true; this.lblTo.Location = new System.Drawing.Point(240, 16);
            this.lblTo.Text = "To:";
            // dtpEnd
            this.dtpEnd.Location = new System.Drawing.Point(270, 12); this.dtpEnd.Size = new System.Drawing.Size(160, 28);
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            // btnGenerate
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnGenerate.Location = new System.Drawing.Point(450, 8); this.btnGenerate.Size = new System.Drawing.Size(160, 36);
            this.btnGenerate.Text = "Generate Report";
            this.btnGenerate.Click += new System.EventHandler(this.BtnGenerate_Click);
            // pnlReport
            this.pnlReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReport.Location = new System.Drawing.Point(0, 102); this.pnlReport.Name = "pnlReport";
            this.pnlReport.Padding = new System.Windows.Forms.Padding(30);
            // ReportsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlTitleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ReportsForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FAMS — Financial Reports";
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false); this.pnlFilter.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFrom, lblTo;
        private System.Windows.Forms.DateTimePicker dtpStart, dtpEnd;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Panel pnlReport;
    }
}
