namespace SupermarketMdiApp
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpAsyncReport;
        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.Label lblReportSummary;
        private System.Windows.Forms.DataGridView dgvRevenue;

        private System.Windows.Forms.GroupBox grpRealtimeSync;
        private System.Windows.Forms.Button btnToggleSync;
        private System.Windows.Forms.Label lblSyncStatus;
        private System.Windows.Forms.DataGridView dgvRealtimeOrders;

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
            this.dgvRevenue = new System.Windows.Forms.DataGridView();
            this.lblReportSummary = new System.Windows.Forms.Label();
            this.btnLoadReport = new System.Windows.Forms.Button();

            this.grpRealtimeSync = new System.Windows.Forms.GroupBox();
            this.dgvRealtimeOrders = new System.Windows.Forms.DataGridView();
            this.lblSyncStatus = new System.Windows.Forms.Label();
            this.btnToggleSync = new System.Windows.Forms.Button();

            this.grpAsyncReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).BeginInit();
            this.grpRealtimeSync.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealtimeOrders)).BeginInit();
            this.SuspendLayout();

            // 
            // grpAsyncReport (Nửa trên: Báo cáo bất đồng bộ Async/Await)
            // 
            this.grpAsyncReport.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAsyncReport.Controls.Add(this.dgvRevenue);
            this.grpAsyncReport.Controls.Add(this.lblReportSummary);
            this.grpAsyncReport.Controls.Add(this.btnLoadReport);
            this.grpAsyncReport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpAsyncReport.Location = new System.Drawing.Point(14, 12);
            this.grpAsyncReport.Name = "grpAsyncReport";
            this.grpAsyncReport.Size = new System.Drawing.Size(860, 260);
            this.grpAsyncReport.TabIndex = 0;
            this.grpAsyncReport.TabStop = false;
            this.grpAsyncReport.Text = "1. Báo cáo Tổng hợp Doanh thu (Async / Await - Không khóa giao diện)";

            this.btnLoadReport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoadReport.Location = new System.Drawing.Point(16, 28);
            this.btnLoadReport.Name = "btnLoadReport";
            this.btnLoadReport.Size = new System.Drawing.Size(210, 34);
            this.btnLoadReport.TabIndex = 0;
            this.btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
            this.btnLoadReport.UseVisualStyleBackColor = true;
            this.btnLoadReport.Click += new System.EventHandler(this.btnLoadReport_Click);

            this.lblReportSummary.AutoSize = true;
            this.lblReportSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReportSummary.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblReportSummary.Location = new System.Drawing.Point(242, 36);
            this.lblReportSummary.Name = "lblReportSummary";
            this.lblReportSummary.Size = new System.Drawing.Size(280, 17);
            this.lblReportSummary.Text = "Nhấn nút để tổng hợp dữ liệu doanh thu...";

            this.dgvRevenue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRevenue.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenue.Location = new System.Drawing.Point(16, 72);
            this.dgvRevenue.Name = "dgvRevenue";
            this.dgvRevenue.RowHeadersVisible = false;
            this.dgvRevenue.Size = new System.Drawing.Size(828, 174);
            this.dgvRevenue.TabIndex = 1;

            // 
            // grpRealtimeSync (Nửa dưới: Đồng bộ chạy ngầm Multi-Threading)
            // 
            this.grpRealtimeSync.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpRealtimeSync.Controls.Add(this.dgvRealtimeOrders);
            this.grpRealtimeSync.Controls.Add(this.lblSyncStatus);
            this.grpRealtimeSync.Controls.Add(this.btnToggleSync);
            this.grpRealtimeSync.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpRealtimeSync.Location = new System.Drawing.Point(14, 282);
            this.grpRealtimeSync.Name = "grpRealtimeSync";
            this.grpRealtimeSync.Size = new System.Drawing.Size(860, 270);
            this.grpRealtimeSync.TabIndex = 1;
            this.grpRealtimeSync.TabStop = false;
            this.grpRealtimeSync.Text = "2. Đồng bộ Đơn hàng & Tỷ giá Thời gian thực (Background Thread + InvokeRequired)";

            this.btnToggleSync.Location = new System.Drawing.Point(16, 28);
            this.btnToggleSync.Name = "btnToggleSync";
            this.btnToggleSync.Size = new System.Drawing.Size(210, 34);
            this.btnToggleSync.TabIndex = 0;
            this.btnToggleSync.Text = "Tạm dừng đồng bộ ngầm";
            this.btnToggleSync.UseVisualStyleBackColor = true;
            this.btnToggleSync.Click += new System.EventHandler(this.btnToggleSync_Click);

            this.lblSyncStatus.AutoSize = true;
            this.lblSyncStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblSyncStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblSyncStatus.Location = new System.Drawing.Point(242, 36);
            this.lblSyncStatus.Name = "lblSyncStatus";
            this.lblSyncStatus.Size = new System.Drawing.Size(300, 17);
            this.lblSyncStatus.Text = "Đang khởi tạo luồng đồng bộ thời gian thực...";

            this.dgvRealtimeOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRealtimeOrders.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvRealtimeOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRealtimeOrders.Location = new System.Drawing.Point(16, 72);
            this.dgvRealtimeOrders.Name = "dgvRealtimeOrders";
            this.dgvRealtimeOrders.RowHeadersVisible = false;
            this.dgvRealtimeOrders.Size = new System.Drawing.Size(828, 184);
            this.dgvRealtimeOrders.TabIndex = 1;

            // 
            // frmAsyncReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(888, 566);
            this.Controls.Add(this.grpRealtimeSync);
            this.Controls.Add(this.grpAsyncReport);
            this.Name = "frmAsyncReport";
            this.Text = "Báo cáo Thống kê & Đồng bộ Dữ liệu Bất đồng bộ";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAsyncReport_FormClosing);
            this.Load += new System.EventHandler(this.frmAsyncReport_Load);

            this.grpAsyncReport.ResumeLayout(false);
            this.grpAsyncReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).EndInit();
            this.grpRealtimeSync.ResumeLayout(false);
            this.grpRealtimeSync.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealtimeOrders)).EndInit();
            this.ResumeLayout(false);
        }
    }
}