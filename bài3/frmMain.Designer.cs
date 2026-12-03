namespace SupermarketMdiApp
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripSeparator mnuSepSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;

        private System.Windows.Forms.ToolStripMenuItem mnuCatalog;
        private System.Windows.Forms.ToolStripMenuItem mnuProducts;
        private System.Windows.Forms.ToolStripMenuItem mnuStockInOut;

        private System.Windows.Forms.ToolStripMenuItem mnuReport;
        private System.Windows.Forms.ToolStripMenuItem mnuRevenueReport;

        private System.Windows.Forms.ToolStripMenuItem mnuWindow;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem mnuTileVertical;

        private System.Windows.Forms.StatusStrip statusStripMain;
        private System.Windows.Forms.ToolStripStatusLabel lblCurrentUser;
        private System.Windows.Forms.ToolStripStatusLabel lblSystemStatus;
        private System.Windows.Forms.ToolStripProgressBar prgMainTask;
        private System.Windows.Forms.ToolStripStatusLabel lblRealtimeSync;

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
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSepSystem = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCatalog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStockInOut = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRevenueReport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuWindow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileVertical = new System.Windows.Forms.ToolStripMenuItem();

            this.statusStripMain = new System.Windows.Forms.StatusStrip();
            this.lblCurrentUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSystemStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgMainTask = new System.Windows.Forms.ToolStripProgressBar();
            this.lblRealtimeSync = new System.Windows.Forms.ToolStripStatusLabel();

            this.menuStripMain.SuspendLayout();
            this.statusStripMain.SuspendLayout();
            this.SuspendLayout();

            // MenuStrip
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuSystem,
                this.mnuCatalog,
                this.mnuReport,
                this.mnuWindow
            });
            this.menuStripMain.MdiWindowListItem = this.mnuWindow;
            this.menuStripMain.Name = "menuStripMain";

            // Menu Hệ thống
            this.mnuSystem.Text = "&Hệ thống";
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuLogout,
                this.mnuSepSystem,
                this.mnuExit
            });

            this.mnuLogout.Text = "Đăng xuất";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);

            this.mnuExit.Text = "Thoát";
            this.mnuExit.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);

            // Menu Danh mục
            this.mnuCatalog.Text = "&Danh mục";
            this.mnuCatalog.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuProducts,
                this.mnuStockInOut
            });

            this.mnuProducts.Text = "Quản lý Sản phẩm";
            this.mnuProducts.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P;
            this.mnuProducts.Click += new System.EventHandler(this.mnuProducts_Click);

            this.mnuStockInOut.Text = "Quản lý Nhập xuất";
            this.mnuStockInOut.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I;
            this.mnuStockInOut.Click += new System.EventHandler(this.mnuStockInOut_Click);

            // Menu Báo cáo
            this.mnuReport.Text = "&Báo cáo";
            this.mnuReport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuRevenueReport
            });

            this.mnuRevenueReport.Text = "Thống kê Doanh thu";
            this.mnuRevenueReport.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R;
            this.mnuRevenueReport.Click += new System.EventHandler(this.mnuRevenueReport_Click);

            // Menu Cửa sổ
            this.mnuWindow.Text = "&Cửa sổ";
            this.mnuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.mnuCascade,
                this.mnuTileHorizontal,
                this.mnuTileVertical
            });

            this.mnuCascade.Text = "Cascade (Xếp chồng)";
            this.mnuCascade.Click += new System.EventHandler(this.mnuCascade_Click);

            this.mnuTileHorizontal.Text = "Tile Horizontal (Xếp ngang)";
            this.mnuTileHorizontal.Click += new System.EventHandler(this.mnuTileHorizontal_Click);

            this.mnuTileVertical.Text = "Tile Vertical (Xếp dọc)";
            this.mnuTileVertical.Click += new System.EventHandler(this.mnuTileVertical_Click);

            // StatusStrip
            this.statusStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            {
                this.lblCurrentUser,
                this.lblSystemStatus,
                this.prgMainTask,
                this.lblRealtimeSync
            });
            this.statusStripMain.Name = "statusStripMain";

            this.lblCurrentUser.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblCurrentUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentUser.Padding = new System.Windows.Forms.Padding(4, 0, 10, 0);
            this.lblCurrentUser.Text = "Người dùng: Admin (Quản lý siêu thị)";

            this.lblSystemStatus.Spring = true;
            this.lblSystemStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSystemStatus.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblSystemStatus.Text = "Trạng thái: Sẵn sàng";

            this.prgMainTask.Name = "prgMainTask";
            this.prgMainTask.Size = new System.Drawing.Size(170, 16);
            this.prgMainTask.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.prgMainTask.MarqueeAnimationSpeed = 25;
            this.prgMainTask.Visible = false;

            this.lblRealtimeSync.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblRealtimeSync.Padding = new System.Windows.Forms.Padding(10, 0, 6, 0);
            this.lblRealtimeSync.Text = "Đồng bộ Live: Chưa kích hoạt";

            // frmMain (Form Cha MDI)
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG MDI QUẢN LÝ SIÊU THỊ & ĐỒNG BỘ DỮ LIỆU";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Controls.Add(this.statusStripMain);
            this.Controls.Add(this.menuStripMain);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);

            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.statusStripMain.ResumeLayout(false);
            this.statusStripMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}