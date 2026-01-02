using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Form3 : Form
    {
        string connString = "Data Source=DESKTOP-41SNKIJ\\SQLEXPRESS; Initial Catalog=EmployeeDB; Integrated Security=True; TrustServerCertificate=True";
        public Form3()
        {
            InitializeComponent();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();
            this.Hide();
        }

        private void btn_showpresent_Click(object sender, EventArgs e)
        {
            lb_present.Items.Clear();

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                string query =
                    "SELECT E.FirstName, E.LastName, A.Date " +
                    "FROM Employees E " +
                    "JOIN Attendance A ON E.EmployeeID = A.EmployeeID " +
                    "WHERE A.Status = 'Present' " +
                    "AND CAST(A.Date AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string fullName =
                        reader["FirstName"].ToString() + " " +
                        reader["LastName"].ToString();

                    DateTime attendanceDate =
                        Convert.ToDateTime(reader["Date"]);

                    // Format date (choose what you like)
                    string formattedDate = attendanceDate.ToString("yyyy-MM-dd");

                    lb_present.Items.Add(
                        $"{fullName}  |  {formattedDate}"
                    );
                }

                reader.Close();
            }

            if (lb_present.Items.Count == 0)
            {
                MessageBox.Show("No present employees found for today.");
            }
        }

        private void btn_showabsent_Click(object sender, EventArgs e)
        {
            lb_absent.Items.Clear();

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                string query =
                    "SELECT E.FirstName, E.LastName, A.Date " +
                    "FROM Employees E " +
                    "JOIN Attendance A ON E.EmployeeID = A.EmployeeID " +
                    "WHERE A.Status = 'Absent' " +
                    "AND CAST(A.Date AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string fullName =
                        reader["FirstName"].ToString() + " " +
                        reader["LastName"].ToString();

                    DateTime attendanceDate =
                        Convert.ToDateTime(reader["Date"]);

                    // Format date (choose what you like)
                    string formattedDate = attendanceDate.ToString("yyyy-MM-dd");

                    lb_absent.Items.Add(
                        $"{fullName}  |  {formattedDate}"
                    );
                }

                reader.Close();
            }

            if (lb_absent.Items.Count == 0)
            {
                MessageBox.Show("No present employees found for today.");
            }
        }
    }
}
