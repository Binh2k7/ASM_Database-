using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmOrders : Form
    {
        private int currentOrderId = 0;

        public frmOrders()
        {
            InitializeComponent();
            ApplyTheme();
            AddCancelButton();
            FormClosing += frmOrders_FormClosing;
            LoadCustomers();
            LoadProducts();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvDetails);
            UITheme.StyleComboBox(cboCustomer); UITheme.StyleComboBox(cboProduct); UITheme.StyleComboBox(cboPayMethod);
            UITheme.StyleNumericUpDown(numQuantity);
            UITheme.StylePrimaryButton(btnCreateOrder); UITheme.StyleSuccessButton(btnAddItem); UITheme.StylePrimaryButton(btnPay);
            lblTitle.Font = UITheme.FontTitle; lblTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
            lblOrderId.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOrderId.ForeColor = UITheme.Primary;
        }

        private void AddCancelButton()
        {
            var btnCancelOrder = new Button
            {
                Text = "Cancel Order",
                Location = new Point(430, 480),
                Size = new Size(115, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            UITheme.StyleDangerButton(btnCancelOrder);
            btnCancelOrder.Click += btnCancelOrder_Click;
            Controls.Add(btnCancelOrder);
            btnCancelOrder.BringToFront();
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (currentOrderId == 0) return;
            if (MessageBox.Show("Cancel this order and return the items to stock?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("EXEC usp_CancelOrder @OrderID",
                    new SqlParameter("@OrderID", currentOrderId));
                currentOrderId = 0; dgvDetails.DataSource = null;
                lblOrderId.Text = "Order ID: ---"; lblTotal.Text = "Total: 0 VND";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // An unpaid order holds stock, so it must be paid or cancelled before it is left
        private bool LeavePendingOrder()
        {
            if (currentOrderId == 0) return true;
            if (MessageBox.Show("Order #" + currentOrderId + " is not paid. Cancel it and return the items to stock?",
                    "Unpaid order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return false;
            try
            {
                DatabaseHelper.ExecuteNonQuery("EXEC usp_CancelOrder @OrderID",
                    new SqlParameter("@OrderID", currentOrderId));
                currentOrderId = 0; dgvDetails.DataSource = null;
                lblOrderId.Text = "Order ID: ---"; lblTotal.Text = "Total: 0 VND";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void frmOrders_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!LeavePendingOrder()) e.Cancel = true;
        }

        private void LoadCustomers()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT CustomerID, CustomerName FROM Customers");
            var row = dt.NewRow();
            row["CustomerID"] = DBNull.Value;
            row["CustomerName"] = "(Walk-in Customer)";
            dt.Rows.InsertAt(row, 0);
            cboCustomer.DataSource = dt;
            cboCustomer.DisplayMember = "CustomerName";
            cboCustomer.ValueMember = "CustomerID";
        }

        private void LoadProducts()
        {
            cboProduct.DataSource = DatabaseHelper.ExecuteQuery("SELECT ProductID, ProductName FROM Products WHERE Status = 1");
            cboProduct.DisplayMember = "ProductName";
            cboProduct.ValueMember = "ProductID";
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (!LeavePendingOrder()) return;
            try
            {
                var pOut = new SqlParameter("@OrderID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                object customerId = cboCustomer.SelectedValue ?? DBNull.Value;
                DatabaseHelper.ExecuteNonQuery(
                    "EXEC usp_CreateOrder @CustomerID, @EmployeeID, @OrderID OUTPUT",
                    new SqlParameter("@CustomerID", customerId),
                    new SqlParameter("@EmployeeID", frmLogin.CurrentEmployeeID),
                    pOut);
                currentOrderId = Convert.ToInt32(pOut.Value);
                lblOrderId.Text = "Order ID: #" + currentOrderId;
                MessageBox.Show("Order created successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (currentOrderId == 0) { MessageBox.Show("Please create an order first!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "EXEC usp_AddOrderDetail @OrderID, @ProductID, @Quantity",
                    new SqlParameter("@OrderID", currentOrderId),
                    new SqlParameter("@ProductID", cboProduct.SelectedValue),
                    new SqlParameter("@Quantity", (int)numQuantity.Value));
                LoadDetails();
                MessageBox.Show("Product added successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadDetails()
        {
            dgvDetails.DataSource = DatabaseHelper.ExecuteQuery(
                @"SELECT p.ProductName AS [Product], od.Quantity AS [Qty], od.UnitPrice AS [Unit Price], od.Subtotal AS [Subtotal]
                  FROM OrderDetails od JOIN Products p ON od.ProductID = p.ProductID WHERE od.OrderID = @id",
                new SqlParameter("@id", currentOrderId));
            object total = DatabaseHelper.ExecuteScalar("SELECT TotalAmount FROM Orders WHERE OrderID=@id", new SqlParameter("@id", currentOrderId));
            lblTotal.Text = "Total: " + (total != null ? Convert.ToDecimal(total).ToString("N0") + " VND" : "0 VND");
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (currentOrderId == 0) return;
            try
            {
                object total = DatabaseHelper.ExecuteScalar("SELECT TotalAmount FROM Orders WHERE OrderID=@id", new SqlParameter("@id", currentOrderId));
                DatabaseHelper.ExecuteNonQuery(
                    "EXEC usp_RecordPayment @OrderID, @Amount, @PaymentMethod",
                    new SqlParameter("@OrderID", currentOrderId),
                    new SqlParameter("@Amount", total),
                    new SqlParameter("@PaymentMethod", cboPayMethod.Text));
                MessageBox.Show("Payment successful!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                currentOrderId = 0; dgvDetails.DataSource = null;
                lblOrderId.Text = "Order ID: ---"; lblTotal.Text = "Total: 0 VND";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
