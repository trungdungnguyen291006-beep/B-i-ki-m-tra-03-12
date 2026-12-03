using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InventoryManagerApp
{
    public partial class frmInventoryManager : Form
    {
        private BindingList<Product> _productList;
        private BindingSource _bindingSource;
        private int _nextIdNumber = 1;
        private string _currentImagePath = string.Empty;

        public frmInventoryManager()
        {
            InitializeComponent();
        }

        private void frmInventoryManager_Load(object sender, EventArgs e)
        {
            AssignToolStripIcons();
            LoadCategories();
            ConfigureDataGridView();
            InitializeDataBinding();
            UpdateStatusStrip();

            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            clockTimer.Start();
        }

        // Tạo biểu tượng Icon trực tiếp cho ToolStrip (không cần thêm file ảnh ngoài)
        private void AssignToolStripIcons()
        {
            tsbOpen.Image = CreateToolIcon(Color.SteelBlue, "O");
            tsbSave.Image = CreateToolIcon(Color.SeaGreen, "S");
            tsbImport.Image = CreateToolIcon(Color.DarkOrange, "↓");
            tsbExport.Image = CreateToolIcon(Color.RoyalBlue, "↑");
            tsbExit.Image = CreateToolIcon(Color.Crimson, "X");
        }

        private Bitmap CreateToolIcon(Color bgColor, string symbol)
        {
            var bmp = new Bitmap(16, 16);
            using (var g = Graphics.FromImage(bmp))
            using (var brush = new SolidBrush(bgColor))
            using (var font = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.Clear(Color.Transparent);
                g.FillRectangle(brush, 1, 1, 14, 14);
                g.DrawString(symbol, font, Brushes.White, new RectangleF(0, 0, 16, 16), sf);
            }
            return bmp;
        }

        private void LoadCategories()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Laptop",
                "Điện thoại",
                "Màn hình",
                "Thiết bị mạng",
                "Linh kiện & Phụ kiện"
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
                new DataGridViewTextBoxColumn
                {
                    Name = "colProductId",
                    HeaderText = "Mã SP",
                    DataPropertyName = "ProductId",
                    FillWeight = 11
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colProductName",
                    HeaderText = "Tên sản phẩm",
                    DataPropertyName = "ProductName",
                    FillWeight = 26
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colCategory",
                    HeaderText = "Loại sản phẩm",
                    DataPropertyName = "Category",
                    FillWeight = 16
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colPrice",
                    HeaderText = "Đơn giá",
                    DataPropertyName = "Price",
                    FillWeight = 16,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "#,##0 VNĐ",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colQuantity",
                    HeaderText = "Số lượng",
                    DataPropertyName = "Quantity",
                    FillWeight = 11,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "colImageFile",
                    HeaderText = "Tệp hình ảnh",
                    DataPropertyName = "ImageFileName",
                    FillWeight = 20
                }
            });
        }

        private void InitializeDataBinding()
        {
            _productList = new BindingList<Product>
            {
                new Product { ProductId = GenerateNextId(), ProductName = "Laptop ASUS Zenbook 14", Category = "Laptop", Price = 24990000, Quantity = 10, ImagePath = "" },
                new Product { ProductId = GenerateNextId(), ProductName = "Samsung Galaxy S24 Ultra", Category = "Điện thoại", Price = 29990000, Quantity = 15, ImagePath = "" },
                new Product { ProductId = GenerateNextId(), ProductName = "Router Wi-Fi 6 TP-Link AX55", Category = "Thiết bị mạng", Price = 1650000, Quantity = 30, ImagePath = "" }
            };

            // Tự động cập nhật StatusStrip mỗi khi danh sách thay đổi (Thêm/Sửa/Xóa/Import)
            _productList.ListChanged += (s, e) => UpdateStatusStrip();

            _bindingSource = new BindingSource { DataSource = _productList };
            dgvProducts.DataSource = _bindingSource;

            txtProductId.DataBindings.Add("Text", _bindingSource, "ProductId", true, DataSourceUpdateMode.Never);
            txtProductName.DataBindings.Add("Text", _bindingSource, "ProductName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", _bindingSource, "Quantity", true, DataSourceUpdateMode.Never);
            txtImagePath.DataBindings.Add("Text", _bindingSource, "ImagePath", true, DataSourceUpdateMode.Never);
        }

        private string GenerateNextId()
        {
            return $"SP{_nextIdNumber++:D3}";
        }

        // Cập nhật tổng số lượng và tổng giá trị kho lên StatusStrip
        private void UpdateStatusStrip()
        {
            int totalQty = _productList.Sum(p => p.Quantity);
            decimal totalValue = _productList.Sum(p => p.TotalValue);

            lblTotalQuantity.Text = $"Tổng SL tồn: {totalQty:N0} sản phẩm";
            lblTotalValue.Text = $"Tổng giá trị kho: {totalValue:N0} VNĐ";
        }

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // Hiển thị ảnh lên PictureBox mà không khóa file ảnh trên ổ cứng
        private void DisplayProductImage(string imagePath)
        {
            if (picProductImage.Image != null)
            {
                Image oldImage = picProductImage.Image;
                picProductImage.Image = null;
                oldImage.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    using (var tempImg = Image.FromStream(fs))
                    {
                        picProductImage.Image = new Bitmap(tempImg);
                    }
                }
                catch
                {
                    picProductImage.Image = null;
                }
            }
        }

        // 1. Xử lý chọn hình ảnh với OpenFileDialog
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh sản phẩm";
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Multiselect = false;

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
            bool isValid = true;
            parsedPrice = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống.");
                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0 || cboCategory.SelectedItem == null)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0.");
                isValid = false;
            }

            return isValid;
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count > 0 && _bindingSource.Current is Product selected)
            {
                _currentImagePath = selected.ImagePath ?? string.Empty;
                DisplayProductImage(_currentImagePath);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _bindingSource.Current is Product selected)
            {
                errorProvider.Clear();
                _bindingSource.ResetBindings(false);
                _currentImagePath = selected.ImagePath ?? string.Empty;
                DisplayProductImage(_currentImagePath);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price))
                return;

            string id = txtProductId.Text.Trim();
            if (string.IsNullOrEmpty(id) || _productList.Any(p => p.ProductId == id))
            {
                id = GenerateNextId();
            }

            var newProduct = new Product
            {
                ProductId = id,
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = _currentImagePath
            };

            _productList.Add(newProduct);
            _bindingSource.Position = _productList.IndexOf(newProduct);
            MessageBox.Show("Thêm sản phẩm vào kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 || !(_bindingSource.Current is Product currentProduct))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trên danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal price))
                return;

            currentProduct.ProductName = txtProductName.Text.Trim();
            currentProduct.Category = cboCategory.SelectedItem.ToString();
            currentProduct.Price = price;
            currentProduct.Quantity = (int)numQuantity.Value;
            currentProduct.ImagePath = _currentImagePath;

            MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 || !(_bindingSource.Current is Product currentProduct))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm \"{currentProduct.ProductName}\" ({currentProduct.ProductId})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                _productList.Remove(currentProduct);
                if (_productList.Count == 0)
                {
                    ResetInputFields();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetInputFields();
        }

        private void ResetInputFields()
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
            txtProductName.Focus();
        }

        // 2A. Xuất báo cáo CSV (SaveFileDialog)
        private void ExportCsv_Click(object sender, EventArgs e)
        {
            if (_productList.Count == 0)
            {
                MessageBox.Show("Danh sách kho đang trống, không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo kho hàng (CSV)";
                sfd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                sfd.FileName = $"BaoCaoKho_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Ghi UTF-8 có BOM để mở trực tiếp bằng Excel không lỗi tiếng Việt
                        using (var writer = new StreamWriter(sfd.FileName, false, new UTF8Encoding(true)))
                        {
                            writer.WriteLine("ProductId,ProductName,Category,Price,Quantity,ImagePath");
                            foreach (Product p in _productList)
                            {
                                string line = string.Join(",",
                                    EscapeCsv(p.ProductId),
                                    EscapeCsv(p.ProductName),
                                    EscapeCsv(p.Category),
                                    p.Price.ToString(CultureInfo.InvariantCulture),
                                    p.Quantity.ToString(CultureInfo.InvariantCulture),
                                    EscapeCsv(p.ImagePath ?? string.Empty));
                                writer.WriteLine(line);
                            }
                        }

                        MessageBox.Show($"Xuất báo cáo thành công tới:\n{sfd.FileName}", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xuất file CSV:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 2B. Nhập dữ liệu từ CSV (OpenFileDialog)
        private void ImportCsv_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file CSV để nhập dữ liệu kho";
                ofd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                        if (lines.Length <= 1)
                        {
                            MessageBox.Show("File CSV không có dữ liệu sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var imported = new List<Product>();
                        char delimiter = lines[0].Contains(";") && !lines[0].Contains(",") ? ';' : ',';

                        for (int i = 1; i < lines.Length; i++)
                        {
                            if (string.IsNullOrWhiteSpace(lines[i]))
                                continue;

                            List<string> cols = ParseCsvLine(lines[i], delimiter);
                            if (cols.Count < 5)
                                continue;

                            decimal.TryParse(cols[3], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price);
                            int.TryParse(cols[4], NumberStyles.Any, CultureInfo.InvariantCulture, out int qty);
                            string imgPath = cols.Count >= 6 ? cols[5] : string.Empty;

                            // Tự bổ sung danh mục mới vào ComboBox nếu file CSV chứa loại chưa có sẵn
                            string category = cols[2].Trim();
                            if (!string.IsNullOrEmpty(category) && !cboCategory.Items.Contains(category))
                            {
                                cboCategory.Items.Add(category);
                            }

                            imported.Add(new Product
                            {
                                ProductId = cols[0].Trim(),
                                ProductName = cols[1].Trim(),
                                Category = category,
                                Price = price,
                                Quantity = qty,
                                ImagePath = imgPath.Trim()
                            });
                        }

                        _productList.RaiseListChangedEvents = false;
                        _productList.Clear();
                        foreach (var item in imported)
                        {
                            _productList.Add(item);
                        }
                        _productList.RaiseListChangedEvents = true;
                        _productList.ResetBindings();

                        SyncNextIdNumber();
                        UpdateStatusStrip();

                        if (_productList.Count > 0)
                        {
                            _bindingSource.Position = 0;
                            DisplayProductImage(_productList[0].ImagePath);
                        }
                        else
                        {
                            ResetInputFields();
                        }

                        MessageBox.Show($"Đã nhập thành công {imported.Count} sản phẩm từ file CSV!", "Nhập CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi đọc file CSV:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SyncNextIdNumber()
        {
            int maxNum = 0;
            foreach (var p in _productList)
            {
                if (!string.IsNullOrEmpty(p.ProductId) && p.ProductId.StartsWith("SP") &&
                    int.TryParse(p.ProductId.Substring(2), out int num) && num > maxNum)
                {
                    maxNum = num;
                }
            }
            _nextIdNumber = maxNum + 1;
        }

        private string EscapeCsv(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }

        private List<string> ParseCsvLine(string line, char delimiter)
        {
            var fields = new List<string>();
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
                    else if (c == delimiter)
                    {
                        fields.Add(current.ToString());
                        current.Clear();
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            fields.Add(current.ToString());
            return fields;
        }

        // 3. Xác nhận thoát ứng dụng khi bấm Exit hoặc nút X đóng Form
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình quản lý kho không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                clockTimer.Stop();
            }
        }
    }
}