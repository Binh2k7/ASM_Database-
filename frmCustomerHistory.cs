using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmCustomerHistory : Form
    {
        private readonly int _customerId;
        private readonly string _customerName;

        public frmCustomerHistory(int customerId, string customerName)
        {
            _customerId = customerId;
            _customerName = customerName ?? "";
            InitializeComponent();
            ApplyTheme();
            lblCustomer.Text = $"Customer: {_customerName}  (ID: {_customerId})";
            LoadHistory();
            LoadSummary();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvHistory);
            UITheme.StyleSecondaryButton(btnClose);
            UITheme.StyleSecondaryButton(btnRefresh);
            lblTitle.Font = UITheme.FontTitle;
            lblTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
            lblCustomer.ForeColor = UITheme.TextPrimary;
            lblSummary.ForeColor = UITheme.TextSecondary;
        }

        private void LoadHistory()
        {
            string sql = @"
                SELECT o.OrderID AS [Order #],
                       o.OrderDate AS [Date],
                       p.ProductName AS [Product],
                       od.Quantity AS [Qty],
                       od.UnitPrice AS [Unit Price],
                       od.Subtotal AS [Subtotal],
                       o.Status
                FROM Orders o
                INNER JOIN OrderDetails od ON o.OrderID = od.OrderID
                INNER JOIN Products p ON od.ProductID = p.ProductID
                WHERE o.CustomerID = @cid
                ORDER BY o.OrderDate DESC, o.OrderID DESC";
            dgvHistory.DataSource = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@cid", _customerId));
        }

        private void LoadSummary()
        {
            try
            {
                object orderCount = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Orders WHERE CustomerID = @cid",
                    new SqlParameter("@cid", _customerId));
                object totalSpent = DatabaseHelper.ExecuteScalar(
                    @"SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders
                      WHERE CustomerID = @cid AND Status = 'Completed'",
                    new SqlParameter("@cid", _customerId));
                object lastOrder = DatabaseHelper.ExecuteScalar(
                    "SELECT MAX(OrderDate) FROM Orders WHERE CustomerID = @cid",
                    new SqlParameter("@cid", _customerId));

                string last = lastOrder == null || lastOrder == DBNull.Value
                    ? "N/A"
                    : Convert.ToDateTime(lastOrder).ToString("dd/MM/yyyy HH:mm");

                lblSummary.Text = $"Orders: {orderCount}    |    Total spent (Completed): {Convert.ToDecimal(totalSpent):N0} ₫    |    Last order: {last}";
            }
            catch
            {
                lblSummary.Text = "";
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
            LoadSummary();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}
