using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmEmployees : Form
    {
        public frmEmployees()
        {
            InitializeComponent();
            // Only Admin may manage employees
            if (frmLogin.CurrentPosition != "Admin")
            {
                MessageBox.Show("Access Denied", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Load += (s, e) => Close();
                return;
            }
            ApplyTheme();
            LoadPositions();
            LoadData();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvEmployees);
            UITheme.StyleTextBox(txtSearch);
            UITheme.StyleTextBox(txtName);
            UITheme.StyleTextBox(txtPhone);
            UITheme.StyleTextBox(txtUsername);
            UITheme.StylePrimaryButton(btnAdd);
            UITheme.StyleSecondaryButton(btnUpdate);
            UITheme.StyleDangerButton(btnDelete);
            UITheme.StyleSecondaryButton(btnSearch);
            UITheme.StyleSecondaryButton(btnClear);
            UITheme.StyleSecondaryButton(btnResetPassword);
            lblTitle.Font = UITheme.FontTitle;
            lblTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
        }

        private void LoadPositions()
        {
            cboPosition.Items.Clear();
            cboPosition.Items.AddRange(new object[] { "Admin", "Sales", "Warehouse", "Manager" });
            if (cboPosition.Items.Count > 0) cboPosition.SelectedIndex = 1; // Sales default
        }

        private void LoadData(string keyword = "")
        {
            string sql = @"SELECT EmployeeID, EmployeeName, Phone, Position, Username,
                                  CASE WHEN IsActive = 1 THEN N'Active' ELSE N'Inactive' END AS Status,
                                  CASE WHEN MustChangePassword = 1 THEN N'Yes' ELSE N'No' END AS MustChangePwd
                           FROM Employees
                           WHERE @kw = '' OR EmployeeName LIKE N'%' + @kw + N'%' OR Username LIKE N'%' + @kw + N'%'
                           ORDER BY EmployeeID";
            dgvEmployees.DataSource = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@kw", keyword));
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadData(txtSearch.Text.Trim());

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter employee name!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter username!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboPosition.SelectedItem == null)
            {
                MessageBox.Show("Please select a position!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Default password – user must change on first login
                string defaultHash = PasswordHasher.Hash("ChangeMe@2026");
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO Employees (EmployeeName, Phone, Position, Username, PasswordHash, MustChangePassword, IsActive)
                      VALUES (@name, @phone, @pos, @user, @hash, 1, @active)",
                    new SqlParameter("@name", txtName.Text.Trim()),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@pos", cboPosition.SelectedItem.ToString()),
                    new SqlParameter("@user", txtUsername.Text.Trim()),
                    new SqlParameter("@hash", defaultHash),
                    new SqlParameter("@active", chkActive.Checked ? 1 : 0));
                MessageBox.Show("Employee added successfully!\nDefault password: ChangeMe@2026\n(User must change password on first login)",
                    "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvEmployees.CurrentRow.Cells["EmployeeID"].Value);

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || cboPosition.SelectedItem == null)
            {
                MessageBox.Show("Name, Username and Position are required!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cannot deactivate your own account via Update
            if (id == frmLogin.CurrentEmployeeID && !chkActive.Checked)
            {
                MessageBox.Show("You cannot deactivate your own account!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE Employees SET EmployeeName=@name, Phone=@phone, Position=@pos,
                           Username=@user, IsActive=@active WHERE EmployeeID=@id",
                    new SqlParameter("@name", txtName.Text.Trim()),
                    new SqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@pos", cboPosition.SelectedItem.ToString()),
                    new SqlParameter("@user", txtUsername.Text.Trim()),
                    new SqlParameter("@active", chkActive.Checked ? 1 : 0),
                    new SqlParameter("@id", id));
                MessageBox.Show("Updated successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvEmployees.CurrentRow.Cells["EmployeeID"].Value);

            // Prevent deleting yourself
            if (id == frmLogin.CurrentEmployeeID)
            {
                MessageBox.Show("You cannot delete your own account!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Deactivate this employee?\n(Soft-delete: sets IsActive = 0)", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                // Soft delete – safer because employee may be referenced by Orders/Purchases
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Employees SET IsActive = 0 WHERE EmployeeID = @id",
                    new SqlParameter("@id", id));
                MessageBox.Show("Employee deactivated.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Please select an employee first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dgvEmployees.CurrentRow.Cells["EmployeeID"].Value);
            string uname = dgvEmployees.CurrentRow.Cells["Username"].Value.ToString();

            if (MessageBox.Show($"Reset password for '{uname}' to ChangeMe@2026?\nUser must change it on next login.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                string hash = PasswordHasher.Hash("ChangeMe@2026");
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Employees SET PasswordHash=@hash, MustChangePassword=1 WHERE EmployeeID=@id",
                    new SqlParameter("@hash", hash),
                    new SqlParameter("@id", id));
                MessageBox.Show("Password reset successfully.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvEmployees.Rows[e.RowIndex];
            txtName.Text = row.Cells["EmployeeName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            string pos = row.Cells["Position"].Value.ToString();
            int idx = cboPosition.Items.IndexOf(pos);
            cboPosition.SelectedIndex = idx >= 0 ? idx : 0;
            chkActive.Checked = row.Cells["Status"].Value.ToString() == "Active";
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtUsername.Clear();
            txtSearch.Clear();
            chkActive.Checked = true;
            if (cboPosition.Items.Count > 1) cboPosition.SelectedIndex = 1;
        }
    }
}
