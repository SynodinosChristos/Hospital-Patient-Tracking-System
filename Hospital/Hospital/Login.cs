using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            pass_box.UseSystemPasswordChar = true;
        }

        private void login_button_Click(object sender, EventArgs e)
        {
            using(SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            {
                conn.Open();
                int doctorId = -1;
                string sql = @"SELECT hs.UserID FROM Hospital.HospitalCredentials hcr
                               JOIN Hospital.HospitalStaff hs
                               ON hs.UserID = hcr.UserID
                               WHERE hcr.Username = @user AND hcr.Password = @pass AND hs.Role = 'Doctor'";
                
                using(SqlCommand command = new SqlCommand(sql, conn))
                {
                    command.Parameters.AddWithValue("@user", user_box.Text.Trim());
                    command.Parameters.AddWithValue("@pass", pass_box.Text.Trim());
                    object result = command.ExecuteScalar();
                    if (result != null)
                        doctorId = Convert.ToInt32(result);
                }

                if(doctorId > 0)
                {
                    MessageBox.Show("Login Succesful!", "Info", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    Patient patient = new Patient(doctorId);
                    patient.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login Failed!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }               
            }
        }

        private void cancel_button_Click(object sender, EventArgs e)
        {
            user_box.Clear();
            pass_box.Clear();
        }

        private void show_checkbox_CheckedChanged(object sender, EventArgs e)
        {
            pass_box.UseSystemPasswordChar =! show_checkbox.Checked;
        }
    }
}
