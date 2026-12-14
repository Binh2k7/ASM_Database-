using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
        {
            InitializeComponent();
            ApplyTheme();
            btnAdd.Visible = btnUpdate.Visible = btnDelete.Visible = frmLogin.CurrentPosition == "Admin";
            LoadData();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvSuppliers);
            UITheme.StyleTextBox(txtSearch); UITheme.StyleTextBox(txtName); UITheme.StyleTextBox(txtPhone); UITheme.StyleTextBox(txtAddress);
            UITheme.StylePrimaryButton(btnAdd); UITheme.StyleSecondaryButton(btnUpdate);
            UITheme.StyleDangerButton(btnDelete); UITheme.StyleSecondaryButton(btnClear); UITheme.StyleSecondaryButton(btnSearch);
            lblTitle.Font = UITheme.FontTitle; lblTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
        }

        private void LoadData(string keyword = "")
        {
            string sql = @"SELECT SupplierID, SupplierName, Phone, Address FROM Suppliers 
                           WHERE @kw = '' OR SupplierName LIKE N'%' + @kw + N'%' ORDER BY SupplierName";
            dgvSuppliers.DataSource = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@kw", keyword));
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadData(txtSearch.Text.Trim());

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Please enter supplier name!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Suppliers (SupplierName, Phone, Address) VALUES (@name, @phone, @address)",
                    new SqlParameter("@name", txtName.Text.Trim()),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@address", txtAddress.Text.Trim()));
                MessageBox.Show("Supplier added successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["SupplierID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Suppliers SET SupplierName=@name, Phone=@phone, Address=@address WHERE SupplierID=@id",
                    new SqlParameter("@name", txtName.Text.Trim()),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@address", txtAddress.Text.Trim()),
                    new SqlParameter("@id", id));
                MessageBox.Show("Updated successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow == null) return;
            if (MessageBox.Show("Are you sure you want to delete this supplier?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = Convert.ToInt32(dgvSuppliers.CurrentRow.Cells["SupplierID"].Value);
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Suppliers WHERE SupplierID=@id", new SqlParameter("@id", id));
                MessageBox.Show("Deleted successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData(); ClearInputs();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message + "\n(Supplier may be used in purchase records)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSuppliers.Rows[e.RowIndex];
            txtName.Text = row.Cells["SupplierName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();
        private void ClearInputs() { txtName.Clear(); txtPhone.Clear(); txtAddress.Clear(); txtSearch.Clear(); }
    }
}
