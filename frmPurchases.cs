using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmPurchases : Form
    {
        public frmPurchases()
        {
            InitializeComponent();
            ApplyTheme();
            LoadSuppliers();
            LoadProducts();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleComboBox(cboSupplier); UITheme.StyleComboBox(cboProduct);
            UITheme.StyleNumericUpDown(numQuantity); UITheme.StyleNumericUpDown(numCost);
            UITheme.StylePrimaryButton(btnSave);
            lblTitle.Font = UITheme.FontTitle; lblTitle.ForeColor = UITheme.Primary;
            panelCard.BackColor = Color.White;
        }

        private void LoadSuppliers()
        {
            cboSupplier.DataSource = DatabaseHelper.ExecuteQuery("SELECT SupplierID, SupplierName FROM Suppliers");
            cboSupplier.DisplayMember = "SupplierName"; cboSupplier.ValueMember = "SupplierID";
        }

        private void LoadProducts()
        {
            cboProduct.DataSource = DatabaseHelper.ExecuteQuery("SELECT ProductID, ProductName FROM Products");
            cboProduct.DisplayMember = "ProductName"; cboProduct.ValueMember = "ProductID";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "EXEC usp_RecordPurchase @SupplierID, @EmployeeID, @ProductID, @Quantity, @UnitCost",
                    new SqlParameter("@SupplierID", cboSupplier.SelectedValue),
                    new SqlParameter("@EmployeeID", frmLogin.CurrentEmployeeID),
                    new SqlParameter("@ProductID", cboProduct.SelectedValue),
                    new SqlParameter("@Quantity", (int)numQuantity.Value),
                    new SqlParameter("@UnitCost", numCost.Value));
                MessageBox.Show("Purchase recorded successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
