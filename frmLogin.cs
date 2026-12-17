using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmLogin : Form
    {
        public static int CurrentEmployeeID;
        public static string CurrentEmployeeName;
        public static string CurrentPosition;
        public static bool CurrentCanViewReports;
        public static string CurrentUsername;

        public frmLogin()
        {
            InitializeComponent();
            ApplyTheme();
            // Ensure textboxes are on top of labels
            txtUsername.BringToFront();
            txtPassword.BringToFront();
            btnLogin.BringToFront();
            btnExit.BringToFront();
        }

        private void ApplyTheme()
        {
            this.BackColor = UITheme.BgMain;
            this.Font = UITheme.FontNormal;
            panelCard.BackColor = Color.White;

            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = UITheme.Primary;
            lblTitle.BackColor = Color.White;

            lblSubtitle.Font = UITheme.FontSmall;
            lblSubtitle.ForeColor = UITheme.TextSecondary;
            lblSubtitle.BackColor = Color.White;

            lblUsername.ForeColor = UITheme.TextSecondary;
            lblUsername.BackColor = Color.White;
            lblPassword.ForeColor = UITheme.TextSecondary;
            lblPassword.BackColor = Color.White;

            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.BackColor = Color.White;
            txtUsername.ForeColor = UITheme.TextPrimary;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BackColor = Color.White;
            txtPassword.ForeColor = UITheme.TextPrimary;

            UITheme.StylePrimaryButton(btnLogin);
            UITheme.StyleSecondaryButton(btnExit);
            btnLogin.Height = 44;
            btnExit.Height = 44;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Username and Password!", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=MilkTeaStoreDB;Integrated Security=True;TrustServerCertificate=True";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"SELECT EmployeeID, EmployeeName, Position, PasswordHash, MustChangePassword, IsActive, CanViewReports
                                     FROM Employees WHERE Username = @Username AND IsActive = 1";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Same message for unknown user, locked account and wrong password
                            bool valid = reader.Read()
                                         && PasswordHasher.Verify(password, reader["PasswordHash"].ToString());
                            if (!valid)
                            {
                                MessageBox.Show("Invalid username or password.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            CurrentEmployeeID = Convert.ToInt32(reader["EmployeeID"]);
                            CurrentEmployeeName = reader["EmployeeName"].ToString();
                            CurrentPosition = reader["Position"].ToString();
                            CurrentCanViewReports = Convert.ToBoolean(reader["CanViewReports"]);
                            CurrentUsername = username;
                            bool mustChange = Convert.ToBoolean(reader["MustChangePassword"]);
                            reader.Close();

                            // Assessor requirement (M2 / VII.2): first login MUST change password
                            // before the user can enter the main menu. Cancel returns to login.
                            if (mustChange)
                            {
                                using (var changeForm = new frmChangePassword(CurrentEmployeeID, username))
                                {
                                    if (changeForm.ShowDialog(this) != DialogResult.OK || !changeForm.PasswordChanged)
                                    {
                                        MessageBox.Show(
                                            "You must change your password on first login before using the system.",
                                            "Password change required",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        txtPassword.Clear();
                                        return; // stay on login – do NOT open frmMain
                                    }
                                }
                            }

                            this.Hide();
                            new frmMain().Show();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

    }
}
