using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InventoryManagerApp
{
    public partial class frmInventoryManager : Form
    {
        private BindingList<Product> _products;
        private BindingSource _bindingSource;
        private readonly CultureInfo _viCulture = new CultureInfo("vi-VN");

        // Lưu đường dẫn ảnh tạm thời khi người dùng chọn ảnh mới trước khi bấm Thêm / Cập nhật
        private string _selectedImagePath = string.Empty;
        // Cờ phân biệt trạng thái Thêm mới và Xem/Sửa dòng đang chọn
        private bool _isAddingNew = false;

        public frmInventoryManager()
        {
            InitializeComponent();
        }

        private void frmInventoryManager_Load(object sender, EventArgs e)
        {
            InitializeToolStripIcons();
            InitCategories();
            ConfigureDataGridView();
            InitSampleDataAndBinding();
            SetupControlBindings();

            UpdateStatusStrip();
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            SyncSelectedProductImage();
            UpdateButtonStates();
        }

        // Tự vẽ icon 16x16 bằng code GDI+ để tránh phụ thuộc Properties.Resources
        private void InitializeToolStripIcons()
        {
            tsbImport.Image = CreateBadgeIcon(Color.SteelBlue, "O");
            tsbExport.Image = CreateBadgeIcon(Color.SeaGreen, "S");
            tsbAdd.Image = CreateBadgeIcon(Color.DodgerBlue, "+");
            tsbDelete.Image = CreateBadgeIcon(Color.IndianRed, "×");
            tsbExit.Image = CreateBadgeIcon(Color.DimGray, "⏻");
        }

        private Bitmap CreateBadgeIcon(Color bgColor, string symbol)
        {
            var bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(bgColor))
                {
                    g.FillEllipse(brush, 1, 1, 14, 14);
                }
                using (var font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(symbol, font, textBrush, new RectangleF(0, 0, 16, 16), sf);
                }
            }
            return bmp;
        }

        private void InitCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.AddRange(new object[]
            {
                "Điện thoại",
                "Laptop",
                "Máy tính bảng",
                "Màn hình & PC",
                "Phụ kiện"
            });
        }

        // Cấu hình cột DataGridView hoàn toàn bằng code, cột ảnh chỉ hiển thị tên file
        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductId",
                HeaderText = "Mã SP",
                DataPropertyName = nameof(Product.ProductId),
                FillWeight = 11
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Tên sản phẩm",
                DataPropertyName = nameof(Product.ProductName),
                FillWeight = 30
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Danh mục",
                DataPropertyName = nameof(Product.Category),
                FillWeight = 16
            });

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(Product.Price),
                FillWeight = 16
            };
            colPrice.DefaultCellStyle.Format = "C0";
            colPrice.DefaultCellStyle.FormatProvider = _viCulture;
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProducts.Columns.Add(colPrice);

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Tồn kho",
                DataPropertyName = nameof(Product.Quantity),
                FillWeight = 10
            };
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.Columns.Add(colQuantity);

            // Chỉ hiển thị tên file ảnh (ImageFileName), tuyệt đối không đưa đối tượng Image vào lưới
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colImageFileName",
                HeaderText = "Tệp hình ảnh",
                DataPropertyName = nameof(Product.ImageFileName),
                FillWeight = 17
            });
        }

        private void InitSampleDataAndBinding()
        {
            _products = new BindingList<Product>
            {
                new Product { ProductId = "SP001", ProductName = "iPhone 16 Pro 256GB", Category = "Điện thoại", Price = 28990000m, Quantity = 14, ImagePath = string.Empty },
                new Product { ProductId = "SP002", ProductName = "Laptop Dell XPS 13 9340", Category = "Laptop", Price = 36500000m, Quantity = 6, ImagePath = string.Empty },
                new Product { ProductId = "SP003", ProductName = "Màn hình LG UltraGear 27 inch", Category = "Màn hình & PC", Price = 6890000m, Quantity = 20, ImagePath = string.Empty },
                new Product { ProductId = "SP004", ProductName = "Bàn phím cơ Keychron K2 Pro", Category = "Phụ kiện", Price = 2150000m, Quantity = 35, ImagePath = string.Empty }
            };

            // Bắt sự kiện ListChanged: tự động tính lại StatusStrip khi Thêm, Sửa, Xóa hoặc Import CSV
            _products.ListChanged += (s, e) => UpdateStatusStrip();

            _bindingSource = new BindingSource { DataSource = _products };
            dgvProducts.DataSource = _bindingSource;
        }

        private void SetupControlBindings()
        {
            txtProductId.DataBindings.Add("Text", _bindingSource, nameof(Product.ProductId), true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, nameof(Product.ProductName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(Product.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(Product.Price), true, DataSourceUpdateMode.Never, "0", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(Product.Quantity), true, DataSourceUpdateMode.Never);
        }

        // =========================================================================
        // 1. XỬ LÝ HÌNH ẢNH KHÔNG KHÓA FILE TRÊN Ổ ĐĨA (OpenFileDialog + MemoryStream)
        // =========================================================================

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh sản phẩm";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedImagePath = ofd.FileName;
                    DisplayImageWithoutLock(_selectedImagePath);
                }
            }
        }

        // Đọc file ảnh vào MemoryStream rồi clone sang Bitmap mới để giải phóng file gốc ngay lập tức
        private void DisplayImageWithoutLock(string imagePath)
        {
            // Giải phóng tài nguyên ảnh cũ trên PictureBox trước khi nạp ảnh mới
            if (picProductImage.Image != null)
            {
                Image oldImage = picProductImage.Image;
                picProductImage.Image = null;
                oldImage.Dispose();
            }

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                return;

            try
            {
                byte[] bytes = File.ReadAllBytes(imagePath);
                using (var ms = new MemoryStream(bytes))
                using (var tempImage = Image.FromStream(ms))
                {
                    picProductImage.Image = new Bitmap(tempImage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể đọc tệp hình ảnh: " + ex.Message, "Lỗi hình ảnh",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Đồng bộ ảnh lên PictureBox mỗi khi đổi dòng chọn trên DataGridView
        private void SyncSelectedProductImage()
        {
            if (_isAddingNew || !(_bindingSource.Current is Product currentProduct))
            {
                _selectedImagePath = string.Empty;
                DisplayImageWithoutLock(null);
                return;
            }

            _selectedImagePath = currentProduct.ImagePath ?? string.Empty;
            DisplayImageWithoutLock(_selectedImagePath);
        }

        // =========================================================================
        // 2. XUẤT & NHẬP BÁO CÁO CSV (SaveFileDialog / OpenFileDialog + UTF-8 BOM)
        // =========================================================================

        private void ExportCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo tồn kho ra tệp CSV";
                sfd.Filter = "CSV Files (*.csv)|*.csv";
                sfd.FileName = $"BaoCaoKho_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Dùng UTF8Encoding(true) để ghi kèm BOM -> mở bằng Microsoft Excel không bị lỗi font tiếng Việt
                    using (var writer = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");

                        foreach (Product p in _products)
                        {
                            string line = string.Join(",",
                                EscapeCsvField(p.ProductId),
                                EscapeCsvField(p.ProductName),
                                EscapeCsvField(p.Category),
                                p.Price.ToString(CultureInfo.InvariantCulture),
                                p.Quantity.ToString(CultureInfo.InvariantCulture),
                                EscapeCsvField(p.ImagePath));

                            writer.WriteLine(line);
                        }
                    }

                    MessageBox.Show("Xuất báo cáo CSV thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất tệp CSV: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ImportCsv_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Nhập dữ liệu sản phẩm từ tệp CSV";
                ofd.Filter = "CSV Files (*.csv)|*.csv";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    if (lines.Length <= 1)
                    {
                        MessageBox.Show("Tệp CSV không có dữ liệu để nhập.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var importedList = new List<Product>();

                    // Bỏ qua dòng đầu tiên (dòng tiêu đề i = 0)
                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i]))
                            continue;

                        List<string> cols = ParseCsvLine(lines[i]);
                        if (cols.Count < 5)
                            throw new FormatException($"Dòng {i + 1} thiếu cột dữ liệu bắt buộc.");

                        if (!decimal.TryParse(cols[3], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
                            throw new FormatException($"Dòng {i + 1} có đơn giá không hợp lệ ('{cols[3]}').");

                        if (!int.TryParse(cols[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity) || quantity < 0)
                            throw new FormatException($"Dòng {i + 1} có số lượng không hợp lệ ('{cols[4]}').");

                        string category = cols[2].Trim();
                        if (!string.IsNullOrEmpty(category) && !cboCategory.Items.Contains(category))
                        {
                            cboCategory.Items.Add(category);
                        }

                        importedList.Add(new Product
                        {
                            ProductId = cols[0].Trim(),
                            ProductName = cols[1].Trim(),
                            Category = category,
                            Price = price,
                            Quantity = quantity,
                            ImagePath = cols.Count > 5 ? cols[5].Trim() : string.Empty
                        });
                    }

                    // Nạp vào BindingList (tắt RaiseListChangedEvents tạm thời để tăng hiệu năng, sau đó gọi ResetBindings)
                    _products.RaiseListChangedEvents = false;
                    _products.Clear();
                    foreach (Product item in importedList)
                    {
                        _products.Add(item);
                    }
                    _products.RaiseListChangedEvents = true;
                    _products.ResetBindings();

                    _isAddingNew = false;
                    if (_products.Count > 0)
                    {
                        _bindingSource.Position = 0;
                        SyncSelectedProductImage();
                    }
                    else
                    {
                        PrepareForNewEntry();
                    }

                    UpdateButtonStates();
                    MessageBox.Show($"Đã nhập thành công {importedList.Count} sản phẩm từ CSV!", "Hoàn tất",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _products.RaiseListChangedEvents = true;
                    MessageBox.Show("Lỗi định dạng khi nhập CSV:\n" + ex.Message, "Lỗi Import CSV",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Bọc chuỗi trong dấu ngoặc kép nếu có chứa dấu phẩy, ngoặc kép hoặc xuống dòng theo chuẩn RFC 4180
        private string EscapeCsvField(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        // Tách một dòng CSV an toàn, xử lý đúng trường hợp tên sản phẩm có chứa dấu phẩy bên trong ngoặc kép
        private List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == ',')
                    {
                        result.Add(current.ToString());
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }
            result.Add(current.ToString());
            return result;
        }

        // =========================================================================
        // 3. CẬP NHẬT STATUSSTRIP TỰ ĐỘNG & ĐỒNG HỒ THỜI GIAN THỰC
        // =========================================================================

        private void UpdateStatusStrip()
        {
            if (_products == null) return;

            int totalItems = _products.Count;
            int totalQuantity = _products.Sum(p => p.Quantity);
            decimal totalValue = _products.Sum(p => p.Price * p.Quantity);

            lblTotalStock.Text = $"Mặt hàng: {totalItems} | Tổng tồn kho: {totalQuantity:N0}";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalValue.ToString("C0", _viCulture)}";
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // =========================================================================
        // 4. NGHIỆP VỤ CRUD & VALIDATION
        // =========================================================================

        private string GenerateNextProductId()
        {
            if (_products.Count == 0)
                return "SP001";

            int maxNum = _products
                .Select(p =>
                {
                    if (!string.IsNullOrEmpty(p.ProductId) && p.ProductId.StartsWith("SP") &&
                        int.TryParse(p.ProductId.Substring(2), out int num))
                    {
                        return num;
                    }
                    return 0;
                })
                .Max();

            return $"SP{(maxNum + 1):D3}";
        }

        private bool ValidateInput(out decimal parsedPrice)
        {
            errorProvider1.Clear();
            bool isValid = true;
            parsedPrice = 0m;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn danh mục.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = !_isAddingNew && _bindingSource.Current != null;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
            tsbDelete.Enabled = hasSelection;
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            errorProvider1.Clear();
            _isAddingNew = false;
            _bindingSource.ResetCurrentItem();
            SyncSelectedProductImage();
            UpdateButtonStates();
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (_isAddingNew) return;
            SyncSelectedProductImage();
            UpdateButtonStates();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price))
                return;

            var newProduct = new Product
            {
                ProductId = GenerateNextProductId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _selectedImagePath
            };

            _products.Add(newProduct);

            _isAddingNew = false;
            _bindingSource.Position = _products.Count - 1;
            SyncSelectedProductImage();
            UpdateButtonStates();

            MessageBox.Show($"Đã thêm sản phẩm {newProduct.ProductId} vào kho!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Product currentProduct))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trên danh sách để cập nhật.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price))
                return;

            currentProduct.ProductName = txtProductName.Text.Trim();
            currentProduct.Category = cboCategory.SelectedItem.ToString();
            currentProduct.Price = price;
            currentProduct.Quantity = (int)numQuantity.Value;
            currentProduct.ImagePath = _selectedImagePath;

            MessageBox.Show($"Đã cập nhật sản phẩm {currentProduct.ProductId}!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Product currentProduct))
                return;

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm \"{currentProduct.ProductName}\" ({currentProduct.ProductId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _bindingSource.RemoveCurrent();
                errorProvider1.Clear();

                if (_products.Count == 0)
                {
                    PrepareForNewEntry();
                }
                else
                {
                    _isAddingNew = false;
                    _bindingSource.ResetCurrentItem();
                    SyncSelectedProductImage();
                    UpdateButtonStates();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            PrepareForNewEntry();
        }

        private void PrepareForNewEntry()
        {
            _isAddingNew = true;
            _selectedImagePath = string.Empty;
            errorProvider1.Clear();
            dgvProducts.ClearSelection();

            txtProductId.Text = GenerateNextProductId();
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            DisplayImageWithoutLock(null);

            UpdateButtonStates();
            txtProductName.Focus();
        }

        // =========================================================================
        // 5. XÁC NHẬN THOÁT ỨNG DỤNG (FormClosing)
        // =========================================================================

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát phần mềm Quản lý Kho không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                // Giải phóng ảnh đang giữ trên PictureBox trước khi đóng hoàn toàn
                if (picProductImage.Image != null)
                {
                    picProductImage.Image.Dispose();
                    picProductImage.Image = null;
                }
            }
        }
    }
}