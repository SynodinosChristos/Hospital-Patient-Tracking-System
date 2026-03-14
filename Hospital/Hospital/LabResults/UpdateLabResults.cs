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
    public partial class UpdateLabResults : Form
    {
        private int result_id;
        private int? _doctorID;
        private int? _admissionID;
        private int _testID;


        public UpdateLabResults()
        {
            InitializeComponent();
        }

        public UpdateLabResults(int resultID, int id, int testID, int? doctorID, 
                                DateTime date, string result,int? admission)
        {
            InitializeComponent();

            result_id = resultID;          
            _doctorID = doctorID;
            _testID = testID;
            _admissionID = admission;

            patient_box.Text = id.ToString();
            date_picker.Value = date; 
            results_box.Text = result;

            patient_box.Enabled = false;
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

                    test_combobox.DataSource = dt;
                    test_combobox.DisplayMember = "TestName";
                    test_combobox.ValueMember = "TestID";
                    test_combobox.SelectedIndex = -1;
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
                    command.Parameters.AddWithValue("@id", Convert.ToInt32(patient_box.Text));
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

        private void UpdateLabResults_Load(object sender, EventArgs e)
        {
            DoctorID_ComboBoxValues();
            TestID_ComboBoxValues();
            Admission_ComboBoxValues();

            test_combobox.SelectedValue = _testID;

            if (_doctorID.HasValue)
                doctor_combobox.SelectedValue = _doctorID.Value;
            else
                doctor_combobox.SelectedIndex = -1;

            if (_admissionID.HasValue)
                admission_combobox.SelectedValue = _admissionID.Value;
            else
                admission_combobox.SelectedIndex = -1;
        }

        private void Update_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"UPDATE Hospital.PatientLabResults
                                   SET TestID = @testID,
                                       TestDate = @date,
                                       DoctorID = @doctorID,
                                       AdmissionID = @admission,
                                       Results = @result
                                       WHERE ResultID = @id";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@testID", test_combobox.SelectedValue);
                    command.Parameters.AddWithValue("@date", date_picker.Value);
                    command.Parameters.AddWithValue("@doctorID", 
                        doctor_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@admission", 
                        admission_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@result", results_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@id", result_id);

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
                MessageBox.Show("Error loading Database " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error occurred " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
