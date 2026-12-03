namespace SupermarketMdiApp
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem;
        private System.Windows.Forms.ToolStripMenuItem mnuLogout;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;

        private System.Windows.Forms.ToolStripMenuItem mnuCatalog;
        private System.Windows.Forms.ToolStripMenuItem mnuProductCatalog;
        private System.Windows.Forms.ToolStripMenuItem mnuStockInOut;

        private System.Windows.Forms.ToolStripMenuItem mnuReport;
        private System.Windows.Forms.ToolStripMenuItem mnuAsyncReport;

        private System.Windows.Forms.ToolStripMenuItem mnuWindow;
        private System.Windows.Forms.ToolStripMenuItem mnuCascade;
        private System.Windows.Forms.ToolStripMenuItem mnuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem mnuTileVertical;

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblCurrentUser;
        private System.Windows.Forms.ToolStripStatusLabel lblSystemStatus;
        private System.Windows.Forms.ToolStripProgressBar prgMain;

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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuCatalog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProductCatalog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuStockInOut = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAsyncReport = new System.Windows.Forms.ToolStripMenuItem();

            this.mnuWindow = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTileVertical = new System.Windows.Forms.ToolStripMenuItem();

            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblCurrentUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSystemStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgMain = new System.Windows.Forms.ToolStripProgressBar();

            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuSystem,
                this.mnuCatalog,
                this.mnuReport,
                this.mnuWindow
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.MdiWindowListItem = this.mnuWindow;
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1100, 26);
            this.menuStrip1.TabIndex = 0;

            // Hệ thống
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuLogout,
                this.toolStripSeparator1,
                this.mnuExit
            });
            this.mnuSystem.Name = "mnuSystem";
            this.mnuSystem.Size = new System.Drawing.Size(76, 22);
            this.mnuSystem.Text = "&Hệ thống";

            this.mnuLogout.Name = "mnuLogout";
            this.mnuLogout.Size = new System.Drawing.Size(165, 22);
            this.mnuLogout.Text = "Đăng xuất / Đổi user...";
            this.mnuLogout.Click += new System.EventHandler(this.mnuLogout_Click);

            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(162, 6);

            this.mnuExit.Name = "mnuExit";
            this.mnuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.mnuExit.Size = new System.Drawing.Size(165, 22);
            this.mnuExit.Text = "Thoát";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);

            // Danh mục
            this.mnuCatalog.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuProductCatalog,
                this.mnuStockInOut
            });
            this.mnuCatalog.Name = "mnuCatalog";
            this.mnuCatalog.Size = new System.Drawing.Size(80, 22);
            this.mnuCatalog.Text = "&Danh mục";

            this.mnuProductCatalog.Name = "mnuProductCatalog";
            this.mnuProductCatalog.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.mnuProductCatalog.Size = new System.Drawing.Size(210, 22);
            this.mnuProductCatalog.Text = "Quản lý Sản phẩm";
            this.mnuProductCatalog.Click += new System.EventHandler(this.mnuProductCatalog_Click);

            this.mnuStockInOut.Name = "mnuStockInOut";
            this.mnuStockInOut.Size = new System.Drawing.Size(210, 22);
            this.mnuStockInOut.Text = "Quản lý Nhập xuất";
            this.mnuStockInOut.Click += new System.EventHandler(this.mnuStockInOut_Click);

            // Báo cáo
            this.mnuReport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuAsyncReport
            });
            this.mnuReport.Name = "mnuReport";
            this.mnuReport.Size = new System.Drawing.Size(68, 22);
            this.mnuReport.Text = "&Báo cáo";

            this.mnuAsyncReport.Name = "mnuAsyncReport";
            this.mnuAsyncReport.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.mnuAsyncReport.Size = new System.Drawing.Size(220, 22);
            this.mnuAsyncReport.Text = "Thống kê Doanh thu (Async)";
            this.mnuAsyncReport.Click += new System.EventHandler(this.mnuAsyncReport_Click);

            // Cửa sổ
            this.mnuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuCascade,
                this.mnuTileHorizontal,
                this.mnuTileVertical
            });
            this.mnuWindow.Name = "mnuWindow";
            this.mnuWindow.Size = new System.Drawing.Size(62, 22);
            this.mnuWindow.Text = "&Cửa sổ";

            this.mnuCascade.Name = "mnuCascade";
            this.mnuCascade.Size = new System.Drawing.Size(165, 22);
            this.mnuCascade.Text = "Cascade";
            this.mnuCascade.Click += new System.EventHandler(this.mnuCascade_Click);

            this.mnuTileHorizontal.Name = "mnuTileHorizontal";
            this.mnuTileHorizontal.Size = new System.Drawing.Size(165, 22);
            this.mnuTileHorizontal.Text = "Tile Horizontal";
            this.mnuTileHorizontal.Click += new System.EventHandler(this.mnuTileHorizontal_Click);

            this.mnuTileVertical.Name = "mnuTileVertical";
            this.mnuTileVertical.Size = new System.Drawing.Size(165, 22);
            this.mnuTileVertical.Text = "Tile Vertical";
            this.mnuTileVertical.Click += new System.EventHandler(this.mnuTileVertical_Click);

            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblCurrentUser,
                this.lblSystemStatus,
                this.prgMain
            });
            this.statusStrip1.Location = new System.Drawing.Point(0, 676);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1100, 24);
            this.statusStrip1.TabIndex = 1;

            this.lblCurrentUser.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblCurrentUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(160, 19);
            this.lblCurrentUser.Text = "Người dùng: Admin";

            this.lblSystemStatus.Name = "lblSystemStatus";
            this.lblSystemStatus.Size = new System.Drawing.Size(740, 19);
            this.lblSystemStatus.Spring = true;
            this.lblSystemStatus.Text = "Trạng thái: Sẵn sàng";
            this.lblSystemStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.prgMain.Name = "prgMain";
            this.prgMain.Size = new System.Drawing.Size(180, 18);
            this.prgMain.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.prgMain.Visible = false;

            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Siêu thị & Đồng bộ Dữ liệu (MDI)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}