using System;
using System.Linq;
using System.Windows.Forms;

namespace SupermarketMdiApp
{
    public partial class frmMain : Form
    {
        private bool _isLoggedIn = true;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Mở sẵn Form Báo cáo Thống kê & Đồng bộ khi khởi động để tiện quan sát
            OpenChildForm<frmAsyncReport>();
        }

        // Scenario A: Điều hướng MDI - Kiểm tra Form con đã mở chưa, nếu mở rồi thì Activate(), chưa thì Show()
        private T OpenChildForm<T>() where T : Form, new()
        {
            T existingForm = this.MdiChildren.OfType<T>().FirstOrDefault();
            if (existingForm != null)
            {
                if (existingForm.WindowState == FormWindowState.Minimized)
                {
                    existingForm.WindowState = FormWindowState.Normal;
                }
                existingForm.Activate();
                return existingForm;
            }

            T childForm = new T
            {
                MdiParent = this
            };
            childForm.Show();
            return childForm;
        }

        // Phương thức Thread-Safe cho phép các Form con bật/tắt ProgressBar dùng chung trên Form Cha
        public void SetTaskProgress(bool isRunning, string statusMessage)
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetTaskProgress(isRunning, statusMessage)));
                return;
            }

            prgMainTask.Visible = isRunning;
            lblSystemStatus.Text = $"Trạng thái: {statusMessage}";
        }

        // Phương thức Thread-Safe cập nhật thông tin đồng bộ thời gian thực lên StatusStrip của Form Cha
        public void UpdateRealtimeStatus(string realtimeText)
        {
            if (this.IsDisposed) return;

            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => UpdateRealtimeStatus(realtimeText)));
                return;
            }

            lblRealtimeSync.Text = realtimeText;
        }

        private void mnuProducts_Click(object sender, EventArgs e)
        {
            var form = OpenChildForm<frmProductCatalog>();
            form.SetOperationMode(false);
        }

        private void mnuStockInOut_Click(object sender, EventArgs e)
        {
            var form = OpenChildForm<frmProductCatalog>();
            form.SetOperationMode(true);
        }

        private void mnuRevenueReport_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmAsyncReport>();
        }

        // Sắp xếp cửa sổ MDI
        private void mnuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuTileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuTileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // Hệ thống: Đăng xuất / Đăng nhập lại
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            if (_isLoggedIn)
            {
                DialogResult confirm = MessageBox.Show(
                    "Bạn có muốn đăng xuất khỏi phiên làm việc hiện tại?\nTất cả cửa sổ con sẽ được đóng.",
                    "Xác nhận đăng xuất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    foreach (Form child in this.MdiChildren)
                    {
                        child.Close();
                    }

                    _isLoggedIn = false;
                    mnuCatalog.Enabled = false;
                    mnuReport.Enabled = false;
                    mnuWindow.Enabled = false;
                    mnuLogout.Text = "Đăng nhập lại (Admin)";
                    lblCurrentUser.Text = "Người dùng: (Chưa đăng nhập)";
                    lblSystemStatus.Text = "Trạng thái: Đã đăng xuất";
                    lblRealtimeSync.Text = "Đồng bộ Live: Tạm dừng";
                }
            }
            else
            {
                _isLoggedIn = true;
                mnuCatalog.Enabled = true;
                mnuReport.Enabled = true;
                mnuWindow.Enabled = true;
                mnuLogout.Text = "Đăng xuất";
                lblCurrentUser.Text = "Người dùng: Admin (Quản lý siêu thị)";
                lblSystemStatus.Text = "Trạng thái: Đã đăng nhập lại thành công";
                OpenChildForm<frmAsyncReport>();
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát Hệ thống Quản lý Siêu thị không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}