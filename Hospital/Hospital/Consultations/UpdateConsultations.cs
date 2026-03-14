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
    public partial class UpdateConsultations : Form
    {
        private int _consultID;
        private int? _doctorID;
        private int? _admission;

        public UpdateConsultations()
        {
            InitializeComponent();
        }

        public UpdateConsultations(int consultID, int id, string diagnosis, string treatment,
                                   int? doctorID, int? admission)
        {
            InitializeComponent();

            _consultID = consultID;
            id_box.Text = id.ToString();
            diagnosis_box.Text = diagnosis.ToString();
            treatment_box.Text = treatment.ToString();
            _doctorID = doctorID;
            _admission = admission;

            id_box.Enabled = false;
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

        private void Admission_ComboBoxValues()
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
                                   AND p.PatientID = @id";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(id_box.Text));
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    admission_combobox.DataSource = dt;
                    admission_combobox.DisplayMember = "PatientName";
                    admission_combobox.ValueMember = "AdmissionID";
                    admission_combobox.SelectedIndex = -1;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Patient has no active admission.", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        admission_combobox.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateConsultations_Load(object sender, EventArgs e)
        {
            DoctorID_ComboBoxValues();
            Admission_ComboBoxValues();

            if (_doctorID.HasValue)
                doctor_combobox.SelectedValue = _doctorID.Value;
            else
                doctor_combobox.SelectedIndex = -1;

            if (_admission.HasValue)
                admission_combobox.SelectedValue = _admission.Value;
            else
                admission_combobox.SelectedIndex = -1;
        }

        private void Update_button_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"UPDATE Hospital.Consultations
                                   SET Diagnosis = @diagnosis,
                                       TreatmentPlan = @treatment,
                                       UserID = @doctorID,
                                       AdmissionID = @admission
                                       WHERE ConsultID = @id";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@diagnosis", diagnosis_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@treatment", treatment_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@doctorID",
                        doctor_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@admission",
                        admission_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("id", _consultID);

                    int rows = command.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Record updated succesfully!", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Update failed", "Error",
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
