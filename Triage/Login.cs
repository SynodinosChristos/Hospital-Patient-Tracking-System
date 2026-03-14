using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Triage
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
            SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True");
            conn.Open();
            int staffid = -1;
            string sql = "SELECT aa.StaffID " +
                "FROM Ambulance.AmbulanceCredentials atr " +
                "JOIN Ambulance.AmbulanceStaff aa " +
                "ON aa.StaffID = atr.StaffID " +
                "WHERE atr.Username = @username AND atr.Password = @password;";
            SqlCommand command = new SqlCommand(sql, conn);
            command.Parameters.AddWithValue("@username", user_box.Text);
            command.Parameters.AddWithValue("@password", pass_box.Text);
            object result = command.ExecuteScalar();
            if (result != null)
                staffid = Convert.ToInt32(result);
            conn.Close();

            if(staffid > 0)
            {
                MessageBox.Show("Login Succesful!","info",MessageBoxButtons.OK,MessageBoxIcon.Information);

                Insert insert = new Insert(staffid);
                insert.Show();
                this.Hide();
                /*Select select = new Select(staffid);
                select.Show();
                this.Hide();*/
            }
            else
            {
                MessageBox.Show("Login Failed!", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cancel_button_Click(object sender, EventArgs e)
        {
            user_box.Clear();
            pass_box.Clear();
        }

        private void checkPass_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            pass_box.UseSystemPasswordChar = !checkPass_checkBox.Checked;
        }
    }
}
