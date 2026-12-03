namespace InventoryManagerApp
{
    partial class frmInventoryManager
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuOpenFile;
        private System.Windows.Forms.ToolStripMenuItem mnuSaveReport;
        private System.Windows.Forms.ToolStripSeparator mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuImportCsv;
        private System.Windows.Forms.ToolStripMenuItem mnuExportCsv;

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripSeparator tsbSep1;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripSeparator tsbSep2;
        private System.Windows.Forms.ToolStripButton tsbExit;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalQuantity;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalValue;
        private System.Windows.Forms.ToolStripStatusLabel lblClock;

        private System.Windows.Forms.Panel pnlMain;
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

        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Timer clockTimer;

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

            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpenFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSaveReport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExportCsv = new System.Windows.Forms.ToolStripMenuItem();

            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbImport = new System.Windows.Forms.ToolStripButton();
            this.tsbExport = new System.Windows.Forms.ToolStripButton();
            this.tsbSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbExit = new System.Windows.Forms.ToolStripButton();

            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblTotalQuantity = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTotalValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblClock = new System.Windows.Forms.ToolStripStatusLabel();

            this.pnlMain = new System.Windows.Forms.Panel();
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

            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.clockTimer = new System.Windows.Forms.Timer(this.components);

            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();

            // MenuStrip
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuSystem,
                this.mnuTools
            });
            this.menuStrip.Name = "menuStrip";

            this.mnuSystem.Text = "&System";
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuOpenFile,
                this.mnuSaveReport,
                this.mnuSep1,
                this.mnuExit
            });

            this.mnuOpenFile.Text = "Open File...";
            this.mnuOpenFile.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            this.mnuOpenFile.Click += new System.EventHandler(this.ImportCsv_Click);

            this.mnuSaveReport.Text = "Save Report...";
            this.mnuSaveReport.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.mnuSaveReport.Click += new System.EventHandler(this.ExportCsv_Click);

            this.mnuExit.Text = "Exit";
            this.mnuExit.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
            this.mnuExit.Click += new System.EventHandler(this.Exit_Click);

            this.mnuTools.Text = "&Tools";
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuImportCsv,
                this.mnuExportCsv
            });

            this.mnuImportCsv.Text = "Import CSV...";
            this.mnuImportCsv.Click += new System.EventHandler(this.ImportCsv_Click);

            this.mnuExportCsv.Text = "Export CSV...";
            this.mnuExportCsv.Click += new System.EventHandler(this.ExportCsv_Click);

            // ToolStrip
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.tsbOpen,
                this.tsbSave,
                this.tsbSep1,
                this.tsbImport,
                this.tsbExport,
                this.tsbSep2,
                this.tsbExit
            });
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;

            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbOpen.Text = "Open File";
            this.tsbOpen.Click += new System.EventHandler(this.ImportCsv_Click);

            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbSave.Text = "Save Report";
            this.tsbSave.Click += new System.EventHandler(this.ExportCsv_Click);

            this.tsbImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbImport.Text = "Import CSV";
            this.tsbImport.Click += new System.EventHandler(this.ImportCsv_Click);

            this.tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbExport.Text = "Export CSV";
            this.tsbExport.Click += new System.EventHandler(this.ExportCsv_Click);

            this.tsbExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.tsbExit.Text = "Exit";
            this.tsbExit.Click += new System.EventHandler(this.Exit_Click);

            // StatusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.lblTotalQuantity,
                this.lblTotalValue,
                this.lblClock
            });
            this.statusStrip.Name = "statusStrip";

            this.lblTotalQuantity.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblTotalQuantity.Text = "Tổng SL tồn: 0";
            this.lblTotalQuantity.Padding = new System.Windows.Forms.Padding(4, 0, 10, 0);

            this.lblTotalValue.Spring = true;
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalValue.Text = "Tổng giá trị kho: 0 VNĐ";
            this.lblTotalValue.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);

            this.lblClock.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblClock.Text = "00/00/0000 00:00:00";
            this.lblClock.Padding = new System.Windows.Forms.Padding(10, 0, 6, 0);

            // pnlMain
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Controls.Add(this.dgvProducts);
            this.pnlMain.Controls.Add(this.btnClear);
            this.pnlMain.Controls.Add(this.btnDelete);
            this.pnlMain.Controls.Add(this.btnUpdate);
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.grpInput);

            // grpInput
            this.grpInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpInput.Location = new System.Drawing.Point(12, 10);
            this.grpInput.Size = new System.Drawing.Size(896, 172);
            this.grpInput.Text = "Thông tin sản phẩm & Hình ảnh";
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

            // Cột nhập liệu bên trái
            this.lblProductId.AutoSize = true;
            this.lblProductId.Location = new System.Drawing.Point(16, 30);
            this.lblProductId.Text = "Mã sản phẩm:";

            this.txtProductId.Location = new System.Drawing.Point(115, 27);
            this.txtProductId.Size = new System.Drawing.Size(210, 23);
            this.txtProductId.ReadOnly = true;

            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(16, 66);
            this.lblProductName.Text = "Tên sản phẩm:";

            this.txtProductName.Location = new System.Drawing.Point(115, 63);
            this.txtProductName.Size = new System.Drawing.Size(210, 23);

            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(16, 102);
            this.lblCategory.Text = "Loại sản phẩm:";

            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Location = new System.Drawing.Point(115, 99);
            this.cboCategory.Size = new System.Drawing.Size(210, 23);

            // Cột nhập liệu ở giữa
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(355, 30);
            this.lblPrice.Text = "Đơn giá (VNĐ):";

            this.txtPrice.Location = new System.Drawing.Point(458, 27);
            this.txtPrice.Size = new System.Drawing.Size(195, 23);

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(355, 66);
            this.lblQuantity.Text = "Số lượng tồn:";

            this.numQuantity.Location = new System.Drawing.Point(458, 63);
            this.numQuantity.Size = new System.Drawing.Size(195, 23);
            this.numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });

            this.lblImagePath.AutoSize = true;
            this.lblImagePath.Location = new System.Drawing.Point(355, 102);
            this.lblImagePath.Text = "Đường dẫn ảnh:";

            this.txtImagePath.Location = new System.Drawing.Point(458, 99);
            this.txtImagePath.Size = new System.Drawing.Size(195, 23);
            this.txtImagePath.ReadOnly = true;

            // Khu vực hình ảnh bên phải
            this.picProductImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.picProductImage.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProductImage.Location = new System.Drawing.Point(682, 22);
            this.picProductImage.Size = new System.Drawing.Size(196, 108);
            this.picProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProductImage.TabStop = false;

            this.btnSelectImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSelectImage.Location = new System.Drawing.Point(682, 135);
            this.btnSelectImage.Size = new System.Drawing.Size(196, 27);
            this.btnSelectImage.Text = "Chọn ảnh...";
            this.btnSelectImage.UseVisualStyleBackColor = true;
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);

            // Các nút CRUD
            this.btnAdd.Location = new System.Drawing.Point(12, 190);
            this.btnAdd.Size = new System.Drawing.Size(110, 32);
            this.btnAdd.Text = "Thêm mới";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(130, 190);
            this.btnUpdate.Size = new System.Drawing.Size(110, 32);
            this.btnUpdate.Text = "Cập nhật";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(248, 190);
            this.btnDelete.Size = new System.Drawing.Size(110, 32);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new System.Drawing.Point(366, 190);
            this.btnClear.Size = new System.Drawing.Size(125, 32);
            this.btnClear.Text = "Làm mới / Hủy";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // DataGridView
            this.dgvProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(12, 232);
            this.dgvProducts.Size = new System.Drawing.Size(896, 250);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);

            // ErrorProvider & Clock Timer
            this.errorProvider.ContainerControl = this;

            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);

            // Form (Thứ tự Add quyết định Docking: pnlMain trước, menuStrip sau cùng để nằm trên cùng)
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 560);
            this.MinimumSize = new System.Drawing.Size(936, 599);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "frmInventoryManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Kho Hàng & Xuất Báo Cáo Tổng Hợp";
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);

            this.Load += new System.EventHandler(this.frmInventoryManager_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmInventoryManager_FormClosing);

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}