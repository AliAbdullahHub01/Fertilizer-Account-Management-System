using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using FAMS.Helpers;
using FAMS.Models;
using FAMS.BL;

namespace FAMS.UI
{
    public class SalesForm : Form
    {
        private SalesService _svc = new SalesService();
        private CustomerService _custSvc = new CustomerService();
        private ProductService _prodSvc = new ProductService();

        private DataGridView dgv;
        private ComboBox cmbCustomer, cmbProduct;
        private TextBox txtAvailable, txtUnitPrice, txtQty, txtInvoice, txtTotal;
        private DateTimePicker dtpDate;
        private Button btnRecord, btnClear;

        public SalesForm()
        {
            InitializeUI();
            LoadCustomers();
            LoadProducts();
            LoadData();
        }

        private void InitializeUI()
        {
            Panel inputCard;
            ThemeHelper.BuildFormLayout(this, "Sales Entry", 260, out dgv, out inputCard);

            Panel titleBar = this.Controls["pnlTitleBar"] as Panel;
            if (titleBar != null)
            {
                ThemeHelper.AddExportButton(this, titleBar, dgv, "Sales_Log.csv");
            }

            int col1 = 28, col2 = 300, col3 = 572;
            int row1 = 16;

            cmbCustomer = ThemeHelper.AddLabeledCombo(inputCard, "Customer", col1, row1, 240);
            cmbProduct  = ThemeHelper.AddLabeledCombo(inputCard, "Product", col2, row1, 240);
            cmbProduct.SelectedIndexChanged += CmbProduct_SelectedIndexChanged;

            int row2 = row1 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtAvailable = ThemeHelper.AddLabeledField(inputCard, "Available Stock", col1, row2, 130);
            txtAvailable.ReadOnly = true;
            txtUnitPrice = ThemeHelper.AddLabeledField(inputCard, "Unit Price (Rs.)", col1 + 158, row2, 130);
            txtUnitPrice.TextChanged += CalcTotal;
            txtQty       = ThemeHelper.AddLabeledField(inputCard, "Quantity", col2 + 18, row2, 120);
            txtQty.TextChanged += CalcTotal;

            int row3 = row2 + ThemeHelper.RowSpacing + ThemeHelper.LabelHeight;
            txtInvoice = ThemeHelper.AddLabeledField(inputCard, "Invoice #", col1, row3, 160);
            dtpDate    = ThemeHelper.AddLabeledDate(inputCard, "Date", col1 + 190, row3, 160);

            txtTotal = ThemeHelper.AddLabeledField(inputCard, "Total", col2 + 78, row3, 140);
            txtTotal.ReadOnly = true;
            txtTotal.ForeColor = ThemeHelper.ColorWarning;

            // Buttons
            btnRecord = ThemeHelper.MakePrimaryBtn("Record Sale", new Point(col3, row2 + 24), 180);
            btnRecord.Click += BtnRecord_Click; inputCard.Controls.Add(btnRecord);

            btnClear = ThemeHelper.MakeBtn("Clear", ThemeHelper.ColorTextMuted, new Point(col3, row2 + 72));
            btnClear.Size = new Size(180, 38);
            btnClear.Click += (s, e) => ClearFields(); inputCard.Controls.Add(btnClear);
        }

        private void CalcTotal(object sender, EventArgs e)
        {
            decimal qty, price;
            if (decimal.TryParse(txtQty.Text, out qty) && decimal.TryParse(txtUnitPrice.Text, out price))
                txtTotal.Text = (qty * price).ToString("F2");
            else
                txtTotal.Text = "";
        }

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            ProductItem sel = cmbProduct.SelectedItem as ProductItem;
            if (sel != null)
            {
                txtAvailable.Text = sel.Stock.ToString("F2");
                txtUnitPrice.Text = sel.Price.ToString("F2");
            }
        }

        private void LoadCustomers()
        {
            DataTable dt = _custSvc.GetAll();
            cmbCustomer.Items.Clear();
            foreach (DataRow row in dt.Rows)
                cmbCustomer.Items.Add(new IdName(Convert.ToInt32(row["customer_id"]), row["name"].ToString()));
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            DataTable dt = _prodSvc.GetAll();
            cmbProduct.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                decimal stock = Convert.ToDecimal(row["current_stock"]);
                decimal price = Convert.ToDecimal(row["selling_price"]);
                cmbProduct.Items.Add(new ProductItem(
                    Convert.ToInt32(row["product_id"]),
                    string.Format("{0} ({1:F0})", row["name"], stock),
                    stock, price));
            }
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
        }

        private void LoadData() { dgv.DataSource = _svc.GetAll(); }

        private void ClearFields()
        {
            txtQty.Clear(); txtInvoice.Clear(); txtTotal.Clear();
            if (cmbCustomer.Items.Count > 0) cmbCustomer.SelectedIndex = 0;
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
            dtpDate.Value = DateTime.Now;
        }

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedItem == null || cmbProduct.SelectedItem == null)
            { MessageBox.Show("Select customer and product."); return; }

            decimal qty, price;
            if (!decimal.TryParse(txtQty.Text, out qty) || qty <= 0)
            { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtUnitPrice.Text, out price) || price <= 0)
            { MessageBox.Show("Enter a valid unit price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            SalesRecord sr = new SalesRecord
            {
                CustomerId = ((IdName)cmbCustomer.SelectedItem).Id,
                ProductId = ((ProductItem)cmbProduct.SelectedItem).Id,
                Quantity = qty, UnitPrice = price,
                Date = dtpDate.Value,
                InvoiceNo = txtInvoice.Text.Trim()
            };

            string error;
            if (_svc.Add(sr, out error))
            {
                MessageBox.Show("Sale recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadData(); LoadProducts();
            }
            else MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private class IdName { public int Id; public string Name; public IdName(int id, string name) { Id = id; Name = name; } public override string ToString() => Name; }
        private class ProductItem { public int Id; public string Name; public decimal Stock; public decimal Price; public ProductItem(int id, string name, decimal stock, decimal price) { Id = id; Name = name; Stock = stock; Price = price; } public override string ToString() => Name; }
    }
}
