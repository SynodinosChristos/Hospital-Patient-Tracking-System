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
    public partial class Admission : Form
    {
        private int doctor_id;
        public Admission(int doctorID)
        {
            InitializeComponent();
            doctor_id = doctorID;
        }

        private void AdmissionRefresh(int? patientID = null)
        {
            using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
            {
                conn.Open();
                string sql = @"SELECT ha.AdmissionID, hp.PatientID, hp.FirstName, hp.LastName, 
                               ha.UserID as DoctorID, ha.Status, ha.RequestedAt, ha.AdmittedAt, 
                               ha.DischargedAt 
                               FROM Hospital.Admissions ha
                               JOIN Hospital.Patients hp
                               ON ha.PatientID = hp.PatientID
                               WHERE (@id = 0 OR hp.PatientID = @id)
                               ORDER BY ha.AdmissionID DESC";

                SqlCommand command = new SqlCommand(sql, conn);
                command.Parameters.AddWithValue("@id", patientID ?? 0);
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                da.Fill(dt);
                admission_table.DataSource = dt;
            }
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

        private void AMKA_ComboBoxValues()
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

                    amka_combobox.DataSource = dt;
                    amka_combobox.DisplayMember = "AMKA";
                    amka_combobox.ValueMember = "PatientID";
                    amka_combobox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Admission_Load(object sender, EventArgs e)
        {
            AdmissionRefresh();
            PatientID_ComboBoxValues();
            AMKA_ComboBoxValues();
        }

        private void admission_table_SelectionChanged(object sender, EventArgs e)
        {
            if (admission_table.SelectedRows.Count == 0)
                return;

            string status = admission_table.SelectedRows[0].
                            Cells["Status"].Value.ToString();

            admit_button.Enabled = status == "Pending";
            discharge_button.Enabled = status == "Admitted";
        }

        private void admit_button_Click(object sender, EventArgs e)
        {
            int admissionID = Convert.ToInt32(admission_table.SelectedRows[0].
                                              Cells["AdmissionID"].Value);
            using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
            {
                conn.Open();
                SqlCommand command = new SqlCommand("Hospital.AdmitPatient", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@AdmissionID", admissionID);
                command.ExecuteNonQuery();
                  
                 MessageBox.Show("Patient admitted succesfully!", "Success",
                      MessageBoxButtons.OK, MessageBoxIcon.Information);                    
                 AdmissionRefresh();
            }
        }

        private void discharge_button_Click(object sender, EventArgs e)
        {
            int admissionID = Convert.ToInt32(admission_table.SelectedRows[0].
                                              Cells["AdmissionID"].Value);

            DialogResult result = MessageBox.Show("Discharge the patient?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
            {
                conn.Open();
                SqlCommand command = new SqlCommand("Hospital.DischargePatient", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@AdmissionID", admissionID);
                command.ExecuteNonQuery();

                MessageBox.Show("Patient discharged succesfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AdmissionRefresh();
            }
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(patient_combobox.Text))
                {
                    MessageBox.Show("Select AMKA", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();

                    string checkSql = @"SELECT COUNT(*) 
                                        FROM Hospital.Admissions
                                        WHERE PatientID = @id
                                        AND Status IN ('Pending', 'Admitted')";

                    SqlCommand checkCommand = new SqlCommand(checkSql, conn);
                    checkCommand.Parameters.AddWithValue("@id", patient_combobox.SelectedValue);

                    int activeAdmissions = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (activeAdmissions > 0)
                    {
                        MessageBox.Show(
                            "This patient already has an active admission.\n",
                            "Admission not allowed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    string insertsql = @"INSERT INTO Hospital.Admissions
                                   (
                                      PatientID,
                                      UserID,
                                      Status,
                                      RequestedAt
                                   )
                                   VALUES
                                   (
                                      @id,
                                      @doctorid,
                                      'Pending',
                                      GETDATE()
                                   );";
                    SqlCommand command = new SqlCommand(insertsql, conn);
                    command.Parameters.AddWithValue("@id", patient_combobox.SelectedValue);
                    command.Parameters.AddWithValue("@doctorid", doctor_id);
                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Record inserted succesfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Insert failed", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    AdmissionRefresh();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occurred " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void amka_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (amka_combobox.SelectedIndex == -1)
            {
                AdmissionRefresh();
                return;
            }
            if (amka_combobox.SelectedValue is int patientID)
                AdmissionRefresh(patientID);
            else
                AdmissionRefresh();



            /*int? patientID = Convert.ToInt32(amka_combobox.Text.Trim());
            AdmissionRefresh(patientID);
                return;*/
        }
    }
}
