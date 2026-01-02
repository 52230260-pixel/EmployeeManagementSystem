using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace EmployeeManagementSystem
{
    public partial class Form2 : Form
    {
        string connString = "Data Source=DESKTOP-41SNKIJ\\SQLEXPRESS; Initial Catalog=EmployeeDB; Integrated Security=True; TrustServerCertificate=True";

        public Form2()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            txt_fname.Clear();
            txt_lname.Clear();
            cb_jobtitle.SelectedIndex = -1;
            txt_fname.Focus();

        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                if (txt_fname.Text == "" || txt_lname.Text == "" || cb_jobtitle.SelectedIndex == -1)
                {
                    MessageBox.Show("Please put all info");
                    return;
                }
                string query =
                    "INSERT INTO Employees (FirstName, LastName, JobTitle )" + "VALUES (@f,@l,@j)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@f", txt_fname.Text);
                cmd.Parameters.AddWithValue("@l", txt_lname.Text);
                cmd.Parameters.AddWithValue("@j", cb_jobtitle.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                LoadEmployees();

                Clear();
            }

        }



        private void dgv_employees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txt_fname.Text = dgv_employees.CurrentRow.Cells["FirstName"].Value.ToString();
            txt_lname.Text = dgv_employees.CurrentRow.Cells["LastName"].Value.ToString();
            cb_jobtitle.Text = dgv_employees.CurrentRow.Cells["JobTitle"].Value.ToString();
       



        }



        void LoadEmployees()
        {
            SqlConnection con = new SqlConnection(connString);
            SqlDataAdapter da =
                        new SqlDataAdapter("SELECT * FROM Employees", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgv_employees.DataSource = dt;
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            int id = (int)Convert.ToUInt32(dgv_employees.CurrentRow.Cells["EmployeeID"].Value);
            using (SqlConnection con = new SqlConnection(connString))
            {
                if (txt_fname.Text == "" || txt_lname.Text == "" || cb_jobtitle.SelectedIndex == -1)
                {
                    MessageBox.Show("Please put all info");
                    return;
                }

                string query = "UPDATE Employees SET FirstName=@f, LastName=@l, JobTitle=@j " + "WHERE EmployeeID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@f", txt_fname.Text);
                cmd.Parameters.AddWithValue("@l", txt_lname.Text);
                cmd.Parameters.AddWithValue("@j", cb_jobtitle.Text);
                cmd.Parameters.AddWithValue("@id", id);


                con.Open();
                cmd.ExecuteNonQuery();
                LoadEmployees();
                Clear();
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {



            if (dgv_employees.CurrentRow == null) return;

            int id = Convert.ToInt32(dgv_employees.CurrentRow.Cells["EmployeeID"].Value);

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                // 1. Delete related records first to avoid the constraint error
                string deleteNotes = "DELETE FROM Notes WHERE EmployeeID=@id";
                string deleteAttendance = "DELETE FROM Attendance WHERE EmployeeID=@id";

                // 2. Delete the actual employee last
                string deleteEmployee = "DELETE FROM Employees WHERE EmployeeID=@id";

                using (SqlCommand cmd = new SqlCommand(deleteNotes, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = deleteAttendance;
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = deleteEmployee;
                    cmd.ExecuteNonQuery();
                }

                LoadEmployees();
                MessageBox.Show("Employee and all related records deleted.");
            }
        }



        private void btn_save_Click_1(object sender, EventArgs e)
        {

            // تأكد إنو في موظف محدد
            if (dgv_employees.CurrentRow == null)
            {
                MessageBox.Show("Please select an employee");
                return;
            }

            int employeeId =
                Convert.ToInt32(dgv_employees.CurrentRow.Cells["EmployeeID"].Value);

            string status;
            if (rb_present.Checked)
                status = "Present";
            else if (rb_absent.Checked)
                status = "Absent";
            else
            {
                MessageBox.Show("Please choose attendance status");
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                con.Open();

                // 🟢 حفظ الحضور
                string attendanceQuery =
                    "INSERT INTO Attendance (EmployeeID, Status, Date) " +
                    "VALUES (@e,@s,@d)";

                SqlCommand cmdAttendance = new SqlCommand(attendanceQuery, con);
                cmdAttendance.Parameters.AddWithValue("@e", employeeId);
                cmdAttendance.Parameters.AddWithValue("@s", status);
                cmdAttendance.Parameters.AddWithValue("@d", dtp_attendance.Value);

                cmdAttendance.ExecuteNonQuery();

                // 🟢 حفظ الملاحظة (إذا في نص)
                if (!string.IsNullOrWhiteSpace(txt_notes.Text))
                {
                    string noteQuery =
                        "INSERT INTO Notes (EmployeeID, NoteText) VALUES (@e,@n)";

                    SqlCommand cmdNote = new SqlCommand(noteQuery, con);
                    cmdNote.Parameters.AddWithValue("@e", employeeId);
                    cmdNote.Parameters.AddWithValue("@n", txt_notes.Text);
                   
                    cmdNote.ExecuteNonQuery();
                }
            }

            
            // Show status in DataGridView immediately
            dgv_employees.CurrentRow.Cells["Status"].Value = status;

            MessageBox.Show("Attendance and Notes saved successfully");

            // تنظيف الحقول
            rb_present.Checked = false;
            rb_absent.Checked = false;
            txt_notes.Clear();

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Check DataSource
            if (dgv_employees.DataSource is DataTable dt)
            {
                // creates a filter for firt or last name
                // % symbols are wildcards matching text before or after
                dt.DefaultView.RowFilter = string.Format("FirstName LIKE '%{0}%' OR LastName LIKE '%{0}%'", textBox1.Text);
            }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

            // Check DataSource
            if (dgv_employees.DataSource is DataTable dt)
            {
                // creates a filter for firt or last name
                // % symbols are wildcards matching text before or after
                dt.DefaultView.RowFilter = string.Format("FirstName LIKE '%{0}%' OR LastName LIKE '%{0}%'", textBox1.Text);
            }
        }

        private void btn_viewanalysis_Click(object sender, EventArgs e)
        {
            Form3 fr = new Form3();
            fr.Show();
            this.Hide();
        }
    }


}


