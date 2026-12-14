using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ASM
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            ApplyTheme();
            SetupByRole();
            LoadDashboard();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            this.BackColor = UITheme.BgMain;
            menuStrip1.BackColor = UITheme.Primary;
            menuStrip1.ForeColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new MilkTeaColorTable());
            lblWelcome.BackColor = Color.White;
            lblWelcome.ForeColor = UITheme.TextPrimary;
            lblWelcome.Font = new Font("Segoe UI", 11F);

            StyleCard(cardRevenue, Color.FromArgb(194, 124, 91));
            StyleCard(cardOrders, Color.FromArgb(123, 160, 91));
            StyleCard(cardProducts, Color.FromArgb(90, 140, 180));
            StyleCard(cardLowStock, Color.FromArgb(200, 140, 70));
            StyleCard(cardMonthRev, Color.FromArgb(160, 100, 160));
            StyleCard(cardCustomers, Color.FromArgb(70, 150, 150));
            StyleCard(cardPurchases, Color.FromArgb(180, 120, 80));
            StyleCard(cardAvgOrder, Color.FromArgb(100, 120, 180));

            UITheme.StyleDataGridView(dgvRecentOrders);
            UITheme.StyleDataGridView(dgvTopProducts);
            UITheme.StylePrimaryButton(btnQuickSale);
            UITheme.StyleSuccessButton(btnNewProduct);
            UITheme.StyleSecondaryButton(btnQuickProducts);
            UITheme.StyleSecondaryButton(btnQuickReports);
            UITheme.StyleSecondaryButton(btnRefresh);

            lblSectionRecent.ForeColor = UITheme.Primary;
            lblSectionTop.ForeColor = UITheme.Primary;
            lblSectionChart.ForeColor = UITheme.Primary;
            lblSectionRecent.Font = UITheme.FontHeader;
            lblSectionTop.Font = UITheme.FontHeader;
            lblSectionChart.Font = UITheme.FontHeader;

            SetupChartStyle();
        }

        private void StyleCard(Panel card, Color accent)
        {
            card.BackColor = Color.White;
            card.Paint += (s, e) =>
            {
                using (var b = new SolidBrush(accent))
                    e.Graphics.FillRectangle(b, 0, 0, 6, card.Height);
            };
        }

        private void SetupChartStyle()
        {
            chartRevenue.BackColor = Color.White;
            chartRevenue.ChartAreas.Clear();
            var area = new ChartArea("Main");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(230, 220, 210);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 220, 210);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8F);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F);
            area.AxisY.LabelStyle.Format = "N0";
            chartRevenue.ChartAreas.Add(area);
            chartRevenue.Series.Clear();
            chartRevenue.Titles.Clear();
            var title = new Title("Revenue (last 14 days)");
            title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(194, 124, 91);
            chartRevenue.Titles.Add(title);
            chartRevenue.Legends.Clear();
        }

        private void SetupByRole()
        {
            lblWelcome.Text = $"  Hello: {frmLogin.CurrentEmployeeName}    |    Role: {frmLogin.CurrentPosition}    |    {DateTime.Now:dddd, dd MMM yyyy}";
            menuProducts.Visible = false;
            menuCustomers.Visible = false;
            menuOrders.Visible = false;
            menuPurchases.Visible = false;
            menuSuppliers.Visible = false;
            menuReports.Visible = false;
            menuEmployees.Visible = false;
            btnQuickSale.Visible = false;
            btnNewProduct.Visible = false;
            btnQuickProducts.Visible = false;
            btnQuickReports.Visible = false;

            switch (frmLogin.CurrentPosition)
            {
                case "Admin":
                    menuProducts.Visible = true; menuCustomers.Visible = true;
                    menuOrders.Visible = true; menuPurchases.Visible = true;
                    menuSuppliers.Visible = true; menuReports.Visible = true;
                    menuEmployees.Visible = true;
                    btnQuickSale.Visible = true; btnNewProduct.Visible = true;
                    btnQuickProducts.Visible = true; btnQuickReports.Visible = true;
                    break;
                case "Sales":
                    menuProducts.Visible = true; menuCustomers.Visible = true; menuOrders.Visible = true;
                    btnQuickSale.Visible = true; btnQuickProducts.Visible = true;
                    break;
                case "Warehouse":
                    menuProducts.Visible = true; menuPurchases.Visible = true; menuSuppliers.Visible = true;
                    btnQuickProducts.Visible = true;
                    break;
                case "Manager":
                    // UR10: reports only when Admin has granted them
                    menuReports.Visible = frmLogin.CurrentCanViewReports;
                    btnQuickReports.Visible = frmLogin.CurrentCanViewReports;
                    menuProducts.Visible = true;
                    btnQuickProducts.Visible = true;
                    break;
            }
        }

        private void LoadDashboard()
        {
            try
            {
                object rev = DatabaseHelper.ExecuteScalar(
                    @"SELECT ISNULL(SUM(TotalAmount),0) FROM Orders
                      WHERE Status='Completed' AND CAST(OrderDate AS DATE)=CAST(GETDATE() AS DATE)");
                lblRevenueValue.Text = Convert.ToDecimal(rev).ToString("N0") + " ₫";

                object ord = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Orders
                      WHERE Status='Completed' AND CAST(OrderDate AS DATE)=CAST(GETDATE() AS DATE)");
                lblOrdersValue.Text = ord.ToString();

                object prod = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Products WHERE Status=1");
                lblProductsValue.Text = prod.ToString();

                object low = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Products WHERE StockQuantity <= 20 AND Status=1");
                lblLowStockValue.Text = low.ToString();

                // Row 2 stats
                object monthRev = DatabaseHelper.ExecuteScalar(
                    @"SELECT ISNULL(SUM(TotalAmount),0) FROM Orders
                      WHERE Status='Completed'
                        AND YEAR(OrderDate)=YEAR(GETDATE()) AND MONTH(OrderDate)=MONTH(GETDATE())");
                lblMonthRevValue.Text = Convert.ToDecimal(monthRev).ToString("N0") + " ₫";

                object cust = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Customers");
                lblCustomersValue.Text = cust.ToString();

                object purch = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Purchases
                      WHERE CAST(PurchaseDate AS DATE) >= DATEADD(day,-30,CAST(GETDATE() AS DATE))");
                lblPurchasesValue.Text = purch.ToString();

                object avg = DatabaseHelper.ExecuteScalar(
                    @"SELECT ISNULL(AVG(TotalAmount),0) FROM Orders WHERE Status='Completed'");
                lblAvgOrderValue.Text = Convert.ToDecimal(avg).ToString("N0") + " ₫";

                dgvRecentOrders.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT TOP 8 o.OrderID AS [Order #], 
                             ISNULL(c.CustomerName, N'Walk-in') AS [Customer],
                             o.OrderDate AS [Date],
                             o.TotalAmount AS [Total],
                             o.Status
                      FROM Orders o
                      LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
                      ORDER BY o.OrderDate DESC");

                dgvTopProducts.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT TOP 5 p.ProductName AS [Product],
                             SUM(od.Quantity) AS [Sold],
                             SUM(od.Subtotal) AS [Sales]
                      FROM OrderDetails od
                      INNER JOIN Orders o ON od.OrderID = o.OrderID
                      INNER JOIN Products p ON od.ProductID = p.ProductID
                      WHERE o.Status = 'Completed'
                      GROUP BY p.ProductName
                      ORDER BY SUM(od.Quantity) DESC");

                LoadRevenueChart();
            }
            catch (Exception ex)
            {
                lblRevenueValue.Text = "—";
                lblOrdersValue.Text = "—";
                lblProductsValue.Text = "—";
                lblLowStockValue.Text = "—";
                lblMonthRevValue.Text = "—";
                lblCustomersValue.Text = "—";
                lblPurchasesValue.Text = "—";
                lblAvgOrderValue.Text = "—";
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void LoadRevenueChart()
        {
            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    @"SELECT CAST(OrderDate AS DATE) AS SaleDate, SUM(TotalAmount) AS Revenue
                      FROM Orders
                      WHERE Status='Completed'
                        AND OrderDate >= DATEADD(day, -13, CAST(GETDATE() AS DATE))
                      GROUP BY CAST(OrderDate AS DATE)
                      ORDER BY SaleDate");

                chartRevenue.Series.Clear();
                var series = new Series("Revenue");
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.FromArgb(194, 124, 91);
                series.BorderWidth = 0;
                series.IsValueShownAsLabel = false;

                // fill 14 days so empty days show 0
                var map = new System.Collections.Generic.Dictionary<DateTime, decimal>();
                foreach (DataRow row in dt.Rows)
                    map[Convert.ToDateTime(row["SaleDate"]).Date] = Convert.ToDecimal(row["Revenue"]);

                for (int i = 13; i >= 0; i--)
                {
                    var d = DateTime.Today.AddDays(-i);
                    decimal v = map.ContainsKey(d) ? map[d] : 0;
                    series.Points.AddXY(d.ToString("MM/dd"), v);
                }

                chartRevenue.Series.Add(series);
                if (chartRevenue.ChartAreas.Count > 0)
                    chartRevenue.ChartAreas[0].RecalculateAxesScale();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Chart: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadDashboard();
        private void btnQuickSale_Click(object sender, EventArgs e) { new frmOrders().ShowDialog(); LoadDashboard(); }
        private void btnNewProduct_Click(object sender, EventArgs e) { new frmProducts().ShowDialog(); LoadDashboard(); }
        private void btnQuickProducts_Click(object sender, EventArgs e) { new frmProducts().ShowDialog(); LoadDashboard(); }
        private void btnQuickReports_Click(object sender, EventArgs e) { new frmReports().ShowDialog(); LoadDashboard(); }

        private void menuProducts_Click(object sender, EventArgs e) { new frmProducts().ShowDialog(); LoadDashboard(); }
        private void menuCustomers_Click(object sender, EventArgs e) => new frmCustomers().ShowDialog();
        private void menuOrders_Click(object sender, EventArgs e) { new frmOrders().ShowDialog(); LoadDashboard(); }
        private void menuPurchases_Click(object sender, EventArgs e) { new frmPurchases().ShowDialog(); LoadDashboard(); }
        private void menuSuppliers_Click(object sender, EventArgs e) => new frmSuppliers().ShowDialog();
        private void menuReports_Click(object sender, EventArgs e) { new frmReports().ShowDialog(); LoadDashboard(); }
        private void menuEmployees_Click(object sender, EventArgs e) => new frmEmployees().ShowDialog();
        private void menuLogout_Click(object sender, EventArgs e) { this.Hide(); new frmLogin().Show(); }
        private void menuExit_Click(object sender, EventArgs e) => Application.Exit();
    }

    public class MilkTeaColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(160, 95, 65);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(160, 95, 65);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(160, 95, 65);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(140, 80, 55);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(140, 80, 55);
        public override Color MenuItemBorder => Color.FromArgb(194, 124, 91);
        public override Color MenuStripGradientBegin => Color.FromArgb(194, 124, 91);
        public override Color MenuStripGradientEnd => Color.FromArgb(194, 124, 91);
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color ImageMarginGradientBegin => Color.White;
        public override Color ImageMarginGradientMiddle => Color.White;
        public override Color ImageMarginGradientEnd => Color.White;
    }
}
