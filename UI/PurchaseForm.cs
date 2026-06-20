using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public class PurchaseForm : Form
    {
        private PurchaseService _svc = new PurchaseService();
        private VendorService _vndSvc = new VendorService();
        private MaterialService _matSvc = new MaterialService();

        private DataGridView dgv;
        private ComboBox cmbVendor, cmbMaterial;
        private TextBox txtQty, txtUnitCost, txtInvoice, txtTotalCost;
        private DateTimePicker dtpDate;
        private Button btnRecord, btnClear;

        public PurchaseForm()
        {
            InitializeUI();
            LoadVendors();
            LoadMaterials();
            LoadData();
        }

        private void InitializeUI()
        {
            Panel inputCard;
            ThemeHelper.BuildFormLayout(this, "Purchase Entry", 280, out dgv, out inputCard);

            Panel titleBar = this.Controls["pnlTitleBar"] as Panel;
            if (titleBar != null)
            {
                ThemeHelper.AddExportButton(this, titleBar, dgv, "Purchases_Log.csv");
            }

            int col1 = 28, col2 = 300, col3 = 572;
            int row1 = 16;

            cmbVendor   = ThemeHelper.AddLabeledCombo(inputCard, "Vendor", col1, row1, 240);
            cmbMaterial = ThemeHelper.AddLabeledCombo(inputCard, "Material", col2, row1, 240);

            int row2 = row1 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtQty      = ThemeHelper.AddLabeledField(inputCard, "Quantity", col1, row2, 150);
            txtQty.TextChanged += CalcTotal;
            txtUnitCost = ThemeHelper.AddLabeledField(inputCard, "Unit Cost (Rs.)", col1 + 178, row2, 150);
            txtUnitCost.TextChanged += CalcTotal;
            txtInvoice  = ThemeHelper.AddLabeledField(inputCard, "Invoice #", col2 + 78, row2, 160);

            int row3 = row2 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            dtpDate     = ThemeHelper.AddLabeledDate(inputCard, "Date", col1, row3, 180);

            txtTotalCost = ThemeHelper.AddLabeledField(inputCard, "Total Cost", col1 + 208, row3, 160);
            txtTotalCost.ReadOnly = true;
            txtTotalCost.ForeColor = ThemeHelper.ColorWarning;
            Panel tw = txtTotalCost.Tag as Panel;
            if (tw != null) tw.BackColor = Color.FromArgb(20, 22, 32);

            // Buttons
            btnRecord = ThemeHelper.MakePrimaryBtn("Record Purchase", new Point(col3, row2 + 24), 180);
            btnRecord.Click += BtnRecord_Click; inputCard.Controls.Add(btnRecord);

            btnClear = ThemeHelper.MakeBtn("Clear", ThemeHelper.ColorTextMuted, new Point(col3, row2 + 72));
            btnClear.Size = new Size(180, 38);
            btnClear.Click += (s, e) => ClearFields(); inputCard.Controls.Add(btnClear);
        }

        private void CalcTotal(object sender, EventArgs e)
        {
            decimal qty, cost;
            if (decimal.TryParse(txtQty.Text, out qty) && decimal.TryParse(txtUnitCost.Text, out cost))
                txtTotalCost.Text = (qty * cost).ToString("F2");
            else
                txtTotalCost.Text = "";
        }

        private void LoadVendors()
        {
            DataTable dt = _vndSvc.GetAll();
            cmbVendor.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cmbVendor.Items.Add(new IdName(Convert.ToInt32(row["vendor_id"]), row["name"].ToString()));
            if (cmbVendor.Items.Count > 0) cmbVendor.SelectedIndex = 0;
        }

        private void LoadMaterials()
        {
            DataTable dt = _matSvc.GetAll();
            cmbMaterial.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cmbMaterial.Items.Add(new IdName(Convert.ToInt32(row["material_id"]),
                    string.Format("{0} ({1:F1})", row["name"], row["current_qty"])));
            if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;
        }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); }

        private void ClearFields()
        {
            txtQty.Clear(); txtUnitCost.Clear(); txtInvoice.Clear(); txtTotalCost.Clear();
            if (cmbVendor.Items.Count > 0) cmbVendor.SelectedIndex = 0;
            if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;
            dtpDate.Value = DateTime.Now;
        }

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            if (cmbVendor.SelectedItem == null || cmbMaterial.SelectedItem == null)
            { MessageBox.Show("Select vendor and material."); return; }

            decimal qty, cost;
            if (!decimal.TryParse(txtQty.Text, out qty) || qty <= 0)
            { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtUnitCost.Text, out cost) || cost <= 0)
            { MessageBox.Show("Enter a valid unit cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            PurchaseRecord pr = new PurchaseRecord
            {
                VendorId = ((IdName)cmbVendor.SelectedItem).Id,
                MaterialId = ((IdName)cmbMaterial.SelectedItem).Id,
                Quantity = qty, UnitCost = cost,
                Date = dtpDate.Value,
                InvoiceNo = txtInvoice.Text.Trim()
            };

            string error;
            if (_svc.Add(pr, out error))
            {
                MessageBox.Show("Purchase recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadData(); LoadMaterials();
            }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private class IdName { public int Id; public string Name; public IdName(int id, string name) { Id = id; Name = name; } public override string ToString() => Name; }
    }
}
