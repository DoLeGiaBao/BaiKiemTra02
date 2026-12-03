using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SupermarketMdiApp
{
    public partial class frmAsyncReport : Form
    {
        private readonly CultureInfo _viCulture = new CultureInfo("vi-VN");
        private BindingList<RealtimeOrderLog> _realtimeLogs;

        // Quản lý vòng đời của tiến trình chạy ngầm (Background Thread)
        private CancellationTokenSource _syncCts;
        private bool _isSyncRunning = false;
        private int _orderCounter = 1000;

        public frmAsyncReport()
        {
            InitializeComponent();
        }

        private void frmAsyncReport_Load(object sender, EventArgs e)
        {
            ConfigureRevenueGrid();
            ConfigureRealtimeGrid();

            // Tự động kích hoạt luồng đồng bộ thời gian thực ngay khi mở Form báo cáo
            StartBackgroundSync();
        }

        private void ConfigureRevenueGrid()
        {
            dgvRevenue.AutoGenerateColumns = false;
            dgvRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRevenue.ReadOnly = true;
            dgvRevenue.AllowUserToAddRows = false;
            dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ngành hàng",
                DataPropertyName = nameof(RevenueReportItem.CategoryName),
                FillWeight = 28
            });

            var colOrders = new DataGridViewTextBoxColumn
            {
                HeaderText = "Số đơn hàng",
                DataPropertyName = nameof(RevenueReportItem.TotalOrders),
                FillWeight = 16
            };
            colOrders.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRevenue.Columns.Add(colOrders);

            var colQty = new DataGridViewTextBoxColumn
            {
                HeaderText = "Sản lượng bán",
                DataPropertyName = nameof(RevenueReportItem.SoldQuantity),
                FillWeight = 16
            };
            colQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvRevenue.Columns.Add(colQty);

            var colRev = new DataGridViewTextBoxColumn
            {
                HeaderText = "Doanh thu",
                DataPropertyName = nameof(RevenueReportItem.Revenue),
                FillWeight = 20
            };
            colRev.DefaultCellStyle.Format = "C0";
            colRev.DefaultCellStyle.FormatProvider = _viCulture;
            colRev.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRevenue.Columns.Add(colRev);

            var colProfit = new DataGridViewTextBoxColumn
            {
                HeaderText = "Lợi nhuận gộp",
                DataPropertyName = nameof(RevenueReportItem.Profit),
                FillWeight = 20
            };
            colProfit.DefaultCellStyle.Format = "C0";
            colProfit.DefaultCellStyle.FormatProvider = _viCulture;
            colProfit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRevenue.Columns.Add(colProfit);
        }

        private void ConfigureRealtimeGrid()
        {
            dgvRealtimeOrders.AutoGenerateColumns = false;
            dgvRealtimeOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRealtimeOrders.ReadOnly = true;
            dgvRealtimeOrders.AllowUserToAddRows = false;
            dgvRealtimeOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvRealtimeOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Thời gian đồng bộ",
                DataPropertyName = nameof(RealtimeOrderLog.SyncTime),
                FillWeight = 18
            });

            dgvRealtimeOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Mã đơn POS",
                DataPropertyName = nameof(RealtimeOrderLog.OrderCode),
                FillWeight = 18
            });

            dgvRealtimeOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Khách hàng",
                DataPropertyName = nameof(RealtimeOrderLog.CustomerName),
                FillWeight = 28
            });

            var colAmount = new DataGridViewTextBoxColumn
            {
                HeaderText = "Giá trị đơn",
                DataPropertyName = nameof(RealtimeOrderLog.OrderAmount),
                FillWeight = 18
            };
            colAmount.DefaultCellStyle.Format = "C0";
            colAmount.DefaultCellStyle.FormatProvider = _viCulture;
            colAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRealtimeOrders.Columns.Add(colAmount);

            var colRate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Tỷ giá USD/VNĐ",
                DataPropertyName = nameof(RealtimeOrderLog.ExchangeRate),
                FillWeight = 18
            };
            colRate.DefaultCellStyle.Format = "N0";
            colRate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRealtimeOrders.Columns.Add(colRate);

            _realtimeLogs = new BindingList<RealtimeOrderLog>();
            dgvRealtimeOrders.DataSource = _realtimeLogs;
        }

        // =========================================================================
        // SCENARIO B: TẢI BÁO CÁO BẤT ĐỒNG BỘ VỚI ASYNC / AWAIT + TASK.RUN
        // =========================================================================
        // Tại sao dùng async/await và Task.Run?
        // - Trong WinForms, mọi thao tác vẽ giao diện và xử lý chuột/phím đều chạy trên một luồng duy nhất (UI Thread).
        // - Nếu chạy tác vụ tốn 4 giây trực tiếp trên UI Thread, cửa sổ sẽ bị treo cứng ("Not Responding").
        // - Dùng `await Task.Run(...)` đẩy công việc tính toán nặng sang ThreadPool; trong lúc chờ, UI Thread được
        //   giải phóng hoàn toàn nên người dùng vẫn kéo Form, mở Form con khác hoặc sắp xếp MDI bình thường.
        private async void btnLoadReport_Click(object sender, EventArgs e)
        {
            frmMain mainForm = this.MdiParent as frmMain;
            Stopwatch sw = Stopwatch.StartNew();

            btnLoadReport.Enabled = false;
            lblReportSummary.Text = "Đang truy vấn và tổng hợp dữ liệu (mất ~4 giây)...";
            mainForm?.SetBusyState(true, "Đang tải báo cáo doanh thu siêu thị...");

            try
            {
                // Đẩy tác vụ nặng sang luồng nền và chờ kết quả bất đồng bộ
                List<RevenueReportItem> reportData = await Task.Run(() => CalculateHeavyRevenueReport());

                sw.Stop();
                if (this.IsDisposed) return;

                dgvRevenue.DataSource = reportData;
                decimal totalRevenue = reportData.Sum(x => x.Revenue);
                lblReportSummary.Text = $"Tổng doanh thu: {totalRevenue.ToString("C0", _viCulture)}  |  Thời gian tải: {sw.Elapsed.TotalSeconds:F2} giây";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Khối finally đảm bảo luôn khôi phục trạng thái nút bấm và tắt ProgressBar của Form cha kể cả khi có lỗi
                if (!this.IsDisposed)
                {
                    btnLoadReport.Enabled = true;
                }
                mainForm?.SetBusyState(false, "Sẵn sàng");
            }
        }

        // Hàm giả lập truy vấn và tính toán nặng kéo dài 4 giây chạy trên Worker Thread
        private List<RevenueReportItem> CalculateHeavyRevenueReport()
        {
            // Giả lập độ trễ truy vấn cơ sở dữ liệu và tính toán tổng hợp 4 giây
            Thread.Sleep(4000);

            var rnd = new Random();
            string[] categories =
            {
                "Thực phẩm tươi sống",
                "Đồ uống & Sữa",
                "Bánh kẹo & Đồ khô",
                "Hóa mỹ phẩm",
                "Gia dụng"
            };

            var result = new List<RevenueReportItem>();
            foreach (string cat in categories)
            {
                int orders = rnd.Next(120, 480);
                int qty = orders * rnd.Next(2, 6);
                decimal revenue = orders * rnd.Next(180, 420) * 1000m;
                decimal profit = Math.Round(revenue * 0.22m, 0);

                result.Add(new RevenueReportItem
                {
                    CategoryName = cat,
                    TotalOrders = orders,
                    SoldQuantity = qty,
                    Revenue = revenue,
                    Profit = profit
                });
            }

            return result;
        }

        // =========================================================================
        // SCENARIO C: BACKGROUND THREAD & CẬP NHẬT UI AN TOÀN QUA INVOKEREQUIRED
        // =========================================================================

        private void btnToggleSync_Click(object sender, EventArgs e)
        {
            if (_isSyncRunning)
            {
                StopBackgroundSync();
                btnToggleSync.Text = "Tiếp tục đồng bộ ngầm";
                lblSyncStatus.Text = "Đã tạm dừng đồng bộ thời gian thực.";
            }
            else
            {
                StartBackgroundSync();
                btnToggleSync.Text = "Tạm dừng đồng bộ ngầm";
            }
        }

        private void StartBackgroundSync()
        {
            if (_isSyncRunning) return;

            _syncCts = new CancellationTokenSource();
            CancellationToken token = _syncCts.Token;
            _isSyncRunning = true;

            // Khởi chạy vòng lặp đồng bộ trên một Thread phụ từ ThreadPool
            Task.Run(() => SyncWorkerLoop(token), token);
        }

        private void StopBackgroundSync()
        {
            if (_syncCts != null)
            {
                _syncCts.Cancel();
                _syncCts.Dispose();
                _syncCts = null;
            }
            _isSyncRunning = false;
        }

        private async Task SyncWorkerLoop(CancellationToken token)
        {
            var rnd = new Random();
            string[] sampleCustomers =
            {
                "Nguyễn Văn An", "Trần Thị Bình", "Lê Hoàng Cường",
                "Phạm Minh Dung", "Hoàng Gia Huy", "Khách lẻ POS #02"
            };

            while (!token.IsCancellationRequested)
            {
                try
                {
                    // Chờ 2 giây cho mỗi chu kỳ đồng bộ (hỗ trợ hủy ngay lập tức nếu Form đóng)
                    await Task.Delay(2000, token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }

                if (token.IsCancellationRequested)
                    break;

                // Sinh dữ liệu đơn hàng mới & tỷ giá giả lập trên Thread phụ
                int nextOrderNum = Interlocked.Increment(ref _orderCounter);
                decimal usdRate = 25350m + rnd.Next(-45, 55);
                decimal orderTotal = rnd.Next(95, 1450) * 1000m;
                string customer = sampleCustomers[rnd.Next(sampleCustomers.Length)];
                string timeStr = DateTime.Now.ToString("HH:mm:ss");

                var newLog = new RealtimeOrderLog
                {
                    SyncTime = timeStr,
                    OrderCode = $"HD-{nextOrderNum}",
                    CustomerName = customer,
                    OrderAmount = orderTotal,
                    ExchangeRate = usdRate
                };

                // =========================================================================
                // CƠ CHẾ INVOKEREQUIRED & THIS.INVOKE:
                // - Control WinForms gắn chặt với UI Thread tạo ra nó. Truy cập trực tiếp
                //   Label hay DataGridView từ Thread phụ sẽ gây lỗi Cross-thread operation.
                // - Ta kiểm tra `!IsDisposed && IsHandleCreated` để tránh lỗi khi Form đang đóng,
                //   sau đó kiểm tra `this.InvokeRequired` và gọi `this.Invoke(new Action(...))`
                //   để marshalling (chuyển) đoạn code cập nhật UI về đúng luồng chính thực thi.
                // =========================================================================
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    try
                    {
                        if (this.InvokeRequired)
                        {
                            this.Invoke(new Action(() => AppendRealtimeOrderToUI(newLog)));
                        }
                        else
                        {
                            AppendRealtimeOrderToUI(newLog);
                        }
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                    catch (InvalidOperationException)
                    {
                        break;
                    }
                }
            }
        }

        // Hàm này luôn được đảm bảo chạy trên UI Thread chính
        private void AppendRealtimeOrderToUI(RealtimeOrderLog log)
        {
            if (this.IsDisposed) return;

            lblSyncStatus.Text = $"Đồng bộ lúc {log.SyncTime} | Đơn mới: {log.OrderCode} ({log.OrderAmount.ToString("C0", _viCulture)}) | Tỷ giá USD: {log.ExchangeRate:N0} VNĐ";

            // Chèn đơn mới nhất lên đầu danh sách
            _realtimeLogs.Insert(0, log);

            // Giới hạn tối đa 50 dòng log gần nhất để giữ lưới nhẹ
            if (_realtimeLogs.Count > 50)
            {
                _realtimeLogs.RemoveAt(_realtimeLogs.Count - 1);
            }
        }

        // Khi đóng Form con báo cáo -> hủy CancellationTokenSource để dừng sạch luồng ngầm
        private void frmAsyncReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopBackgroundSync();
        }
    }
}