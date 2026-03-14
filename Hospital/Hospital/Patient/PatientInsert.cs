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
    public partial class PatientInsert : Form
    {
        private int doctor_id;
        private string _amka;
        public PatientInsert(int doctorID, string amka)
        {
            InitializeComponent();
            doctor_id = doctorID;
            _amka = amka;
        }

        public PatientInsert(int doctorID)
        {
            InitializeComponent();
            doctor_id = doctorID;
        }

        private void AMKALoad()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT DISTINCT AMKA 
                                   FROM Ambulance.TriageReports";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    amka_combobox.DataSource = dt;
                    amka_combobox.DisplayMember = "AMKA";
                    amka_combobox.ValueMember = "AMKA";
                    amka_combobox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PatientInsert_Load(object sender, EventArgs e)
        {
            AMKALoad();

            if (!string.IsNullOrWhiteSpace(_amka))
            {
                amka_combobox.SelectedValue = _amka;
                amka_combobox.Enabled = false;
            }
            else
                amka_combobox.Enabled = true;
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(amka_combobox.Text))
                {
                    MessageBox.Show("Enter AMKA", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    /*string sql = @"INSERT INTO Hospital.Patients
                                   (AMKA, FirstName, LastName, Dob, Gender, Phone, Address, Email)
                                   VALUES 
                                   (@amka, @firstname, @lastname, @dob, @gender, @phone, @address, @email);

                                   SELECT SCOPE_IDENTITY();";*/

                    SqlCommand command = new SqlCommand("Hospital.InsertPatientWithAdmission", conn);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@amka", amka_combobox.Text.Trim());
                    command.Parameters.AddWithValue("@firstname", firstname_box.Text.Trim());
                    command.Parameters.AddWithValue("@lastname", lastname_box.Text.Trim());
                    command.Parameters.AddWithValue("@dob", dob_picker.Value);
                    command.Parameters.AddWithValue("@gender", gender_combobox.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@phone", phone_box.Text.Trim());
                    command.Parameters.AddWithValue("@address", address_box.Text.Trim());
                    command.Parameters.AddWithValue("@email", email_box.Text.Trim());
                    command.Parameters.AddWithValue("@UserID", doctor_id);
                    
                    int newPatientID = Convert.ToInt32(command.ExecuteScalar());
                    MessageBox.Show($"Patient inserted succesfully!\nPatient ID: {newPatientID}", 
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error loading database " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Unexpected error occurred " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }        
    }
}
