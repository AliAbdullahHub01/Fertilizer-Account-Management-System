using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public class ProductionForm : Form
    {
        private ProductionService _svc = new ProductionService();
        private MaterialService _matSvc = new MaterialService();
        private ProductService _prodSvc = new ProductService();

        private DataGridView dgvBatches;
        private ComboBox cmbProduct;
        private TextBox txtLaborCost, txtOverhead, txtFinishedQty, txtTotalCogm;
        private DateTimePicker dtpDate;
        private ComboBox cmbMaterial;
        private TextBox txtMatQty;
        private Button btnAddMat, btnRemoveMat, btnRecord;
        private DataGridView dgvMaterials;

        private DataTable _batchMats = new DataTable();

        public ProductionForm()
        {
            InitializeUI();
            LoadProducts();
            LoadMaterials();
            LoadBatches();
            BuildBatchMatsTable();
        }

        private void BuildBatchMatsTable()
        {
            _batchMats.Columns.Add("material_id", typeof(int));
            _batchMats.Columns.Add("Material", typeof(string));
            _batchMats.Columns.Add("Stock", typeof(decimal));
            _batchMats.Columns.Add("quantity_used", typeof(decimal));
            dgvMaterials.DataSource = _batchMats;
            if (dgvMaterials.Columns.Contains("material_id"))
                dgvMaterials.Columns["material_id"].Visible = false;
        }

        private void InitializeUI()
        {
            this.Text = "FAMS — Production";
            this.Size = new Size(1020, 740);
            this.BackColor = ThemeHelper.ColorBack;
            this.Font = new Font("Segoe UI", 10F);
            ThemeHelper.ApplyFormTheme(this);

            // Title bar
            Panel titleBar = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = ThemeHelper.ColorCard };
            titleBar.Paint += (s, pe) => { using (Pen p = new Pen(ThemeHelper.ColorBorder)) pe.Graphics.DrawLine(p, 0, 51, titleBar.Width, 51); };
            Label lblTitle = new Label
            {
                Text = "Production Batch Entry",
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                ForeColor = ThemeHelper.ColorTextPrimary,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            titleBar.Controls.Add(lblTitle);
            this.Controls.Add(titleBar);

            // Batches grid
            dgvBatches = new DataGridView();
            ThemeHelper.StyleGrid(dgvBatches);
            dgvBatches.Dock = DockStyle.Top; dgvBatches.Height = 180;
            this.Controls.Add(dgvBatches);

            // Input panel (fills rest)
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = ThemeHelper.ColorBack, Padding = new Padding(20, 12, 20, 12), AutoScroll = true };
            this.Controls.Add(pnl);

            // Row 1: Product, Finished Qty
            int col1 = 20, col2 = 280, col3 = 520;
            int row1 = 8;

            cmbProduct = ThemeHelper.AddLabeledCombo(pnl, "Product", col1, row1, 230);
            txtFinishedQty = ThemeHelper.AddLabeledField(pnl, "Finished Qty", col2, row1, 150);

            // Row 2: Labor Cost, Overhead, Date
            int row2 = row1 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtLaborCost = ThemeHelper.AddLabeledField(pnl, "Labor Cost (Rs.)", col1, row2, 150);
            txtLaborCost.TextChanged += RecalcCogm;
            txtOverhead = ThemeHelper.AddLabeledField(pnl, "Overhead (Rs.)", col1 + 178, row2, 150);
            txtOverhead.TextChanged += RecalcCogm;
            dtpDate = ThemeHelper.AddLabeledDate(pnl, "Date", col2 + 78, row2, 170);

            // Row 3: Materials add row
            int row3 = row2 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight + 8;
            pnl.Controls.Add(ThemeHelper.CreateFieldLabel("Add Material to Batch", col1, row3));
            row3 += 22;

            cmbMaterial = ThemeHelper.CreateComboField(col1, row3, 240);
            pnl.Controls.Add(cmbMaterial);

            txtMatQty = ThemeHelper.AddLabeledField(pnl, "", col1 + 255, row3 - ThemeHelper.LabelHeight - 4, 100);
            // Fix: put "Qty" label above it
            pnl.Controls.Add(ThemeHelper.CreateFieldLabel("Qty", col1 + 255, row3 - ThemeHelper.LabelHeight - 4));

            btnAddMat = ThemeHelper.MakeBtn("+ Add", ThemeHelper.ColorSuccess, new Point(col1 + 375, row3));
            btnAddMat.Size = new Size(90, 34);
            pnl.Controls.Add(btnAddMat);

            btnRemoveMat = ThemeHelper.MakeBtn("Remove", ThemeHelper.ColorDanger, new Point(col1 + 475, row3));
            btnRemoveMat.Size = new Size(90, 34);
            pnl.Controls.Add(btnRemoveMat);

            // Materials grid
            int row4 = row3 + 44;
            dgvMaterials = new DataGridView();
            ThemeHelper.StyleGrid(dgvMaterials);
            dgvMaterials.Location = new Point(col1, row4);
            dgvMaterials.Size = new Size(700, 100);
            pnl.Controls.Add(dgvMaterials);

            // Bottom: Total COGM + Record
            int row5 = row4 + 110;
            txtTotalCogm = ThemeHelper.AddLabeledField(pnl, "Total COGM", col1, row5, 180);
            txtTotalCogm.ReadOnly = true;
            txtTotalCogm.ForeColor = ThemeHelper.ColorWarning;

            btnRecord = ThemeHelper.MakePrimaryBtn("Record Batch", new Point(col3 - 90, row5 + 24), 180);
            btnRecord.Click += BtnRecord_Click;
            pnl.Controls.Add(btnRecord);

            // Wire up material buttons
            btnAddMat.Click += BtnAddMat_Click;
            btnRemoveMat.Click += BtnRemoveMat_Click;

            titleBar.BringToFront(); dgvBatches.BringToFront(); pnl.BringToFront();
        }

        private void RecalcCogm(object sender, EventArgs e)
        {
            decimal labor = 0, overhead = 0;
            decimal.TryParse(txtLaborCost.Text, out labor);
            decimal.TryParse(txtOverhead.Text, out overhead);
            txtTotalCogm.Text = (labor + overhead).ToString("F2") + " + mat cost";
        }

        private void LoadProducts()
        {
            DataTable dt = _prodSvc.GetAll();
            cmbProduct.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cmbProduct.Items.Add(new ComboItem(row["name"].ToString(), Convert.ToInt32(row["product_id"])));
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
        }

        private void LoadMaterials()
        {
            DataTable dt = _matSvc.GetAll();
            cmbMaterial.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cmbMaterial.Items.Add(new MatComboItem(
                    row["name"].ToString(),
                    Convert.ToInt32(row["material_id"]),
                    Convert.ToDecimal(row["current_qty"])));
            if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;
        }

        private void LoadBatches() { dgvBatches.DataSource = _svc.GetAll(); }

        private void BtnAddMat_Click(object sender, EventArgs e)
        {
            MatComboItem sel = cmbMaterial.SelectedItem as MatComboItem;
            if (sel == null) { MessageBox.Show("Select a material."); return; }
            decimal qty;
            if (!decimal.TryParse(txtMatQty.Text, out qty) || qty <= 0)
            { MessageBox.Show("Enter valid qty."); return; }
            if (qty > sel.Stock) { MessageBox.Show("Quantity exceeds stock."); return; }
            foreach (DataRow existingRow in _batchMats.Rows)
                if (Convert.ToInt32(existingRow["material_id"]) == sel.Id) { MessageBox.Show("Material already added."); return; }
            _batchMats.Rows.Add(sel.Id, sel.Name, sel.Stock, qty);
            txtMatQty.Clear();
        }

        private void BtnRemoveMat_Click(object sender, EventArgs e)
        {
            if (dgvMaterials.SelectedRows.Count == 0) { MessageBox.Show("Select a row to remove."); return; }
            int idx = dgvMaterials.SelectedRows[0].Index;
            _batchMats.Rows.RemoveAt(idx);
        }

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null) { MessageBox.Show("Select product."); return; }
            decimal finishedQty, labor = 0, overhead = 0;
            if (!decimal.TryParse(txtFinishedQty.Text, out finishedQty) || finishedQty <= 0)
            { MessageBox.Show("Enter valid finished quantity."); return; }
            decimal.TryParse(txtLaborCost.Text, out labor);
            decimal.TryParse(txtOverhead.Text, out overhead);
            if (_batchMats.Rows.Count == 0) { MessageBox.Show("Add at least one material."); return; }

            ProductionBatch batch = new ProductionBatch
            {
                ProductId = ((ComboItem)cmbProduct.SelectedItem).Id,
                FinishedQty = finishedQty,
                LaborCost = labor,
                OverheadCost = overhead,
                Date = dtpDate.Value
            };
            foreach (DataRow r in _batchMats.Rows)
            {
                batch.Materials.Add(new BatchMaterialLine
                {
                    MaterialId = Convert.ToInt32(r["material_id"]),
                    QuantityUsed = Convert.ToDecimal(r["quantity_used"])
                });
            }

            string error;
            bool ok = _svc.RecordBatch(batch, out error);

            if (ok)
            {
                MessageBox.Show("Batch recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _batchMats.Clear();
                txtFinishedQty.Clear(); txtLaborCost.Text = "0"; txtOverhead.Text = "0"; txtTotalCogm.Clear();
                LoadBatches(); LoadMaterials();
            }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private class ComboItem
        {
            public string Name; public int Id;
            public ComboItem(string name, int id) { Name = name; Id = id; }
            public override string ToString() { return Name; }
        }
        private class MatComboItem
        {
            public string Name; public int Id; public decimal Stock;
            public MatComboItem(string name, int id, decimal stock) { Name = name; Id = id; Stock = stock; }
            public override string ToString() { return string.Format("{0} (Stock: {1:F2})", Name, Stock); }
        }
    }
}
