using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SupermarketMdiApp
{
    public partial class frmProductCatalog : Form
    {
        private BindingList<Product> _products;
        private BindingSource _bindingSource;
        private bool _isAddingNew = false;

        public frmProductCatalog()
        {
            InitializeComponent();
        }

        private void frmProductCatalog_Load(object sender, EventArgs e)
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Thực phẩm tươi sống",
                "Đồ uống & Sữa",
                "Bánh kẹo & Đồ khô",
                "Hóa mỹ phẩm",
                "Gia dụng"
            });

            ConfigureGrid();
            InitDataAndBindings();
            UpdateButtonStates();
        }

        private void ConfigureGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Mã hàng",
                DataPropertyName = nameof(Product.ProductId),
                FillWeight = 14
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Tên hàng hóa",
                DataPropertyName = nameof(Product.ProductName),
                FillWeight = 36
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ngành hàng",
                DataPropertyName = nameof(Product.Category),
                FillWeight = 20
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(Product.Price),
                FillWeight = 18
            };
            colPrice.DefaultCellStyle.Format = "C0";
            colPrice.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colQty = new DataGridViewTextBoxColumn
            {
                HeaderText = "Tồn kho",
                DataPropertyName = nameof(Product.Quantity),
                FillWeight = 12
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colQty);
        }

        private void InitDataAndBindings()
        {
            _products = new BindingList<Product>
            {
                new Product { ProductId = "SP001", ProductName = "Sữa tươi Vinamilk 100% 1L", Category = "Đồ uống & Sữa", Price = 36000m, Quantity = 120 },
                new Product { ProductId = "SP002", ProductName = "Gạo ST25 Túi 5kg", Category = "Bánh kẹo & Đồ khô", Price = 185000m, Quantity = 45 },
                new Product { ProductId = "SP003", ProductName = "Nước giặt OMO Matic 3.6kg", Category = "Hóa mỹ phẩm", Price = 215000m, Quantity = 60 },
                new Product { ProductId = "SP004", ProductName = "Thịt ba rọi heo VietGAP 500g", Category = "Thực phẩm tươi sống", Price = 82000m, Quantity = 30 }
            };

            _bindingSource = new BindingSource { DataSource = _products };
            dgvProducts.DataSource = _bindingSource;

            txtProductId.DataBindings.Add("Text", _bindingSource, nameof(Product.ProductId), true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, nameof(Product.ProductName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(Product.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(Product.Price), true, DataSourceUpdateMode.Never, "0", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(Product.Quantity), true, DataSourceUpdateMode.Never);
        }

        private string GenerateNextId()
        {
            if (_products.Count == 0) return "SP001";
            int max = _products.Select(p =>
                !string.IsNullOrEmpty(p.ProductId) && p.ProductId.StartsWith("SP") && int.TryParse(p.ProductId.Substring(2), out int n) ? n : 0).Max();
            return $"SP{(max + 1):D3}";
        }

        private bool ValidateInput(out decimal price)
        {
            errorProvider1.Clear();
            bool valid = true;
            price = 0m;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên hàng hóa không được để trống.");
                valid = false;
            }
            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn ngành hàng.");
                valid = false;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số >= 0.");
                valid = false;
            }
            return valid;
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = !_isAddingNew && _bindingSource.Current != null;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            errorProvider1.Clear();
            _isAddingNew = false;
            _bindingSource.ResetCurrentItem();
            UpdateButtonStates();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price)) return;

            var item = new Product
            {
                ProductId = GenerateNextId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _products.Add(item);
            _isAddingNew = false;
            _bindingSource.Position = _products.Count - 1;
            UpdateButtonStates();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Product current)) return;
            if (!ValidateInput(out decimal price)) return;

            current.ProductName = txtProductName.Text.Trim();
            current.Category = cboCategory.SelectedItem.ToString();
            current.Price = price;
            current.Quantity = (int)numQuantity.Value;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Product current)) return;

            if (MessageBox.Show($"Xóa mặt hàng \"{current.ProductName}\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bindingSource.RemoveCurrent();
                errorProvider1.Clear();
                if (_products.Count == 0) PrepareNewEntry();
                else
                {
                    _isAddingNew = false;
                    _bindingSource.ResetCurrentItem();
                    UpdateButtonStates();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            PrepareNewEntry();
        }

        private void PrepareNewEntry()
        {
            _isAddingNew = true;
            errorProvider1.Clear();
            dgvProducts.ClearSelection();
            txtProductId.Text = GenerateNextId();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            UpdateButtonStates();
            txtProductName.Focus();
        }
    }
}