using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace DeviceManagerApp
{
    public partial class frmDeviceManager : Form
    {
        private BindingList<Device> _deviceList;
        private BindingSource _bindingSource;
        private int _nextIdNumber = 1;

        public frmDeviceManager()
        {
            InitializeComponent();
        }

        private void frmDeviceManager_Load(object sender, EventArgs e)
        {
            LoadCategories();
            ConfigureDataGridView();
            InitializeDataBinding();
        }

        private void LoadCategories()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Laptop",
                "Điện thoại",
                "Máy tính bảng",
                "Màn hình",
                "Linh kiện & Phụ kiện"
            });
        }

        // 1. Cấu hình cột thủ công bằng code cho DataGridView
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã thiết bị",
                DataPropertyName = "DeviceId",
                FillWeight = 15
            };

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "DeviceName",
                FillWeight = 32
            };

            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 20
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 VNĐ",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng tồn",
                DataPropertyName = "Quantity",
                FillWeight = 13,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };

            dgvDevices.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colName, colCategory, colPrice, colQuantity
            });
        }

        // 2. Thiết lập Data Binding 2 chiều qua BindingSource và BindingList<T>
        private void InitializeDataBinding()
        {
            _deviceList = new BindingList<Device>
            {
                new Device { DeviceId = GenerateNextId(), DeviceName = "MacBook Pro 14 M3", Category = "Laptop", Price = 39990000, Quantity = 12 },
                new Device { DeviceId = GenerateNextId(), DeviceName = "iPhone 16 Pro Max", Category = "Điện thoại", Price = 34990000, Quantity = 25 },
                new Device { DeviceId = GenerateNextId(), DeviceName = "Màn hình Dell UltraSharp 27\"", Category = "Màn hình", Price = 11500000, Quantity = 8 }
            };

            _bindingSource = new BindingSource
            {
                DataSource = _deviceList
            };

            dgvDevices.DataSource = _bindingSource;

            // Sử dụng DataSourceUpdateMode.Never để khi chọn dòng trên Grid, dữ liệu tự đổ lên Control,
            // nhưng khi đang gõ sửa trên Control thì chưa làm thay đổi dữ liệu trên Grid cho tới khi bấm Cập nhật.
            txtDeviceId.DataBindings.Add("Text", _bindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, "DeviceName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
        }

        private string GenerateNextId()
        {
            return $"TB{_nextIdNumber++:D3}";
        }

        // 3. Kiểm soát dữ liệu đầu vào (Validation) với ErrorProvider
        private bool ValidateInputs(out decimal parsedPrice)
        {
            errorProvider.Clear();
            bool isValid = true;
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem == null)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Trim();
            if (!decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.CurrentCulture, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        // Sự kiện click chọn dòng trên DataGridView -> Đổ dữ liệu ngược lên Control
        private void dgvDevices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                errorProvider.Clear();
                _bindingSource.ResetBindings(false);
            }
        }

        // Thêm mới thiết bị
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price))
                return;

            // Nếu đang hiển thị mã của thiết bị đã tồn tại thì cấp mã mới
            string id = txtDeviceId.Text.Trim();
            if (string.IsNullOrEmpty(id) || _deviceList.Any(d => d.DeviceId == id))
            {
                id = GenerateNextId();
            }

            var newDevice = new Device
            {
                DeviceId = id,
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _deviceList.Add(newDevice);
            _bindingSource.Position = _deviceList.IndexOf(newDevice);
            MessageBox.Show("Thêm thiết bị mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Cập nhật thiết bị đang chọn
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDevices.SelectedRows.Count == 0 || !(_bindingSource.Current is Device currentDevice))
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal price))
                return;

            currentDevice.DeviceName = txtDeviceName.Text.Trim();
            currentDevice.Category = cboCategory.SelectedItem.ToString();
            currentDevice.Price = price;
            currentDevice.Quantity = (int)numQuantity.Value;

            MessageBox.Show("Cập nhật thông tin thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Xóa thiết bị đang chọn
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDevices.SelectedRows.Count == 0 || !(_bindingSource.Current is Device currentDevice))
            {
                MessageBox.Show("Vui lòng chọn một thiết bị để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị \"{currentDevice.DeviceName}\" ({currentDevice.DeviceId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _deviceList.Remove(currentDevice);
                if (_deviceList.Count == 0)
                {
                    ResetInputFields();
                }
            }
        }

        // Làm mới / Hủy nhập liệu
        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetInputFields();
        }

        private void ResetInputFields()
        {
            errorProvider.Clear();
            dgvDevices.ClearSelection();

            txtDeviceId.Text = $"TB{_nextIdNumber:D3}";
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }
    }
}
