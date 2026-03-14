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
    public partial class DailyMonitor : Form
    {
        private int _id;
        private int _admission;
        private int _doctorID;
        private int _monitorID = -1;

        public DailyMonitor()
        {
            InitializeComponent();
        }

        public DailyMonitor(int id, int admission, int doctorID)
        {
            InitializeComponent();

            _id = id;
            _admission = admission;
            _doctorID = doctorID;

            admission_box.Enabled = false;
            doctor_box.Enabled = false;
            triage_box.Enabled = false;
        }

        private void MonitorData()
        {
            try
            {
                using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT MonitorID, Vitals, Medications, 
                                   NursingNotes as Notes, RecordedAt 
                                   FROM Hospital.DailyMonitoring
                                   WHERE AdmissionID = @admission
                                   ORDER BY RecordedAt DESC";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("admission", _admission);
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    monitor_table.DataSource = dt;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error loading database\n" + ex.Message,"Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TriageData(int admissionID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    _admission = admissionID;

                    string amkaSql = @"SELECT AMKA, AdmittedAt
                               FROM Hospital.Patients hp
                               JOIN Hospital.Admissions ha
                               ON hp.PatientID = ha.PatientID
                               WHERE ha.AdmissionID = @admissionID";

                    string amka = null;
                    DateTime admitted;
                    using (SqlCommand command = new SqlCommand(amkaSql, conn))
                    {
                        command.Parameters.AddWithValue("@admissionID", _admission);
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(!reader.Read())
                            {
                                triage_box.Text = "";
                                return;
                            }
                            amka = reader["AMKA"].ToString();
                            admitted = Convert.ToDateTime(reader["AdmittedAt"]);
                        }
                        /*object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            amka = result.ToString();
                        else
                        {
                            MessageBox.Show("No patient found for this admission.", "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }*/
                    }

                    DateTime? lastDischarge = null;

                    string dischargeSql = @"SELECT MAX(DischargedAt)
                                            FROM Hospital.Admissions
                                            WHERE PatientID = @id
                                            AND Status = 'Discharged'";

                    using (SqlCommand command = new SqlCommand(dischargeSql, conn))
                    {
                        command.Parameters.AddWithValue("@id", _id);
                        object res = command.ExecuteScalar();
                        if (res != DBNull.Value)
                            lastDischarge = Convert.ToDateTime(res);
                    }

                    string notesSql = @"SELECT TOP 1 Notes
                                FROM Ambulance.TriageReports
                                WHERE AMKA = @amka
                                AND (@lastDischarge IS NULL OR ReportedAt > @lastDischarge)
                                ORDER BY ReportedAt DESC";

                    using (SqlCommand command = new SqlCommand(notesSql, conn))
                    {
                        command.Parameters.AddWithValue("@amka", amka);
                        command.Parameters.AddWithValue("@lastDischarge",
                            lastDischarge.HasValue ? (object)lastDischarge.Value : DBNull.Value);

                        object notes = command.ExecuteScalar();
                        triage_box.Text = notes != null && notes != DBNull.Value
                                           ? notes.ToString()
                                           : "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading database\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DailyMonitor_Load(object sender, EventArgs e)
        {
            MonitorData();
            TriageData(_admission);
            admission_box.Text = _admission.ToString();
            doctor_box.Text = _doctorID.ToString();
        }

        private void monitor_table_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0)
                return;

            DataGridViewRow row = monitor_table.Rows[e.RowIndex];
            _monitorID = Convert.ToInt32(row.Cells["MonitorID"].Value);
            vitals_box.Text = row.Cells["Vitals"].Value.ToString();
            medication_box.Text = row.Cells["Medications"].Value.ToString();
            notes_box.Text = row.Cells["Notes"].Value.ToString();
        }

        private void Update_button_Click(object sender, EventArgs e)
        {
            if(_monitorID == -1)
            {
                MessageBox.Show("Select a record to monitor.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"UPDATE Hospital.DailyMonitoring
                                   SET Vitals = @vitals,
                                       Medications = @medications,
                                       NursingNotes = @notes
                                       WHERE MonitorID = @id";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@vitals", vitals_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@medications", medication_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("notes", notes_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("id", _monitorID);
                    int result = command.ExecuteNonQuery();

                    if(result > 0)
                    {
                        MessageBox.Show("Monitoring updated successfully!","Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MonitorData();
                    }
                    else
                    {
                        MessageBox.Show("Update failed.", "Error",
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

        private void Delete_button_Click(object sender, EventArgs e)
        {
            if (monitor_table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a record to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;


            DataGridViewRow row = monitor_table.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["MonitorID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"DELETE FROM Hospital.DailyMonitoring 
                               WHERE MonitorID = @id";
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@id", id);
                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Record deleted succesfully!", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MonitorData();
                    }
                    else
                    {
                        MessageBox.Show("No record to delete.", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occurred " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            InsertDailyMonitor monitor = new InsertDailyMonitor(
                _admission, _doctorID);
            if (monitor.ShowDialog() == DialogResult.OK)
                MonitorData();
        }
    }
}