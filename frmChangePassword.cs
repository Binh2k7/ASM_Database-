using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    /// <summary>
    /// Forced change-password dialog for first login (MustChangePassword = 1).
    /// User cannot reach the main menu until a new password is accepted.
    /// </summary>
    public partial class frmChangePassword : Form
    {
        private readonly int _employeeId;
        private readonly string _username;
        private bool _changed;

        public bool PasswordChanged => _changed;

        public frmChangePassword(int employeeId, string username)
        {
            _employeeId = employeeId;
            _username = username;
            InitializeComponent();
            ApplyTheme();
            lblInfo.Text = "First login – you must change your password before continuing.\r\nUsername: " + username;
        }

        private void ApplyTheme()
        {
            this.BackColor = UITheme.BgMain;
            this.Font = UITheme.FontNormal;
            panelCard.BackColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = UITheme.Primary;
            lblInfo.ForeColor = UITheme.TextSecondary;
            UITheme.StylePrimaryButton(btnSave);
            UITheme.StyleSecondaryButton(btnCancel);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string oldPwd = txtOldPassword.Text;
            string newPwd = txtNewPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(oldPwd) || string.IsNullOrWhiteSpace(newPwd) || string.IsNullOrWhiteSpace(confirm))
            {
                MessageBox.Show("Please fill all password fields.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (newPwd.Length < 8)
            {
                MessageBox.Show("New password must be at least 8 characters.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (newPwd != confirm)
            {
                MessageBox.Show("New password and confirmation do not match.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (newPwd == oldPwd)
            {
                MessageBox.Show("New password must be different from the old password.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=MilkTeaStoreDB;Integrated Security=True;TrustServerCertificate=True";
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Verify current (old) password
                    string storedHash;
                    using (var cmd = new SqlCommand(
                        "SELECT PasswordHash FROM dbo.Employees WHERE EmployeeID = @id AND IsActive = 1", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _employeeId);
                        object o = cmd.ExecuteScalar();
                        if (o == null || o == DBNull.Value)
                        {
                            MessageBox.Show("Account not found or inactive.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        storedHash = o.ToString();
                    }

                    if (!PasswordHasher.Verify(oldPwd, storedHash))
                    {
                        MessageBox.Show("Old password is incorrect. Change rejected.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Hash new password and call usp_ChangePassword
                    string newHash = PasswordHasher.Hash(newPwd);
                    using (var cmd = new SqlCommand("EXEC dbo.usp_ChangePassword @EmployeeID, @NewHash", conn))
                    {
                        cmd.Parameters.AddWithValue("@EmployeeID", _employeeId);
                        cmd.Parameters.AddWithValue("@NewHash", newHash);
                        cmd.ExecuteNonQuery();
                    }
                }

                _changed = true;
                MessageBox.Show("Password changed successfully. You can now use the system.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing password:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Cancel = stay blocked; return to login
            _changed = false;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            char ch = chkShowPassword.Checked ? '\0' : '*';
            txtOldPassword.PasswordChar = ch;
            txtNewPassword.PasswordChar = ch;
            txtConfirm.PasswordChar = ch;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // If user closes window without changing, treat as Cancel
            if (!_changed && this.DialogResult != DialogResult.OK)
                this.DialogResult = DialogResult.Cancel;
            base.OnFormClosing(e);
        }
    }
}
