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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hospital
{
    public partial class InsertConsultations : Form
    {
        public InsertConsultations()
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

                    patient_combobox.DataSource = dt;
                    patient_combobox.DisplayMember = "AMKA";
                    patient_combobox.ValueMember = "PatientID";
                    patient_combobox.SelectedIndex = -1;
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

                    doctor_combobox.DataSource = dt;
                    doctor_combobox.DisplayMember = "LicenseNo";
                    doctor_combobox.ValueMember = "UserID";
                    doctor_combobox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertConsultations_Load(object sender, EventArgs e)
        {
            PatientID_ComboBoxValues();
            DoctorID_ComboBoxValues();
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Hospital.Consultations
                                   (
                                       PatientID,
                                       UserID,
                                       Diagnosis,
                                       TreatmentPlan,
                                       AdmissionID,
                                       ConsultDate
                                   )
                                   VALUES
                                   (
                                       @id,
                                       @doctorid,
                                       @diagnosis,
                                       @treatment,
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
                    command.Parameters.AddWithValue("@id", patient_combobox.SelectedValue);
                    command.Parameters.AddWithValue("@doctorid",
                        doctor_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@diagnosis", diagnosis_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@treatment", treatment_box.Text.ToString().Trim());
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
