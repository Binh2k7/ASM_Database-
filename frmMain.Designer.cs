namespace ASM
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOrders = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPurchases = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSuppliers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEmployees = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.cardOrders = new System.Windows.Forms.Panel();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.lblOrdersValue = new System.Windows.Forms.Label();
            this.cardProducts = new System.Windows.Forms.Panel();
            this.lblProductsTitle = new System.Windows.Forms.Label();
            this.lblProductsValue = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.lblLowStockValue = new System.Windows.Forms.Label();
            this.cardMonthRev = new System.Windows.Forms.Panel();
            this.lblMonthRevTitle = new System.Windows.Forms.Label();
            this.lblMonthRevValue = new System.Windows.Forms.Label();
            this.cardCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.lblCustomersValue = new System.Windows.Forms.Label();
            this.cardPurchases = new System.Windows.Forms.Panel();
            this.lblPurchasesTitle = new System.Windows.Forms.Label();
            this.lblPurchasesValue = new System.Windows.Forms.Label();
            this.cardAvgOrder = new System.Windows.Forms.Panel();
            this.lblAvgOrderTitle = new System.Windows.Forms.Label();
            this.lblAvgOrderValue = new System.Windows.Forms.Label();
            this.btnQuickSale = new System.Windows.Forms.Button();
            this.btnNewProduct = new System.Windows.Forms.Button();
            this.btnQuickProducts = new System.Windows.Forms.Button();
            this.btnQuickReports = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSectionChart = new System.Windows.Forms.Label();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSectionRecent = new System.Windows.Forms.Label();
            this.dgvRecentOrders = new System.Windows.Forms.DataGridView();
            this.lblSectionTop = new System.Windows.Forms.Label();
            this.dgvTopProducts = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardProducts.SuspendLayout();
            this.cardLowStock.SuspendLayout();
            this.cardMonthRev.SuspendLayout();
            this.cardCustomers.SuspendLayout();
            this.cardPurchases.SuspendLayout();
            this.cardAvgOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopProducts)).BeginInit();
            this.SuspendLayout();
            // menu
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuOrders, this.menuProducts, this.menuCustomers, this.menuPurchases,
                this.menuSuppliers, this.menuReports, this.menuEmployees, this.menuLogout, this.menuExit});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;
            this.menuStrip1.Size = new System.Drawing.Size(1200, 32);
            this.menuProducts.ForeColor = System.Drawing.Color.White; this.menuProducts.Name = "menuProducts"; this.menuProducts.Text = "  🧋  Products";
            this.menuProducts.Click += new System.EventHandler(this.menuProducts_Click);
            this.menuCustomers.ForeColor = System.Drawing.Color.White; this.menuCustomers.Name = "menuCustomers"; this.menuCustomers.Text = "  👥  Customers";
            this.menuCustomers.Click += new System.EventHandler(this.menuCustomers_Click);
            this.menuOrders.ForeColor = System.Drawing.Color.White; this.menuOrders.Name = "menuOrders"; this.menuOrders.Text = "  🛒  Sales";
            this.menuOrders.Click += new System.EventHandler(this.menuOrders_Click);
            this.menuPurchases.ForeColor = System.Drawing.Color.White; this.menuPurchases.Name = "menuPurchases"; this.menuPurchases.Text = "  📥  Purchases";
            this.menuPurchases.Click += new System.EventHandler(this.menuPurchases_Click);
            this.menuSuppliers.ForeColor = System.Drawing.Color.White; this.menuSuppliers.Name = "menuSuppliers"; this.menuSuppliers.Text = "  🏭  Suppliers";
            this.menuSuppliers.Click += new System.EventHandler(this.menuSuppliers_Click);
            this.menuReports.ForeColor = System.Drawing.Color.White; this.menuReports.Name = "menuReports"; this.menuReports.Text = "  📊  Reports";
            this.menuReports.Click += new System.EventHandler(this.menuReports_Click);
            this.menuEmployees.ForeColor = System.Drawing.Color.White; this.menuEmployees.Name = "menuEmployees"; this.menuEmployees.Text = "  👤  Employees";
            this.menuEmployees.Click += new System.EventHandler(this.menuEmployees_Click);
            this.menuLogout.ForeColor = System.Drawing.Color.White; this.menuLogout.Name = "menuLogout";
            this.menuLogout.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right; this.menuLogout.Text = "  🚪  Logout";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);
            this.menuExit.ForeColor = System.Drawing.Color.White; this.menuExit.Name = "menuExit";
            this.menuExit.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right; this.menuExit.Text = "  ❌  Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // welcome
            this.lblWelcome.BackColor = System.Drawing.Color.White;
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcome.Location = new System.Drawing.Point(0, 32);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(1200, 40);
            this.lblWelcome.Text = "  Hello";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // === ROW 1 cards ===
            SetupCard(this.cardRevenue, this.lblRevenueTitle, this.lblRevenueValue, 20, 85, "💰 TODAY REVENUE", "0", System.Drawing.Color.FromArgb(194, 124, 91));
            SetupCard(this.cardOrders, this.lblOrdersTitle, this.lblOrdersValue, 310, 85, "🧾 TODAY ORDERS", "0", System.Drawing.Color.FromArgb(123, 160, 91));
            SetupCard(this.cardProducts, this.lblProductsTitle, this.lblProductsValue, 600, 85, "🧋 ACTIVE PRODUCTS", "0", System.Drawing.Color.FromArgb(90, 140, 180));
            SetupCard(this.cardLowStock, this.lblLowStockTitle, this.lblLowStockValue, 890, 85, "⚠️ LOW STOCK", "0", System.Drawing.Color.FromArgb(200, 140, 70));
            // === ROW 2 cards ===
            SetupCard(this.cardMonthRev, this.lblMonthRevTitle, this.lblMonthRevValue, 20, 200, "📅 MONTH REVENUE", "0", System.Drawing.Color.FromArgb(160, 100, 160));
            SetupCard(this.cardCustomers, this.lblCustomersTitle, this.lblCustomersValue, 310, 200, "👥 CUSTOMERS", "0", System.Drawing.Color.FromArgb(70, 150, 150));
            SetupCard(this.cardPurchases, this.lblPurchasesTitle, this.lblPurchasesValue, 600, 200, "📥 PURCHASES (30d)", "0", System.Drawing.Color.FromArgb(180, 120, 80));
            SetupCard(this.cardAvgOrder, this.lblAvgOrderTitle, this.lblAvgOrderValue, 890, 200, "💵 AVG ORDER VALUE", "0", System.Drawing.Color.FromArgb(100, 120, 180));
            // buttons
            this.btnQuickSale.Location = new System.Drawing.Point(20, 320); this.btnQuickSale.Name = "btnQuickSale"; this.btnQuickSale.Size = new System.Drawing.Size(130, 36);
            this.btnQuickSale.Text = "🛒  New Sale"; this.btnQuickSale.Click += new System.EventHandler(this.btnQuickSale_Click);
            this.btnNewProduct.Location = new System.Drawing.Point(160, 320); this.btnNewProduct.Name = "btnNewProduct"; this.btnNewProduct.Size = new System.Drawing.Size(140, 36);
            this.btnNewProduct.Text = "➕  New Product"; this.btnNewProduct.Click += new System.EventHandler(this.btnNewProduct_Click);
            this.btnQuickProducts.Location = new System.Drawing.Point(310, 320); this.btnQuickProducts.Name = "btnQuickProducts"; this.btnQuickProducts.Size = new System.Drawing.Size(130, 36);
            this.btnQuickProducts.Text = "🧋  Products"; this.btnQuickProducts.Click += new System.EventHandler(this.btnQuickProducts_Click);
            this.btnQuickReports.Location = new System.Drawing.Point(450, 320); this.btnQuickReports.Name = "btnQuickReports"; this.btnQuickReports.Size = new System.Drawing.Size(120, 36);
            this.btnQuickReports.Text = "📊  Reports"; this.btnQuickReports.Click += new System.EventHandler(this.btnQuickReports_Click);
            this.btnRefresh.Location = new System.Drawing.Point(580, 320); this.btnRefresh.Name = "btnRefresh"; this.btnRefresh.Size = new System.Drawing.Size(110, 36);
            this.btnRefresh.Text = "🔄  Refresh"; this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // chart
            this.lblSectionChart.AutoSize = true; this.lblSectionChart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSectionChart.Location = new System.Drawing.Point(20, 370); this.lblSectionChart.Name = "lblSectionChart"; this.lblSectionChart.Text = "📈  Revenue Chart";
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            this.chartRevenue.Location = new System.Drawing.Point(20, 400);
            this.chartRevenue.Name = "chartRevenue";
            series1.ChartArea = "ChartArea1"; series1.Name = "Series1";
            this.chartRevenue.Series.Add(series1);
            this.chartRevenue.Size = new System.Drawing.Size(560, 260);
            this.chartRevenue.TabIndex = 0;
            this.chartRevenue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left))));
            // recent
            this.lblSectionRecent.AutoSize = true; this.lblSectionRecent.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSectionRecent.Location = new System.Drawing.Point(600, 370); this.lblSectionRecent.Name = "lblSectionRecent"; this.lblSectionRecent.Text = "🧾  Recent Orders";
            this.dgvRecentOrders.AllowUserToAddRows = false;
            this.dgvRecentOrders.Location = new System.Drawing.Point(600, 400);
            this.dgvRecentOrders.Name = "dgvRecentOrders"; this.dgvRecentOrders.ReadOnly = true;
            this.dgvRecentOrders.Size = new System.Drawing.Size(560, 120);
            this.dgvRecentOrders.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            // top
            this.lblSectionTop.AutoSize = true; this.lblSectionTop.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSectionTop.Location = new System.Drawing.Point(600, 530); this.lblSectionTop.Name = "lblSectionTop"; this.lblSectionTop.Text = "🏆  Top Products";
            this.dgvTopProducts.AllowUserToAddRows = false;
            this.dgvTopProducts.Location = new System.Drawing.Point(600, 555);
            this.dgvTopProducts.Name = "dgvTopProducts"; this.dgvTopProducts.ReadOnly = true;
            this.dgvTopProducts.Size = new System.Drawing.Size(560, 105);
            this.dgvTopProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 248, 240);
            this.ClientSize = new System.Drawing.Size(1200, 680);
            this.Controls.Add(this.dgvTopProducts);
            this.Controls.Add(this.lblSectionTop);
            this.Controls.Add(this.dgvRecentOrders);
            this.Controls.Add(this.lblSectionRecent);
            this.Controls.Add(this.chartRevenue);
            this.Controls.Add(this.lblSectionChart);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnQuickReports);
            this.Controls.Add(this.btnQuickProducts);
            this.Controls.Add(this.btnNewProduct);
            this.Controls.Add(this.btnQuickSale);
            this.Controls.Add(this.cardAvgOrder);
            this.Controls.Add(this.cardPurchases);
            this.Controls.Add(this.cardCustomers);
            this.Controls.Add(this.cardMonthRev);
            this.Controls.Add(this.cardLowStock);
            this.Controls.Add(this.cardProducts);
            this.Controls.Add(this.cardOrders);
            this.Controls.Add(this.cardRevenue);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Milk Tea Store - Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.cardRevenue.ResumeLayout(false); this.cardRevenue.PerformLayout();
            this.cardOrders.ResumeLayout(false); this.cardOrders.PerformLayout();
            this.cardProducts.ResumeLayout(false); this.cardProducts.PerformLayout();
            this.cardLowStock.ResumeLayout(false); this.cardLowStock.PerformLayout();
            this.cardMonthRev.ResumeLayout(false); this.cardMonthRev.PerformLayout();
            this.cardCustomers.ResumeLayout(false); this.cardCustomers.PerformLayout();
            this.cardPurchases.ResumeLayout(false); this.cardPurchases.PerformLayout();
            this.cardAvgOrder.ResumeLayout(false); this.cardAvgOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupCard(System.Windows.Forms.Panel card, System.Windows.Forms.Label title, System.Windows.Forms.Label value,
            int x, int y, string titleText, string valueText, System.Drawing.Color valueColor)
        {
            card.Location = new System.Drawing.Point(x, y);
            card.Name = card.Name;
            card.Size = new System.Drawing.Size(270, 100);
            title.AutoSize = true;
            title.Font = new System.Drawing.Font("Segoe UI", 9F);
            title.ForeColor = System.Drawing.Color.FromArgb(120, 110, 100);
            title.Location = new System.Drawing.Point(18, 14);
            title.Text = titleText;
            value.AutoSize = true;
            value.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            value.ForeColor = valueColor;
            value.Location = new System.Drawing.Point(16, 42);
            value.Text = valueText;
            if (!card.Controls.Contains(title)) card.Controls.Add(title);
            if (!card.Controls.Contains(value)) card.Controls.Add(value);
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuProducts;
        private System.Windows.Forms.ToolStripMenuItem menuCustomers;
        private System.Windows.Forms.ToolStripMenuItem menuOrders;
        private System.Windows.Forms.ToolStripMenuItem menuPurchases;
        private System.Windows.Forms.ToolStripMenuItem menuSuppliers;
        private System.Windows.Forms.ToolStripMenuItem menuReports;
        private System.Windows.Forms.ToolStripMenuItem menuEmployees;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblOrdersValue;
        private System.Windows.Forms.Panel cardProducts;
        private System.Windows.Forms.Label lblProductsTitle;
        private System.Windows.Forms.Label lblProductsValue;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Panel cardMonthRev;
        private System.Windows.Forms.Label lblMonthRevTitle;
        private System.Windows.Forms.Label lblMonthRevValue;
        private System.Windows.Forms.Panel cardCustomers;
        private System.Windows.Forms.Label lblCustomersTitle;
        private System.Windows.Forms.Label lblCustomersValue;
        private System.Windows.Forms.Panel cardPurchases;
        private System.Windows.Forms.Label lblPurchasesTitle;
        private System.Windows.Forms.Label lblPurchasesValue;
        private System.Windows.Forms.Panel cardAvgOrder;
        private System.Windows.Forms.Label lblAvgOrderTitle;
        private System.Windows.Forms.Label lblAvgOrderValue;
        private System.Windows.Forms.Button btnQuickSale;
        private System.Windows.Forms.Button btnNewProduct;
        private System.Windows.Forms.Button btnQuickProducts;
        private System.Windows.Forms.Button btnQuickReports;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSectionChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.Label lblSectionRecent;
        private System.Windows.Forms.DataGridView dgvRecentOrders;
        private System.Windows.Forms.Label lblSectionTop;
        private System.Windows.Forms.DataGridView dgvTopProducts;
    }
}
