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
    public partial class PatientUpdate : Form
    {
        public PatientUpdate()
        {
            InitializeComponent();
        }

        private string patient_amka;
        public PatientUpdate(int id, string amka, string firstname, string lastname, 
                             DateTime dob, string gender, string phone, 
                             string address, string email)
        {
            InitializeComponent();

            patient_amka = amka;

            id_box.Text = id.ToString();
            amka_box.Text = amka;
            firstname_box.Text = firstname;
            lastname_box.Text = lastname;
            dob_picker.Value = dob;
            gender_combobox.SelectedItem = gender;
            phone_box.Text = phone;
            address_box.Text = address;
            email_box.Text = email;

            amka_box.Enabled = false;
            id_box.Enabled = false;
        }

        private void update_button_Click(object sender, EventArgs e)
        {
            using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
            {
                conn.Open();
                string sql = @"UPDATE Hospital.Patients 
                               SET FirstName = @firstname,
                                   LastName = @lastname,
                                   Dob = @dob,
                                   Gender = @gender,
                                   Phone = @phone,
                                   Address = @address,
                                   Email = @email
                               WHERE AMKA = @amka";

                SqlCommand command = new SqlCommand(sql, conn);
                command.Parameters.AddWithValue("@id", id_box.Text.ToString());
                command.Parameters.AddWithValue("@firstname", firstname_box.Text.Trim());
                command.Parameters.AddWithValue("@lastname", lastname_box.Text.Trim());
                command.Parameters.AddWithValue("@dob", dob_picker.Value);
                command.Parameters.AddWithValue("@gender", gender_combobox.SelectedItem.ToString());
                command.Parameters.AddWithValue("@phone", phone_box.Text.Trim());
                command.Parameters.AddWithValue("@address", address_box.Text.Trim());
                command.Parameters.AddWithValue("@email", email_box.Text.Trim());
                command.Parameters.AddWithValue("@amka", patient_amka);
                
                int rows = command.ExecuteNonQuery();

                if(rows > 0)
                {
                    MessageBox.Show("Record updated succesfully!", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
            }
        }
    }
}