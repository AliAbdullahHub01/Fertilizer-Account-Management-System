namespace FAMS.UI
{
    partial class ProductForm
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
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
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
            this.lblTitle.Text = "Product Management (Max 50)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // dgv
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgv.Location = new System.Drawing.Point(0, 52); this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1000, 320); this.dgv.TabIndex = 1;
            this.dgv.SelectionChanged += new System.EventHandler(this.Dgv_SelectionChanged);
            // pnlInput
            this.pnlInput.Controls.Add(this.lblName); this.pnlInput.Controls.Add(this.txtName);
            this.pnlInput.Controls.Add(this.lblUnit); this.pnlInput.Controls.Add(this.txtUnit);
            this.pnlInput.Controls.Add(this.lblPrice); this.pnlInput.Controls.Add(this.txtPrice);
            this.pnlInput.Controls.Add(this.lblStock); this.pnlInput.Controls.Add(this.txtStock);
            this.pnlInput.Controls.Add(this.btnAdd); this.pnlInput.Controls.Add(this.btnUpdate);
            this.pnlInput.Controls.Add(this.btnDelete); this.pnlInput.Controls.Add(this.btnClear);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInput.Location = new System.Drawing.Point(0, 372); this.pnlInput.Name = "pnlInput";
            this.pnlInput.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            // Fields
            this.lblName.AutoSize = true; this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblName.Location = new System.Drawing.Point(28, 20); this.lblName.Text = "Product Name";
            this.txtName.Location = new System.Drawing.Point(28, 44); this.txtName.Size = new System.Drawing.Size(240, 36);
            this.lblUnit.AutoSize = true; this.lblUnit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblUnit.Location = new System.Drawing.Point(300, 20); this.lblUnit.Text = "Unit (kg/pcs/L)";
            this.txtUnit.Location = new System.Drawing.Point(300, 44); this.txtUnit.Size = new System.Drawing.Size(240, 36);
            this.lblPrice.AutoSize = true; this.lblPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPrice.Location = new System.Drawing.Point(28, 88); this.lblPrice.Text = "Selling Price (Rs.)";
            this.txtPrice.Location = new System.Drawing.Point(28, 112); this.txtPrice.Size = new System.Drawing.Size(240, 36);
            this.lblStock.AutoSize = true; this.lblStock.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblStock.Location = new System.Drawing.Point(300, 88); this.lblStock.Text = "Current Stock";
            this.txtStock.Location = new System.Drawing.Point(300, 112); this.txtStock.Size = new System.Drawing.Size(240, 36);
            // Buttons
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAdd.Location = new System.Drawing.Point(620, 24); this.btnAdd.Size = new System.Drawing.Size(180, 40); this.btnAdd.Text = "Add Product";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnUpdate.Location = new System.Drawing.Point(620, 74); this.btnUpdate.Size = new System.Drawing.Size(180, 38); this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdate_Click);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnDelete.Location = new System.Drawing.Point(620, 120); this.btnDelete.Size = new System.Drawing.Size(180, 38); this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnClear.Location = new System.Drawing.Point(620, 166); this.btnClear.Size = new System.Drawing.Size(180, 38); this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // ProductForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 680);
            this.Controls.Add(this.pnlInput); this.Controls.Add(this.dgv); this.Controls.Add(this.pnlTitleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "ProductForm"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FAMS — Product Management";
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
        private System.Windows.Forms.Label lblName, lblUnit, lblPrice, lblStock;
        private System.Windows.Forms.TextBox txtName, txtUnit, txtPrice, txtStock;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnClear;
    }
}
