using System;
using System.Drawing;
using System.Windows.Forms;

namespace SupermarketMdiApp
{
    public partial class frmMain : Form
    {
        private string _currentUsername = "Admin";

        public frmMain()
        {
            InitializeComponent();
        }

        // =========================================================================
        // SCENARIO A: HÀM GENERIC MỞ FORM CON MDI (TRÁNH MỞ TRÙNG LẶP)
        // =========================================================================
        private void OpenChildForm<T>() where T : Form, new()
        {
            // Duyệt qua tất cả các Form con đang mở bên trong vùng MDI
            foreach (Form child in this.MdiChildren)
            {
                if (child is T existingForm)
                {
                    // Nếu Form đang bị thu nhỏ xuống thanh đáy MDI thì khôi phục kích thước
                    if (existingForm.WindowState == FormWindowState.Minimized)
                    {
                        existingForm.WindowState = FormWindowState.Normal;
                    }

                    // Đưa Form đã tồn tại lên trên cùng và focus vào nó
                    existingForm.Activate();
                    return;
                }
            }

            // Nếu chưa tồn tại thì khởi tạo mới, gắn MdiParent và hiển thị
            T newForm = new T
            {
                MdiParent = this
            };
            newForm.Show();
        }

        // =========================================================================
        // HÀM PUBLIC AN TOÀN LUỒNG ĐỂ FORM CON BẬT/TẮT PROGRESSBAR CỦA FORM CHA
        // =========================================================================
        public void SetBusyState(bool isBusy, string message)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            // Nếu hàm này được gọi từ Thread phụ (Worker Thread), InvokeRequired sẽ là true.
            // Ta dùng this.Invoke để đẩy lệnh cập nhật giao diện về lại UI Thread chính.
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => SetBusyState(isBusy, message)));
                return;
            }

            lblSystemStatus.Text = "Trạng thái: " + message;
            prgMain.Visible = isBusy;
            prgMain.Style = isBusy ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
        }

        // =========================================================================
        // SỰ KIỆN MENU HỆ THỐNG, DANH MỤC, BÁO CÁO & SẮP XẾP CỬA SỔ
        // =========================================================================

        private void mnuProductCatalog_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmProductCatalog>();
        }

        private void mnuAsyncReport_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmAsyncReport>();
        }

        private void mnuStockInOut_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Phân hệ Quản lý Phiếu Nhập / Xuất kho đang sẵn sàng.\nVui lòng sử dụng menu Danh mục -> Quản lý Sản phẩm để cập nhật tồn kho trực tiếp.",
                "Thông báo phân hệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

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

        // Giả lập đăng xuất / chuyển đổi tài khoản đăng nhập
        private void mnuLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                $"Bạn muốn đăng xuất khỏi tài khoản \"{_currentUsername}\" và đóng các cửa sổ làm việc hiện tại?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            string newUser = PromptUsername(_currentUsername == "Admin" ? "ThuNgan_01" : "Admin");
            if (!string.IsNullOrWhiteSpace(newUser))
            {
                _currentUsername = newUser.Trim();
                lblCurrentUser.Text = $"Người dùng: {_currentUsername}";
                SetBusyState(false, $"Đã đăng nhập phiên mới ({_currentUsername})");
            }
        }

        // Hộp thoại nhập tên tài khoản mới gọn nhẹ tạo bằng code
        private string PromptUsername(string defaultName)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 360;
                prompt.Height = 165;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = "Đăng nhập hệ thống siêu thị";
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label { Left = 20, Top = 18, Width = 300, Text = "Nhập tên tài khoản đăng nhập mới:" };
                TextBox txt = new TextBox { Left = 20, Top = 45, Width = 300, Text = defaultName };
                Button btnOk = new Button { Text = "Đăng nhập", Left = 140, Width = 85, Top = 82, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Hủy", Left = 235, Width = 85, Top = 82, DialogResult = DialogResult.Cancel };

                prompt.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                return prompt.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát toàn bộ Hệ thống Quản lý Siêu thị không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}