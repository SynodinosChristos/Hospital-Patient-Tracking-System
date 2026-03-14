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
    public partial class Patient : Form
    {
        private int doctor_id;
        public Patient(int doctorID)
        {
            InitializeComponent();
            doctor_id = doctorID;
        }

        private void AMKALoad()
        {
            try
            {
                amka_combobox.Items.Clear();

                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT DISTINCT AMKA 
                                   FROM Hospital.Patients
                                   WHERE AMKA IS NOT NULL";

                    SqlCommand command = new SqlCommand(sql, conn);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        amka_combobox.Items.Add(reader["AMKA"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Patient_Load(object sender, EventArgs e)
        {            
            AMKALoad();
        }        

        private void search_button_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(amka_combobox.Text) &&
                string.IsNullOrWhiteSpace(triage_combobox.Text))
            {
                MessageBox.Show("Enter AMKA OR Triage", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
            {
                conn.Open();
                SqlCommand command = new SqlCommand();
                command.Connection = conn;

                if(triage_combobox.SelectedIndex != -1)
                {
                    command.CommandText = @"SELECT DISTINCT atr.AMKA, PatientID, TriageLevel, Notes, 
                                            FirstName, LastName, Dob, Gender, Phone, Address, Email 
                                            FROM Ambulance.TriageReports atr
                                            LEFT JOIN Hospital.Patients hp
                                            ON hp.AMKA = atr.AMKA
                                            WHERE TriageLevel = @level
                                            AND NOT EXISTS
                                            (
                                               SELECT 1 FROM Hospital.Admissions ha
                                               WHERE hp.PatientID = ha.PatientID
                                               AND RequestedAt >= ReportedAt
                                            );";
                    command.Parameters.AddWithValue("@level", triage_combobox.Text);
                }
                else
                {
                    command.CommandText = @"SELECT PatientID, AMKA, FirstName,
                           LastName, Dob, Gender, Phone, Address, Email
                           FROM Hospital.Patients
                           WHERE AMKA = @amka";
                    command.Parameters.AddWithValue("@amka", amka_combobox.Text.Trim());
                }

                    /*string sql = @"SELECT DISTINCT PatientID, atr.AMKA, FirstName, LastName, TriageLevel, Notes, Dob, 
                                   Gender, Phone, Address, Email 
                                   FROM Hospital.Patients hp
                                   JOIN Ambulance.TriageReports atr
                                   ON hp.AMKA = atr.AMKA
                                   WHERE 1=1 ";

                    SqlCommand command = new SqlCommand(sql, conn);
                    if(!string.IsNullOrWhiteSpace(amka_combobox.Text))
                    {
                        sql += "AND hp.AMKA = @amka";
                        command.Parameters.AddWithValue("@amka", amka_combobox.Text.Trim());
                    }
                    if(triage_combobox.SelectedIndex >= 0)
                    {
                        sql += "AND atr.TriageLevel = @triage";
                        command.Parameters.AddWithValue("@triage", triage_combobox.Text);
                    }
                    command.CommandText = sql;
                        //command.Parameters.AddWithValue("@amka", amka_combobox.Text.Trim());
                        //command.Parameters.AddWithValue("@triage", triage_combobox.Text);*/

                SqlDataAdapter da = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                da.Fill(dt);
                patient_table.DataSource = dt;
            }
        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            if(patient_table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a record to delete.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this record?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question );

            if (result != DialogResult.Yes)
                return;


            DataGridViewRow row = patient_table.SelectedRows[0];
            string amka = row.Cells["AMKA"].Value.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"DELETE FROM Hospital.Patients 
                               WHERE AMKA = @amka";
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@amka", amka);
                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Record deleted succesfully!", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);                        
                    }
                    else
                    {
                        MessageBox.Show("No record to delete.", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    AMKALoad();
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Error occurred " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }            
        }

        private void update_button_Click(object sender, EventArgs e)
        {
            if (patient_table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a record to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = patient_table.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["PatientID"].Value);
            string amka = row.Cells["AMKA"].Value.ToString();
            string firstname = row.Cells["FirstName"].Value.ToString();
            string lastname = row.Cells["LastName"].Value.ToString();
            DateTime dob = Convert.ToDateTime(row.Cells["Dob"].Value);
            string gender = row.Cells["Gender"].Value.ToString();
            string phone = row.Cells["Phone"].Value.ToString();
            string address = row.Cells["Address"].Value.ToString();
            string email = row.Cells["Email"].Value.ToString();

            PatientUpdate update = new PatientUpdate(
                id,amka,firstname,lastname,dob,gender,phone,address,email);
            if (update.ShowDialog() == DialogResult.OK)
                AMKALoad();
        }

        private void insert_button_Click(object sender, EventArgs e)
        {
            PatientInsert insert;
            if(patient_table.SelectedRows.Count != 0)
            {
                string amka = patient_table.SelectedRows[0].Cells["AMKA"].Value.ToString();
                insert = new PatientInsert(doctor_id, amka);
            }
            else
            {
                insert = new PatientInsert(doctor_id);
            }
            if (insert.ShowDialog() == DialogResult.OK)
                AMKALoad();
        }

        private void Monitor_button_Click(object sender, EventArgs e)
        {
            if (patient_table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select patient to monitor.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int id = Convert.ToInt32(patient_table.
                                    SelectedRows[0].Cells["PatientID"].Value);
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT TOP 1 AdmissionID
                               FROM Hospital.Admissions
                               WHERE PatientID = @id
                               AND Status = 'Admitted'";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@id", id);
                    object result = command.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Cannot monitor patient.\nNo active admission found.", "Information",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    else
                    {
                        int admission = Convert.ToInt32(result);
                        DailyMonitor monitor = new DailyMonitor(id, admission, doctor_id);
                        monitor.ShowDialog();
                    }
                }
            }
            catch(SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }           
        }

        private void Patient_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void Admission_menu_Click(object sender, EventArgs e)
        {
            Admission admission = new Admission(doctor_id);
            admission.ShowDialog();
        }

        private void MedicalHistory_menu_Click(object sender, EventArgs e)
        {
            MedicalHistory history = new MedicalHistory();
            history.ShowDialog();
        }

        private void LabResults_menu_Click(object sender, EventArgs e)
        {
            LabResults results = new LabResults();
            results.ShowDialog();
        }

        private void Consultations_menu_Click(object sender, EventArgs e)
        {
            Consultations consultations = new Consultations();
            consultations.ShowDialog();
        }

        private void Bill_menu_Click(object sender, EventArgs e)
        {
            Billing billing = new Billing();
            billing.ShowDialog();
        }

        private void triage_combobox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            amka_combobox.SelectedIndex = -1;
        }

        private void amka_combobox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            triage_combobox.SelectedIndex = -1;
        }
    }
}
