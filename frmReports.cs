using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();
            ApplyTheme();
            // A granted Manager reads reports only: no employee profit, imports, yearly view or discounts
            if (frmLogin.CurrentPosition != "Admin")
            {
                btnProfitByEmployee.Visible = btnYearlyRevenue.Visible = btnImportByProduct.Visible = false;
                panelDiscount.Visible = false;
            }
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            LoadDiscounts();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvReport);
            UITheme.StyleDataGridView(dgvDiscounts);
            UITheme.StylePrimaryButton(btnDaily);
            UITheme.StylePrimaryButton(btnMonthly);
            UITheme.StylePrimaryButton(btnTop);
            UITheme.StylePrimaryButton(btnInventory);
            UITheme.StylePrimaryButton(btnProfit);
            UITheme.StylePrimaryButton(btnProfitByEmployee);
            UITheme.StylePrimaryButton(btnYearlyRevenue);
            UITheme.StylePrimaryButton(btnImportByProduct);
            UITheme.StyleSuccessButton(btnCreateDiscount);
            UITheme.StyleDangerButton(btnDeleteDiscount);
            UITheme.StyleSecondaryButton(btnRefreshDiscount);
            UITheme.StyleTextBox(txtDiscountCode);
            UITheme.StyleTextBox(txtDiscountDesc);
            UITheme.StyleComboBox(cboDiscountType);
            UITheme.StyleNumericUpDown(numDiscountValue);
            UITheme.StyleNumericUpDown(numMinOrder);
            UITheme.StyleNumericUpDown(numMaxUsage);
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = UITheme.Primary;
            lblDiscountTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblDiscountTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
            panelDiscount.BackColor = Color.White;
            panelReportButtons.BackColor = Color.FromArgb(255, 250, 245);
        }

        // ===== REVENUE REPORTS =====
        private void btnDaily_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT CAST(OrderDate AS DATE) AS [Sale Date],
                       COUNT(*) AS [Orders],
                       SUM(TotalAmount) AS [Revenue (VND)]
                FROM Orders
                WHERE Status = 'Completed'
                  AND CAST(OrderDate AS DATE) BETWEEN @from AND @to
                GROUP BY CAST(OrderDate AS DATE)
                ORDER BY [Sale Date]";
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@from", dtpFrom.Value.Date),
                new SqlParameter("@to", dtpTo.Value.Date));
            ShowSummary("Daily");
        }

        private void btnMonthly_Click(object sender, EventArgs e)
        {
            string sql = @"
                SELECT YEAR(OrderDate) AS [Year],
                       MONTH(OrderDate) AS [Month],
                       COUNT(*) AS [Orders],
                       SUM(TotalAmount) AS [Revenue (VND)]
                FROM Orders
                WHERE Status = 'Completed'
                  AND CAST(OrderDate AS DATE) BETWEEN @from AND @to
                GROUP BY YEAR(OrderDate), MONTH(OrderDate)
                ORDER BY [Year], [Month]";
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@from", dtpFrom.Value.Date),
                new SqlParameter("@to", dtpTo.Value.Date));
            ShowSummary("Monthly");
        }

        private void ShowSummary(string mode)
        {
            try
            {
                object total = DatabaseHelper.ExecuteScalar(
                    @"SELECT ISNULL(SUM(TotalAmount),0) FROM Orders
                      WHERE Status='Completed' AND CAST(OrderDate AS DATE) BETWEEN @from AND @to",
                    new SqlParameter("@from", dtpFrom.Value.Date),
                    new SqlParameter("@to", dtpTo.Value.Date));
                object orders = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM Orders
                      WHERE Status='Completed' AND CAST(OrderDate AS DATE) BETWEEN @from AND @to",
                    new SqlParameter("@from", dtpFrom.Value.Date),
                    new SqlParameter("@to", dtpTo.Value.Date));
                lblSummary.Text = $"{mode} summary ({dtpFrom.Value:yyyy-MM-dd} → {dtpTo.Value:yyyy-MM-dd}):  " +
                                  $"{orders} orders  |  Revenue: {Convert.ToDecimal(total):N0} VND";
            }
            catch { lblSummary.Text = ""; }
        }

        private void btnTop_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM vw_TopProducts ORDER BY TotalSold DESC");
            lblSummary.Text = "Top products by quantity sold";
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery("SELECT * FROM vw_InventoryReport");
            lblSummary.Text = "Inventory status";
        }

        private void btnProfit_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM vw_ProfitReport ORDER BY Profit DESC");
            lblSummary.Text = "Profit by product";
        }

        private void btnProfitByEmployee_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM vw_ProfitByEmployee ORDER BY Profit DESC");
            lblSummary.Text = "Profit by employee";
        }

        private void btnYearlyRevenue_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM vw_YearlyRevenue ORDER BY SaleYear DESC");
            lblSummary.Text = "Yearly revenue";
        }

        private void btnImportByProduct_Click(object sender, EventArgs e)
        {
            dgvReport.DataSource = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM vw_ImportByProduct ORDER BY TotalImported DESC");
            lblSummary.Text = "Import by product";
        }

        // ===== DISCOUNT CODES =====
        private void LoadDiscounts()
        {
            try
            {
                dgvDiscounts.DataSource = DatabaseHelper.ExecuteQuery(
                    @"SELECT DiscountID, Code, Description, DiscountType AS [Type],
                             DiscountValue AS [Value], MinOrderAmount AS [Min Order],
                             ValidFrom, ValidTo, MaxUsage, UsedCount, IsActive
                      FROM DiscountCodes ORDER BY DiscountID DESC");
            }
            catch (Exception ex)
            {
                // table may not exist yet
                lblSummary.Text = "Discount table not found. Run the updated ASM.sql first. " + ex.Message;
            }
        }

        private void btnCreateDiscount_Click(object sender, EventArgs e)
        {
            string code = txtDiscountCode.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(code))
            {
                MessageBox.Show("Please enter a discount code!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (numDiscountValue.Value <= 0)
            {
                MessageBox.Show("Discount value must be greater than 0!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboDiscountType.Text == "Percent" && numDiscountValue.Value > 100)
            {
                MessageBox.Show("Percent discount cannot exceed 100%!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpValidTo.Value.Date < dtpValidFrom.Value.Date)
            {
                MessageBox.Show("Valid To must be on or after Valid From!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object maxUsage = numMaxUsage.Value <= 0 ? (object)DBNull.Value : (int)numMaxUsage.Value;
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO DiscountCodes
                        (Code, Description, DiscountType, DiscountValue, MinOrderAmount, ValidFrom, ValidTo, MaxUsage, IsActive)
                      VALUES
                        (@code, @desc, @type, @val, @min, @from, @to, @max, 1)",
                    new SqlParameter("@code", code),
                    new SqlParameter("@desc", txtDiscountDesc.Text.Trim()),
                    new SqlParameter("@type", cboDiscountType.Text),
                    new SqlParameter("@val", numDiscountValue.Value),
                    new SqlParameter("@min", numMinOrder.Value),
                    new SqlParameter("@from", dtpValidFrom.Value.Date),
                    new SqlParameter("@to", dtpValidTo.Value.Date),
                    new SqlParameter("@max", maxUsage));

                MessageBox.Show("Discount code created: " + code, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearDiscountInputs();
                LoadDiscounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message + "\n(Make sure DiscountCodes table exists – run updated ASM.sql)",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteDiscount_Click(object sender, EventArgs e)
        {
            if (dgvDiscounts.CurrentRow == null) return;
            if (MessageBox.Show("Delete this discount code?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                int id = Convert.ToInt32(dgvDiscounts.CurrentRow.Cells["DiscountID"].Value);
                DatabaseHelper.ExecuteNonQuery("DELETE FROM DiscountCodes WHERE DiscountID=@id",
                    new SqlParameter("@id", id));
                LoadDiscounts();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnRefreshDiscount_Click(object sender, EventArgs e) => LoadDiscounts();

        private void ClearDiscountInputs()
        {
            txtDiscountCode.Clear();
            txtDiscountDesc.Clear();
            numDiscountValue.Value = 10;
            numMinOrder.Value = 0;
            numMaxUsage.Value = 0;
            cboDiscountType.SelectedIndex = 0;
            dtpValidFrom.Value = DateTime.Today;
            dtpValidTo.Value = DateTime.Today.AddMonths(3);
        }
    }
}
