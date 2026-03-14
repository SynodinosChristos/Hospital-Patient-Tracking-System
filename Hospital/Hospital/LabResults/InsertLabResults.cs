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
    public partial class InsertLabResults : Form
    {
        public InsertLabResults()
        {
            InitializeComponent();
        }

        private void PatientID_ComboBoxValues()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT PatientID, AMKA
                                   FROM Hospital.Patients
                                   ORDER BY PatientID DESC";
                    
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    id_box.DataSource = dt;
                    id_box.DisplayMember = "AMKA";
                    id_box.ValueMember = "PatientID";
                    id_box.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DoctorID_ComboBoxValues()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT UserID, LicenseNo 
                                   FROM Hospital.HospitalStaff
                                   WHERE Role = 'Doctor'
                                   ORDER BY UserID";
                    
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    doctor_box.DataSource = dt;
                    doctor_box.DisplayMember = "LicenseNo";
                    doctor_box.ValueMember = "UserID";
                    doctor_box.SelectedIndex= -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TestID_ComboBoxValues()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT TestID, TestName FROM Hospital.LabTests
                                   ORDER BY TestName";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    test_box.DataSource = dt;
                    test_box.DisplayMember = "TestName";
                    test_box.ValueMember = "TestID";
                    test_box.SelectedIndex= -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /*private void Admission_ComboBoxValues()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT a.AdmissionID,
                                   CONCAT(p.LastName, ' ', p.FirstName) AS PatientName
                                   FROM Hospital.Admissions a
                                   JOIN Hospital.Patients p 
                                   ON a.PatientID = p.PatientID
                                   WHERE a.Status = 'Admitted'
                                   ORDER BY PatientName";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    admission_box.DataSource = dt;
                    admission_box.DisplayMember = "PatientName";
                    admission_box.ValueMember = "AdmissionID";
                    admission_box.SelectedIndex= -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }*/

        private void InsertLabResults_Load(object sender, EventArgs e)
        {
            PatientID_ComboBoxValues();
            DoctorID_ComboBoxValues();
            TestID_ComboBoxValues();
            //Admission_ComboBoxValues();
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Hospital.PatientLabResults
                                   (
                                       PatientID,
                                       DoctorID,
                                       TestID,
                                       TestDate,
                                       AdmissionID,
                                       CreatedAt
                                   )
                                   VALUES
                                   (
                                       @id,
                                       @doctorid,
                                       @testid,
                                       @testDate,
                                       (
                                           SELECT TOP 1 AdmissionID
                                           FROM Hospital.Admissions
                                           WHERE PatientID = @id
                                           AND Status = 'Admitted'
                                           ORDER BY AdmittedAt DESC
                                        ),
                                       GETDATE()
                                   );";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@id",id_box.SelectedValue);
                    command.Parameters.AddWithValue("@doctorid",
                        doctor_box.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@testid", test_box.SelectedValue);
                    command.Parameters.AddWithValue("@testDate", date_picker.Value);
                    //command.Parameters.AddWithValue("@admission",
                      //  admission_box.SelectedValue ?? DBNull.Value);
                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Record inserted succesfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Insert failed", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading Database" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error occurred" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }      
    }
}
