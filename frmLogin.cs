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
                    string query = @"SELECT EmployeeID, EmployeeName, Position, PasswordHash, MustChangePassword, IsActive
                                     FROM Employees WHERE Username = @Username AND IsActive = 1";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or account is locked!", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            string hash = reader["PasswordHash"].ToString();
                            if (!(hash.StartsWith("DEMO_HASH_") && password == "123"))
                            {
                                MessageBox.Show("Incorrect password!", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            CurrentEmployeeID = Convert.ToInt32(reader["EmployeeID"]);
                            CurrentEmployeeName = reader["EmployeeName"].ToString();
                            CurrentPosition = reader["Position"].ToString();
                            CurrentUsername = username;
                            bool mustChange = Convert.ToBoolean(reader["MustChangePassword"]);
                            reader.Close();
                            if (mustChange)
                                MessageBox.Show("First login. Please change your password later!", "Notice",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
