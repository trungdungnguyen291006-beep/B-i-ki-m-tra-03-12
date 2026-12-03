using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupermarketMdiApp
{
    public partial class frmAsyncReport : Form
    {
        private BindingList<RealtimeSyncLog> _syncLogs;
        private CancellationTokenSource _syncCts;
        private int _totalPosOrders = 1240;
        private decimal _usdRate = 25450m;

        public frmAsyncReport()
        {
            InitializeComponent();
        }

        private void frmAsyncReport_Load(object sender, EventArgs e)
        {
            ConfigureReportGrid();
            ConfigureSyncLogGrid();
            StartRealtimeSyncWorker();
        }

        private void ConfigureReportGrid()
        {
            dgvRevenueReport.AutoGenerateColumns = false;
            dgvRevenueReport.ReadOnly = true;
            dgvRevenueReport.AllowUserToAddRows = false;
            dgvRevenueReport.RowHeadersVisible = false;
            dgvRevenueReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRevenueReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRevenueReport.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Ngành hàng", DataPropertyName = "Category", FillWeight = 28 },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Số đơn hàng",
                    DataPropertyName = "TotalOrders",
                    FillWeight = 16,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "SL sản phẩm bán",
                    DataPropertyName = "ItemsSold",
                    FillWeight = 18,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleCenter }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Doanh thu gộp",
                    DataPropertyName = "GrossRevenue",
                    FillWeight = 19,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
                },
                new DataGridViewTextBoxColumn
                {
                    HeaderText = "Lợi nhuận ước tính",
                    DataPropertyName = "EstimatedProfit",
                    FillWeight = 19,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 VNĐ", Alignment = DataGridViewContentAlignment.MiddleRight }
                }
            });
        }

        private void ConfigureSyncLogGrid()
        {
            dgvSyncLogs.AutoGenerateColumns = false;
            dgvSyncLogs.ReadOnly = true;
            dgvSyncLogs.AllowUserToAddRows = false;
            dgvSyncLogs.RowHeadersVisible = false;
            dgvSyncLogs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSyncLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvSyncLogs.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Thời điểm", DataPropertyName = "SyncTime", FillWeight = 15 },
                new DataGridViewTextBoxColumn { HeaderText = "Loại đồng bộ", DataPropertyName = "EventType", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "Nội dung chi tiết", DataPropertyName = "Detail", FillWeight = 45 },
                new DataGridViewTextBoxColumn { HeaderText = "Ngữ cảnh Thread", DataPropertyName = "ThreadInfo", FillWeight = 20 }
            });

            _syncLogs = new BindingList<RealtimeSyncLog>();
            dgvSyncLogs.DataSource = _syncLogs;
        }

        // =========================================================================
        // SCENARIO B: Tải dữ liệu bất đồng bộ (async / await + Task.Run)
        // =========================================================================
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            btnLoadReport.Enabled = false;
            lblReportStatus.Text = "Đang truy xuất & tính toán báo cáo trên Thread phụ (UI vẫn thao tác bình thường)...";

            // Bật ProgressBar trên StatusStrip của Form Cha MDI
            frmMain mainForm = this.MdiParent as frmMain;
            mainForm?.SetTaskProgress(true, "Đang tổng hợp báo cáo doanh thu siêu thị...");

            try
            {
                int uiThreadId = Thread.CurrentThread.ManagedThreadId;

                // Đẩy tác vụ tính toán nặng xuống Worker Thread bằng Task.Run
                List<RevenueReportItem> reportData = await Task.Run(() => CalculateHeavyRevenueReport());

                // Sau await, ngữ cảnh tự động quay về UI Thread -> Gán dữ liệu an toàn lên Grid
                dgvRevenueReport.DataSource = reportData;
                decimal sumRevenue = reportData.Sum(r => r.GrossRevenue);
                lblTotalRevenue.Text = $"Tổng doanh thu: {sumRevenue:N0} VNĐ";
                lblReportStatus.Text = $"Hoàn tất lúc {DateTime.Now:HH:mm:ss} (UI Thread #{uiThreadId} không hề bị khóa).";
            }
            catch (Exception ex)
            {
                lblReportStatus.Text = "Lỗi khi tải báo cáo.";
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Tắt ProgressBar trên Form Cha và mở lại nút
                mainForm?.SetTaskProgress(false, "Tải báo cáo doanh thu hoàn tất");
                btnLoadReport.Enabled = true;
            }
        }

        // Hàm giả lập truy xuất CSDL lớn & tính toán lặp nặng mất ~4 giây
        private List<RevenueReportItem> CalculateHeavyRevenueReport()
        {
            // Giả lập độ trễ truy vấn dữ liệu từ máy chủ (4 giây)
            Thread.Sleep(4000);

            // Giả lập vòng lặp tính toán thống kê khối lượng lớn
            double checksum = 0;
            for (int i = 1; i <= 15_000_000; i++)
            {
                checksum += Math.Sqrt(i);
            }

            var rnd = new Random();
            return new List<RevenueReportItem>
            {
                new RevenueReportItem { Category = "Thực phẩm tươi sống", TotalOrders = 1420 + rnd.Next(50), ItemsSold = 4850, GrossRevenue = 342500000m, EstimatedProfit = 68500000m },
                new RevenueReportItem { Category = "Đồ uống & Sữa", TotalOrders = 2150 + rnd.Next(50), ItemsSold = 8920, GrossRevenue = 289400000m, EstimatedProfit = 52092000m },
                new RevenueReportItem { Category = "Hóa mỹ phẩm", TotalOrders = 980 + rnd.Next(30), ItemsSold = 2310, GrossRevenue = 415800000m, EstimatedProfit = 103950000m },
                new RevenueReportItem { Category = "Đồ gia dụng", TotalOrders = 610 + rnd.Next(20), ItemsSold = 1140, GrossRevenue = 528000000m, EstimatedProfit = 132000000m },
                new RevenueReportItem { Category = "Bánh kẹo & Đồ khô", TotalOrders = 1790 + rnd.Next(40), ItemsSold = 6420, GrossRevenue = 196750000m, EstimatedProfit = 39350000m }
            };
        }

        // =========================================================================
        // SCENARIO C: Tiến trình chạy ngầm & Cập nhật UI an toàn (Safe Cross-Thread)
        // =========================================================================
        private void StartRealtimeSyncWorker()
        {
            if (_syncCts != null && !_syncCts.IsCancellationRequested)
                return;

            _syncCts = new CancellationTokenSource();
            CancellationToken token = _syncCts.Token;
            btnToggleSync.Text = "Dừng Đồng Bộ Ngầm";

            // Chạy tiến trình ngầm định kỳ mỗi 2 giây bằng Task.Run
            Task.Run(async () =>
            {
                var rnd = new Random();
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token);
                    }
                    catch (TaskCanceledException)
                    {
                        break;
                    }

                    int workerThreadId = Thread.CurrentThread.ManagedThreadId;
                    int newOrders = rnd.Next(1, 6);
                    int rateDelta = rnd.Next(-15, 20);

                    _totalPosOrders += newOrders;
                    _usdRate += rateDelta;

                    var logEntry = new RealtimeSyncLog
                    {
                        SyncTime = DateTime.Now.ToString("HH:mm:ss"),
                        EventType = "Quét POS & Tỷ giá",
                        Detail = $"+{newOrders} đơn mới (Tổng: {_totalPosOrders:N0}) | USD/VND: {_usdRate:N0} VNĐ",
                        ThreadInfo = $"Worker Thread #{workerThreadId}"
                    };

                    // Quy tắc Thread Safety: Chuyển ngữ cảnh về UI Thread bằng InvokeRequired / this.Invoke()
                    UpdateRealtimeUiSafe(logEntry);
                }
            }, token);
        }

        private void StopRealtimeSyncWorker()
        {
            if (_syncCts != null)
            {
                _syncCts.Cancel();
                _syncCts.Dispose();
                _syncCts = null;
            }
            btnToggleSync.Text = "Bật Đồng Bộ Ngầm";
        }

        // Bắt buộc kiểm tra InvokeRequired và dùng this.Invoke() trước khi chạm vào Control
        private void UpdateRealtimeUiSafe(RealtimeSyncLog logEntry)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            if (this.InvokeRequired)
            {
                try
                {
                    this.Invoke(new Action<RealtimeSyncLog>(UpdateRealtimeUiSafe), logEntry);
                }
                catch (ObjectDisposedException)
                {
                    // Bỏ qua an toàn nếu Form đang đóng đúng lúc Invoke
                }
                return;
            }

            // Đoạn code dưới đây đã nằm hoàn toàn trên UI Thread -> Cập nhật Control an toàn
            lblLiveExchangeRate.Text = $"Tỷ giá USD/VND: {_usdRate:N0} VNĐ";
            lblLiveOrderCount.Text = $"Đơn hàng POS đã quét: {_totalPosOrders:N0}";

            _syncLogs.Insert(0, logEntry);
            if (_syncLogs.Count > 30)
            {
                _syncLogs.RemoveAt(_syncLogs.Count - 1);
            }

            // Đồng thời cập nhật lên StatusStrip của Form Cha MDI
            if (this.MdiParent is frmMain mainForm)
            {
                mainForm.UpdateRealtimeStatus($"Live POS: {_totalPosOrders:N0} đơn | USD: {_usdRate:N0} VNĐ ({logEntry.SyncTime})");
            }
        }

        private void btnToggleSync_Click(object sender, EventArgs e)
        {
            if (_syncCts != null && !_syncCts.IsCancellationRequested)
            {
                StopRealtimeSyncWorker();
                if (this.MdiParent is frmMain mainForm)
                {
                    mainForm.UpdateRealtimeStatus("Đồng bộ Live: Đã tạm dừng");
                }
            }
            else
            {
                StartRealtimeSyncWorker();
            }
        }

        private void frmAsyncReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopRealtimeSyncWorker();
        }
    }
}