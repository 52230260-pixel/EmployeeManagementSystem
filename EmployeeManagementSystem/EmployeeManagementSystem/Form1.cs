using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_UserName.Text = "";
            txt_password.Text = "";
            txt_UserName.Focus();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {

            if (txt_UserName.Text == "" || txt_password.Text == "")
            {
                MessageBox.Show("Please put all info");
                return;
            }

            string connString =
                "Data Source=DESKTOP-41SNKIJ\\SQLEXPRESS;" +
                "Initial Catalog=EmployeeDB;" +
                "Integrated Security=True;" +
                "TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query =
                    "SELECT COUNT(*) FROM Admins WHERE Username = @u AND Password = @p";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", txt_UserName.Text);
                    cmd.Parameters.AddWithValue("@p", txt_password.Text);

                    try
                    {
                        conn.Open();
                        int result = (int)cmd.ExecuteScalar();

                        if (result == 1)
                        {
                            MessageBox.Show("Login successful!");
                            MessageBox.Show("Login successful!");
                            Form2 f = new Form2();
                            f.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
