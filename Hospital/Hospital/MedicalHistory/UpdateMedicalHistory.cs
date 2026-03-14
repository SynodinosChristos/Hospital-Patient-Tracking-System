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
    public partial class UpdateMedicalHistory : Form
    {
        public UpdateMedicalHistory()
        {
            InitializeComponent();
        }

        private int history_id;
        private int? _admissionID;
        private DateTime? _endDate;

        public UpdateMedicalHistory(int historyID, int id, string type, DateTime startDate,
                                    DateTime? endDate, string summary, int? admission)
        {
            InitializeComponent();

            history_id = historyID;
            id_box.Text = id.ToString();
            type_box.Text = type;
            startDate_picker.Value = startDate;
            _endDate = endDate;
            _admissionID = admission;
            summary_box.Text = summary;

            id_box.Enabled = false;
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

        private void UpdateMedicalHistory_Load(object sender, EventArgs e)
        {
            Admission_ComboBoxValues();

            if (_endDate.HasValue)
            {
                endDate_picker.Value = _endDate.Value;
                endDate_picker.Checked = true;
            }

            else
                endDate_picker.Checked = false;

            if (_admissionID.HasValue)
                admission_combobox.SelectedValue = _admissionID.Value;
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
                    string sql = @"UPDATE Hospital.MedicalHistories
                                   SET RecordType = @type,
                                       StartDate = @startDate,
                                       EndDate = @endDate,
                                       AdmissionID = @admission,
                                       Summary = @summary
                                       WHERE HistoryID = @id";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@type", type_box.Text.Trim());
                    command.Parameters.AddWithValue("@startDate", startDate_picker.Value);
                    command.Parameters.AddWithValue("@endDate", 
                        endDate_picker.Checked ? endDate_picker.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@admission", 
                        admission_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("@summary", summary_box.Text.Trim());
                    command.Parameters.AddWithValue("@id", history_id);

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
                MessageBox.Show("Unexpected error occurred" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }       
    }
}
