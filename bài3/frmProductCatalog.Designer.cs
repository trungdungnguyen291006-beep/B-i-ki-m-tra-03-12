namespace SupermarketMdiApp
{
    partial class frmProductCatalog
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblImagePath;
        private System.Windows.Forms.TextBox txtImagePath;
        private System.Windows.Forms.PictureBox picProductImage;
        private System.Windows.Forms.Button btnSelectImage;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnImportCsv;

        private System.Windows.Forms.Panel pnlStockAdjust;
        private System.Windows.Forms.Label lblAdjustQty;
        private System.Windows.Forms.NumericUpDown numAdjustQty;
        private System.Windows.Forms.Button btnStockIn;
        private System.Windows.Forms.Button btnStockOut;

        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ErrorProvider errorProvider;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblProductId = new System.Windows.Forms.Label();
            this.txtProductId = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblImagePath = new System.Windows.Forms.Label();
            this.txtImagePath = new System.Windows.Forms.TextBox();
            this.picProductImage = new System.Windows.Forms.PictureBox();
            this.btnSelectImage = new System.Windows.Forms.Button();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnImportCsv = new System.Windows.Forms.Button();

            this.pnlStockAdjust = new System.Windows.Forms.Panel();
            this.lblAdjustQty = new System.Windows.Forms.Label();
            this.numAdjustQty = new System.Windows.Forms.NumericUpDown();
            this.btnStockIn = new System.Windows.Forms.Button();
            this.btnStockOut = new System.Windows.Forms.Button();

            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);

            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).BeginInit();
            this.pnlStockAdjust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAdjustQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();

            // grpInput
            this.grpInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpInput.Location = new System.Drawing.Point(12, 10);
            this.grpInput.Size = new System.Drawing.Size(890, 165);
            this.grpInput.Text = "Thông tin Sản phẩm Siêu thị";
            this.grpInput.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblProductId, this.txtProductId,
                this.lblProductName, this.txtProductName,
                this.lblCategory, this.cboCategory,
                this.lblPrice, this.txtPrice,
                this.lblQuantity, this.numQuantity,
                this.lblImagePath, this.txtImagePath,
                this.picProductImage, this.btnSelectImage
            });

            this.lblProductId.AutoSize = true;
            this.lblProductId.Location = new System.Drawing.Point(16, 28);
            this.lblProductId.Text = "Mã sản phẩm:";

            this.txtProductId.Location = new System.Drawing.Point(112, 25);
            this.txtProductId.Size = new System.Drawing.Size(205, 23);
            this.txtProductId.ReadOnly = true;

            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(16, 63);
            this.lblProductName.Text = "Tên sản phẩm:";

            this.txtProductName.Location = new System.Drawing.Point(112, 60);
            this.txtProductName.Size = new System.Drawing.Size(205, 23);

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(16, 98);
            this.lblCategory.Text = "Ngành hàng:";

            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Location = new System.Drawing.Point(112, 95);
            this.cboCategory.Size = new System.Drawing.Size(205, 23);

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(348, 28);
            this.lblPrice.Text = "Đơn giá (VNĐ):";

            this.txtPrice.Location = new System.Drawing.Point(450, 25);
            this.txtPrice.Size = new System.Drawing.Size(195, 23);

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(348, 63);
            this.lblQuantity.Text = "Số lượng tồn:";

            this.numQuantity.Location = new System.Drawing.Point(450, 60);
            this.numQuantity.Size = new System.Drawing.Size(195, 23);
            this.numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });

            this.lblImagePath.AutoSize = true;
            this.lblImagePath.Location = new System.Drawing.Point(348, 98);
            this.lblImagePath.Text = "Đường dẫn ảnh:";

            this.txtImagePath.Location = new System.Drawing.Point(450, 95);
            this.txtImagePath.Size = new System.Drawing.Size(195, 23);
            this.txtImagePath.ReadOnly = true;

            this.picProductImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.picProductImage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProductImage.Location = new System.Drawing.Point(675, 20);
            this.picProductImage.Size = new System.Drawing.Size(195, 102);
            this.picProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.btnSelectImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSelectImage.Location = new System.Drawing.Point(675, 127);
            this.btnSelectImage.Size = new System.Drawing.Size(195, 27);
            this.btnSelectImage.Text = "Chọn ảnh...";
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);

            // Buttons CRUD & CSV
            this.btnAdd.Location = new System.Drawing.Point(12, 183);
            this.btnAdd.Size = new System.Drawing.Size(95, 30);
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(113, 183);
            this.btnUpdate.Size = new System.Drawing.Size(95, 30);
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(214, 183);
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new System.Drawing.Point(300, 183);
            this.btnClear.Size = new System.Drawing.Size(95, 30);
            this.btnClear.Text = "Làm mới";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.btnImportCsv.Location = new System.Drawing.Point(410, 183);
            this.btnImportCsv.Size = new System.Drawing.Size(95, 30);
            this.btnImportCsv.Text = "Import CSV";
            this.btnImportCsv.Click += new System.EventHandler(this.btnImportCsv_Click);

            this.btnExportCsv.Location = new System.Drawing.Point(511, 183);
            this.btnExportCsv.Size = new System.Drawing.Size(95, 30);
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            // Panel Nhập / Xuất kho nhanh
            this.pnlStockAdjust.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.pnlStockAdjust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStockAdjust.Location = new System.Drawing.Point(618, 181);
            this.pnlStockAdjust.Size = new System.Drawing.Size(284, 34);
            this.pnlStockAdjust.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblAdjustQty, this.numAdjustQty, this.btnStockIn, this.btnStockOut
            });

            this.lblAdjustQty.AutoSize = true;
            this.lblAdjustQty.Location = new System.Drawing.Point(6, 8);
            this.lblAdjustQty.Text = "SL:";

            this.numAdjustQty.Location = new System.Drawing.Point(32, 5);
            this.numAdjustQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numAdjustQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numAdjustQty.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numAdjustQty.Size = new System.Drawing.Size(65, 23);

            this.btnStockIn.Location = new System.Drawing.Point(104, 4);
            this.btnStockIn.Size = new System.Drawing.Size(85, 24);
            this.btnStockIn.Text = "+ Nhập kho";
            this.btnStockIn.Click += new System.EventHandler(this.btnStockIn_Click);

            this.btnStockOut.Location = new System.Drawing.Point(193, 4);
            this.btnStockOut.Size = new System.Drawing.Size(84, 24);
            this.btnStockOut.Text = "- Xuất kho";
            this.btnStockOut.Click += new System.EventHandler(this.btnStockOut_Click);

            // dgvProducts
            this.dgvProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(12, 222);
            this.dgvProducts.Size = new System.Drawing.Size(890, 270);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);

            this.errorProvider.ContainerControl = this;

            // frmProductCatalog
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 504);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmProductCatalog";
            this.Text = "Quản Lý Danh Mục Sản Phẩm & Kho Siêu Thị";
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.pnlStockAdjust);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.btnImportCsv);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.grpInput);
            this.Load += new System.EventHandler(this.frmProductCatalog_Load);

            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).EndInit();
            this.pnlStockAdjust.ResumeLayout(false);
            this.pnlStockAdjust.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAdjustQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
        }
    }
}