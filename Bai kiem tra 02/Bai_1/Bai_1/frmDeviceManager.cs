using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace DeviceManagerApp
{
    public partial class frmDeviceManager : Form
    {
        // BindingList tự động thông báo cho DataGridView khi thêm/xóa hoặc khi thuộc tính Device thay đổi
        private BindingList<Device> _devices;
        // BindingSource đóng vai trò cầu nối trung gian giữa dữ liệu và các Control
        private BindingSource _bindingSource;
        // Cờ phân biệt trạng thái "Đang thêm mới" và "Đang xem/sửa dòng chọn"
        private bool _isAddingNew = false;

        public frmDeviceManager()
        {
            InitializeComponent();
        }

        private void frmDeviceManager_Load(object sender, EventArgs e)
        {
            InitCategories();
            ConfigureDataGridView();
            InitSampleDataAndBinding();
            SetupControlBindings();
            UpdateButtonStates();
        }

        // Nạp danh sách danh mục mẫu cho ComboBox
        private void InitCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.AddRange(new object[]
            {
                "Điện thoại",
                "Laptop",
                "Máy tính bảng",
                "Phụ kiện"
            });
        }

        // Cấu hình toàn bộ cột DataGridView hoàn toàn bằng code C#
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.Columns.Clear();

            // Cột Mã thiết bị
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã TB",
                DataPropertyName = nameof(Device.DeviceId),
                FillWeight = 14
            });

            // Cột Tên thiết bị
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = nameof(Device.DeviceName),
                FillWeight = 36
            });

            // Cột Danh mục
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Danh mục",
                DataPropertyName = nameof(Device.Category),
                FillWeight = 18
            });

            // Cột Đơn giá định dạng tiền tệ VNĐ (CultureInfo vi-VN)
            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = nameof(Device.Price),
                FillWeight = 20
            };
            colPrice.DefaultCellStyle.Format = "C0";
            colPrice.DefaultCellStyle.FormatProvider = new CultureInfo("vi-VN");
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDevices.Columns.Add(colPrice);

            // Cột Số lượng
            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = nameof(Device.Quantity),
                FillWeight = 12
            };
            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDevices.Columns.Add(colQuantity);
        }

        // Khởi tạo dữ liệu mẫu và gắn vào BindingSource -> DataGridView
        private void InitSampleDataAndBinding()
        {
            _devices = new BindingList<Device>
            {
                new Device { DeviceId = "TB001", DeviceName = "iPhone 15 Pro Max 256GB", Category = "Điện thoại", Price = 29990000m, Quantity = 15 },
                new Device { DeviceId = "TB002", DeviceName = "MacBook Air M3 13 inch", Category = "Laptop", Price = 27490000m, Quantity = 8 },
                new Device { DeviceId = "TB003", DeviceName = "iPad Air 6 M2 11 inch", Category = "Máy tính bảng", Price = 16990000m, Quantity = 12 },
                new Device { DeviceId = "TB004", DeviceName = "Tai nghe Sony WH-1000XM5", Category = "Phụ kiện", Price = 7490000m, Quantity = 25 }
            };

            _bindingSource = new BindingSource { DataSource = _devices };
            dgvDevices.DataSource = _bindingSource;
        }

        // Thiết lập Data Binding từ BindingSource lên các Control nhập liệu
        private void SetupControlBindings()
        {
            // Dùng DataSourceUpdateMode.Never để chọn dòng thì dữ liệu tự đổ lên Control,
            // nhưng khi gõ sửa/thêm mới sẽ KHÔNG tự ghi đè ngược vào dòng đang chọn trên lưới.
            txtDeviceId.DataBindings.Add("Text", _bindingSource, nameof(Device.DeviceId), true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, nameof(Device.DeviceName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(Device.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(Device.Price), true, DataSourceUpdateMode.Never, "0", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(Device.Quantity), true, DataSourceUpdateMode.Never);
        }

        // Tự động sinh mã mới dạng TB001, TB002... dựa trên mã lớn nhất hiện có
        private string GenerateNextDeviceId()
        {
            if (_devices.Count == 0)
                return "TB001";

            int maxNumber = _devices
                .Select(d =>
                {
                    if (!string.IsNullOrEmpty(d.DeviceId) && d.DeviceId.StartsWith("TB") &&
                        int.TryParse(d.DeviceId.Substring(2), out int num))
                    {
                        return num;
                    }
                    return 0;
                })
                .Max();

            return $"TB{(maxNumber + 1):D3}";
        }

        // Kiểm tra dữ liệu nhập bằng ErrorProvider
        private bool ValidateInput(out decimal parsedPrice)
        {
            errorProvider1.Clear();
            bool isValid = true;
            parsedPrice = 0m;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboCategory, "Vui lòng chọn danh mục thiết bị.");
                isValid = false;
            }

            // Chấp nhận nhập số thập phân chuẩn hoặc có dấu phân cách
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider1.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        // Cập nhật trạng thái bật/tắt nút theo chế độ Thêm mới hay Xem/Sửa
        private void UpdateButtonStates()
        {
            bool hasSelection = !_isAddingNew && _bindingSource.Current != null;
            btnUpdate.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        // Khi người dùng click chọn một dòng trên lưới -> chuyển về chế độ Xem/Sửa
        private void dgvDevices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            errorProvider1.Clear();
            _isAddingNew = false;

            // Đảm bảo nạp lại giá trị từ dòng đang chọn ngay cả khi click lại đúng dòng cũ sau khi bấm Làm mới
            _bindingSource.ResetCurrentItem();
            UpdateButtonStates();
        }

        // Nút Thêm mới
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price))
                return;

            var newDevice = new Device
            {
                DeviceId = GenerateNextDeviceId(),
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            // Thêm vào BindingList -> DataGridView tự động hiển thị ngay lập tức
            _devices.Add(newDevice);

            // Chọn ngay dòng vừa thêm trên lưới
            _isAddingNew = false;
            _bindingSource.Position = _devices.Count - 1;
            UpdateButtonStates();

            MessageBox.Show($"Đã thêm thiết bị {newDevice.DeviceId} thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Nút Cập nhật
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Device currentDevice))
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên danh sách để cập nhật.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price))
                return;

            // Gán giá trị mới -> INotifyPropertyChanged tự động cập nhật lên DataGridView
            currentDevice.DeviceName = txtDeviceName.Text.Trim();
            currentDevice.Category = cboCategory.SelectedItem.ToString();
            currentDevice.Price = price;
            currentDevice.Quantity = (int)numQuantity.Value;

            MessageBox.Show($"Đã cập nhật thiết bị {currentDevice.DeviceId} thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Nút Xóa
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_isAddingNew || !(_bindingSource.Current is Device currentDevice))
                return;

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị \"{currentDevice.DeviceName}\" ({currentDevice.DeviceId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _bindingSource.RemoveCurrent();
                errorProvider1.Clear();

                if (_devices.Count == 0)
                {
                    PrepareForNewEntry();
                }
                else
                {
                    _isAddingNew = false;
                    _bindingSource.ResetCurrentItem();
                    UpdateButtonStates();
                }
            }
        }

        // Nút Làm mới / Hủy -> chuẩn bị trạng thái sạch để thêm mới
        private void btnClear_Click(object sender, EventArgs e)
        {
            PrepareForNewEntry();
        }

        private void PrepareForNewEntry()
        {
            _isAddingNew = true;
            errorProvider1.Clear();
            dgvDevices.ClearSelection();

            txtDeviceId.Text = GenerateNextDeviceId();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;

            UpdateButtonStates();
            txtDeviceName.Focus();
        }
    }
}