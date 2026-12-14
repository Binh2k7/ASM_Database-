using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmCustomers : Form
    {
        public frmCustomers()
        {
            InitializeComponent();
            ApplyTheme();
            btnDelete.Visible = frmLogin.CurrentPosition == "Admin";
            LoadData();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvCustomers);
            UITheme.StyleTextBox(txtSearch); UITheme.StyleTextBox(txtName);
            UITheme.StyleTextBox(txtPhone); UITheme.StyleTextBox(txtAddress); UITheme.StyleTextBox(txtEmail);
            UITheme.StylePrimaryButton(btnAdd); UITheme.StyleSecondaryButton(btnUpdate);
            UITheme.StyleDangerButton(btnDelete); UITheme.StyleSecondaryButton(btnSearch);
            UITheme.StyleSecondaryButton(btnHistory);
            lblTitle.Font = UITheme.FontTitle; lblTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
        }

        private void LoadData(string keyword = "")
        {
            string sql = @"SELECT CustomerID, CustomerName, Phone, Address, Email FROM Customers 
                           WHERE @kw = '' OR CustomerName LIKE N'%' + @kw + N'%'";
            dgvCustomers.DataSource = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@kw", keyword));
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadData(txtSearch.Text.Trim());

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Please enter customer name!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO Customers(CustomerName,Phone,Address,Email) VALUES(@n,@p,@a,@e)",
                    new SqlParameter("@n", txtName.Text.Trim()),
                    new SqlParameter("@p", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@a", txtAddress.Text.Trim()),
                    new SqlParameter("@e", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()));
                MessageBox.Show("Added successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData();
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            try {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Customers SET CustomerName=@n, Phone=@p, Address=@a, Email=@e WHERE CustomerID=@id",
                    new SqlParameter("@n", txtName.Text.Trim()),
                    new SqlParameter("@p", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@a", txtAddress.Text.Trim()),
                    new SqlParameter("@e", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@id", id));
                MessageBox.Show("Updated successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadData();
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try {
                int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Customers WHERE CustomerID=@id", new SqlParameter("@id", id));
                LoadData();
            } catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvCustomers.Rows[e.RowIndex];
            txtName.Text = r.Cells["CustomerName"].Value.ToString();
            txtPhone.Text = r.Cells["Phone"].Value?.ToString() ?? "";
            txtAddress.Text = r.Cells["Address"].Value?.ToString() ?? "";
            txtEmail.Text = r.Cells["Email"].Value?.ToString() ?? "";
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null)
            {
                MessageBox.Show("Please select a customer first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value);
            string name = dgvCustomers.CurrentRow.Cells["CustomerName"].Value.ToString();
            using (var frm = new frmCustomerHistory(id, name))
            {
                frm.ShowDialog(this);
            }
        }
    }
}
