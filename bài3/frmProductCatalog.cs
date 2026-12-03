using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SupermarketMdiApp
{
    public partial class frmProductCatalog : Form
    {
        private BindingList<Product> _productList;
        private BindingSource _bindingSource;
        private int _nextIdNumber = 1;
        private string _currentImagePath = string.Empty;

        public frmProductCatalog()
        {
            InitializeComponent();
        }

        private void frmProductCatalog_Load(object sender, EventArgs e)
        {
            LoadCategories();
            ConfigureDataGridView();
            InitializeDataBinding();
        }

        // Chuyển tiêu điểm khi mở từ menu "Quản lý Sản phẩm" hoặc "Quản lý Nhập xuất"
        public void SetOperationMode(bool isStockMode)
        {
            if (isStockMode)
            {
                this.Text = "Quản Lý Nhập / Xuất Tồn Kho Siêu Thị";
                pnlStockAdjust.BackColor = Color.FromArgb(255, 250, 224);
                numAdjustQty.Focus();
            }
            else
            {
                this.Text = "Quản Lý Danh Mục Sản Phẩm Siêu Thị";
                pnlStockAdjust.BackColor = SystemColors.Control;
            }
        }

        private void LoadCategories()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Thực phẩm tươi sống",
                "Đồ uống & Sữa",
                "Hóa mỹ phẩm",
                "Đồ gia dụng",
                "Bánh kẹo & Đồ khô"
            });
        }

        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.Columns.Clear();
            dgvProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Mã SP", DataPropertyName = "ProductId", FillWeight = 11 },
                new DataGridViewTextBoxColumn { HeaderText = "Tên sản phẩm", DataPropertyName = "ProductName", FillWeight = 28 },
                new DataGridViewTextBoxColumn { HeaderText = "Ngành hàng", DataPropertyName = "Category", FillWeight = 18 },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Đơn giá",
                    DataPropertyName = "Price",
                    FillWeight = 15,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Tồn kho",
                    DataPropertyName = "Quantity",
                    FillWeight = 10,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn { HeaderText = "Tệp ảnh", DataPropertyName = "ImageFileName", FillWeight = 18 }
            });
        }

        private void InitializeDataBinding()
        {
            _productList = new BindingList<Product>
            {
                new Product { ProductId = GenerateNextId(), ProductName = "Sữa tươi Vinamilk 1L", Category = "Đồ uống & Sữa", Price = 34000, Quantity = 120 },
                new Product { ProductId = GenerateNextId(), ProductName = "Gạo ST25 Túi 5kg", Category = "Bánh kẹo & Đồ khô", Price = 185000, Quantity = 65 },
                new Product { ProductId = GenerateNextId(), ProductName = "Nước giặt OMO Matic 3.6kg", Category = "Hóa mỹ phẩm", Price = 215000, Quantity = 40 },
                new Product { ProductId = GenerateNextId(), ProductName = "Thịt ba rọi heo VietGAP 500g", Category = "Thực phẩm tươi sống", Price = 89000, Quantity = 30 }
            };

            _bindingSource = new BindingSource { DataSource = _productList };
            dgvProducts.DataSource = _bindingSource;

            txtProductId.DataBindings.Add("Text", _bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, "ProductName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
            txtImagePath.DataBindings.Add("Text", _bindingSource, "ImagePath", true, DataSourceUpdateMode.Never);
        }

        private string GenerateNextId() => $"SP{_nextIdNumber++:D3}";

        private void DisplayProductImage(string imagePath)
        {
            if (picProductImage.Image != null)
            {
                Image old = picProductImage.Image;
                picProductImage.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        picProductImage.Image = new Bitmap(img);
                    }
                }
                catch { picProductImage.Image = null; }
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _currentImagePath = ofd.FileName;
                    txtImagePath.Text = _currentImagePath;
                    DisplayProductImage(_currentImagePath);
                }
            }
        }

        private bool ValidateInputs(out decimal parsedPrice)
        {
            errorProvider.Clear();
            bool valid = true;
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                valid = false;
            }
            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn ngành hàng.");
                valid = false;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ >= 0.");
                valid = false;
            }
            return valid;
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0 && _bindingSource.Current is Product p)
            {
                _currentImagePath = p.ImagePath ?? string.Empty;
                DisplayProductImage(_currentImagePath);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _bindingSource.Current is Product p)
            {
                errorProvider.Clear();
                _bindingSource.ResetBindings(false);
                _currentImagePath = p.ImagePath ?? string.Empty;
                DisplayProductImage(_currentImagePath);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price)) return;

            string id = txtProductId.Text.Trim();
            if (string.IsNullOrEmpty(id) || _productList.Any(x => x.ProductId == id))
                id = GenerateNextId();

            var item = new Product
            {
                ProductId = id,
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _currentImagePath
            };

            _productList.Add(item);
            _bindingSource.Position = _productList.IndexOf(item);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is Product current)) return;
            if (!ValidateInputs(out decimal price)) return;

            current.ProductName = txtProductName.Text.Trim();
            current.Category = cboCategory.SelectedItem.ToString();
            current.Price = price;
            current.Quantity = (int)numQuantity.Value;
            current.ImagePath = _currentImagePath;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is Product current)) return;

            if (MessageBox.Show($"Xóa sản phẩm \"{current.ProductName}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _productList.Remove(current);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            dgvProducts.ClearSelection();
            txtProductId.Text = $"SP{_nextIdNumber:D3}";
            txtProductName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtImagePath.Clear();
            _currentImagePath = string.Empty;
            DisplayProductImage(null);
        }

        // Nhập kho nhanh
        private void btnStockIn_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is Product current)) return;
            int delta = (int)numAdjustQty.Value;
            current.Quantity += delta;
            _bindingSource.ResetBindings(false);
        }

        // Xuất kho nhanh
        private void btnStockOut_Click(object sender, EventArgs e)
        {
            if (!(_bindingSource.Current is Product current)) return;
            int delta = (int)numAdjustQty.Value;
            if (current.Quantity < delta)
            {
                MessageBox.Show("Số lượng tồn kho không đủ để xuất!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            current.Quantity -= delta;
            _bindingSource.ResetBindings(false);
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "DanhMucSieuThi.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var sw = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                    {
                        sw.WriteLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");
                        foreach (var p in _productList)
                        {
                            sw.WriteLine($"{p.ProductId},\"{p.ProductName.Replace("\"", "\"\"")}\",\"{p.Category}\",{p.Price.ToString(CultureInfo.InvariantCulture)},{p.Quantity},\"{p.ImagePath}\"");
                        }
                    }
                    MessageBox.Show("Xuất CSV thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnImportCsv_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "CSV Files (*.csv)|*.csv" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    _productList.Clear();
                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i])) continue;
                        string[] cols = lines[i].Split(',');
                        if (cols.Length < 5) continue;

                        decimal.TryParse(cols[3], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price);
                        int.TryParse(cols[4], out int qty);
                        _productList.Add(new Product
                        {
                            ProductId = cols[0].Trim('"'),
                            ProductName = cols[1].Trim('"'),
                            Category = cols[2].Trim('"'),
                            Price = price,
                            Quantity = qty,
                            ImagePath = cols.Length >= 6 ? cols[5].Trim('"') : ""
                        });
                    }
                    MessageBox.Show("Import CSV hoàn tất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}