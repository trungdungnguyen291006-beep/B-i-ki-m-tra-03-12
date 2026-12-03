namespace SupermarketMdiApp
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpAsyncReport;
        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.Label lblReportStatus;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.DataGridView dgvRevenueReport;

        private System.Windows.Forms.GroupBox grpRealtimeSync;
        private System.Windows.Forms.Button btnToggleSync;
        private System.Windows.Forms.Label lblLiveExchangeRate;
        private System.Windows.Forms.Label lblLiveOrderCount;
        private System.Windows.Forms.DataGridView dgvSyncLogs;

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
            this.grpAsyncReport = new System.Windows.Forms.GroupBox();
            this.btnLoadReport = new System.Windows.Forms.Button();
            this.lblReportStatus = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.dgvRevenueReport = new System.Windows.Forms.DataGridView();

            this.grpRealtimeSync = new System.Windows.Forms.GroupBox();
            this.btnToggleSync = new System.Windows.Forms.Button();
            this.lblLiveExchangeRate = new System.Windows.Forms.Label();
            this.lblLiveOrderCount = new System.Windows.Forms.Label();
            this.dgvSyncLogs = new System.Windows.Forms.DataGridView();

            this.grpAsyncReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenueReport)).BeginInit();
            this.grpRealtimeSync.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSyncLogs)).BeginInit();
            this.SuspendLayout();

            // GroupBox 1: Báo cáo bất đồng bộ (Scenario B)
            this.grpAsyncReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpAsyncReport.Location = new System.Drawing.Point(12, 10);
            this.grpAsyncReport.Size = new System.Drawing.Size(920, 260);
            this.grpAsyncReport.Text = "Scenario B: Tải & Tính Toán Báo Cáo Doanh Thu Bất Đồng Bộ (Async / Await + Task.Run)";
            this.grpAsyncReport.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnLoadReport,
                this.lblReportStatus,
                this.lblTotalRevenue,
                this.dgvRevenueReport
            });

            this.btnLoadReport.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLoadReport.ForeColor = System.Drawing.Color.White;
            this.btnLoadReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadReport.Location = new System.Drawing.Point(16, 26);
            this.btnLoadReport.Size = new System.Drawing.Size(210, 34);
            this.btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
            this.btnLoadReport.UseVisualStyleBackColor = false;
            this.btnLoadReport.Click += new System.EventHandler(this.btnLoadReport_Click);

            this.lblReportStatus.AutoSize = true;
            this.lblReportStatus.Location = new System.Drawing.Point(240, 35);
            this.lblReportStatus.Text = "Trạng thái: Nhấn nút để bắt đầu tổng hợp dữ liệu (mất ~4 giây trên Thread phụ)";

            this.lblTotalRevenue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalRevenue.Location = new System.Drawing.Point(640, 35);
            this.lblTotalRevenue.Size = new System.Drawing.Size(262, 20);
            this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalRevenue.Text = "Tổng doanh thu: 0 VNĐ";

            this.dgvRevenueReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvRevenueReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenueReport.Location = new System.Drawing.Point(16, 68);
            this.dgvRevenueReport.Size = new System.Drawing.Size(886, 178);

            // GroupBox 2: Đồng bộ thời gian thực Cross-Thread (Scenario C)
            this.grpRealtimeSync.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpRealtimeSync.Location = new System.Drawing.Point(12, 278);
            this.grpRealtimeSync.Size = new System.Drawing.Size(920, 260);
            this.grpRealtimeSync.Text = "Scenario C: Tiến Trình Chạy Ngầm Đồng Bộ Thời Gian Thực (Safe Cross-Thread với this.Invoke)";
            this.grpRealtimeSync.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnToggleSync,
                this.lblLiveExchangeRate,
                this.lblLiveOrderCount,
                this.dgvSyncLogs
            });

            this.btnToggleSync.Location = new System.Drawing.Point(16, 26);
            this.btnToggleSync.Size = new System.Drawing.Size(175, 32);
            this.btnToggleSync.Text = "Dừng Đồng Bộ Ngầm";
            this.btnToggleSync.Click += new System.EventHandler(this.btnToggleSync_Click);

            this.lblLiveExchangeRate.AutoSize = true;
            this.lblLiveExchangeRate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLiveExchangeRate.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblLiveExchangeRate.Location = new System.Drawing.Point(210, 33);
            this.lblLiveExchangeRate.Text = "Tỷ giá USD/VND: 25,450 VNĐ";

            this.lblLiveOrderCount.AutoSize = true;
            this.lblLiveOrderCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLiveOrderCount.ForeColor = System.Drawing.Color.DarkRed;
            this.lblLiveOrderCount.Location = new System.Drawing.Point(475, 33);
            this.lblLiveOrderCount.Text = "Đơn hàng POS đã quét: 1,240";

            this.dgvSyncLogs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvSyncLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSyncLogs.Location = new System.Drawing.Point(16, 66);
            this.dgvSyncLogs.Size = new System.Drawing.Size(886, 180);

            // frmAsyncReport
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 550);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmAsyncReport";
            this.Text = "Báo Cáo Thống Kê Bất Đồng Bộ & Đồng Bộ Thời Gian Thực";
            this.Controls.Add(this.grpRealtimeSync);
            this.Controls.Add(this.grpAsyncReport);
            this.Load += new System.EventHandler(this.frmAsyncReport_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAsyncReport_FormClosing);

            this.grpAsyncReport.ResumeLayout(false);
            this.grpAsyncReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenueReport)).EndInit();
            this.grpRealtimeSync.ResumeLayout(false);
            this.grpRealtimeSync.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSyncLogs)).EndInit();
            this.ResumeLayout(false);
        }
    }
}