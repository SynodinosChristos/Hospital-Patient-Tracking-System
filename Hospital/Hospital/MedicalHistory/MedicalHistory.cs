using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Hospital
{
    public partial class MedicalHistory : Form
    {
        public MedicalHistory()
        {
            InitializeComponent();
        }

        private void ComboBoxValues_Refresh()
        {          
            try
            {
                id_combobox.Items.Clear();
                amka_combobox.Items.Clear();

                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"SELECT DISTINCT PatientID, AMKA
                               FROM Hospital.Patients
                               WHERE PatientID IS NOT NULL AND AMKA IS NOT NULL
                               ORDER BY PatientID";

                    SqlCommand command = new SqlCommand(sql, conn);
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        id_combobox.Items.Add(reader["PatientID"]);
                        amka_combobox.Items.Add(reader["AMKA"].ToString());
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error during loading\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MedicalHistory_Load(object sender, EventArgs e)
        {
            ComboBoxValues_Refresh();
        }

        private void Search_button_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(id_combobox.Text) &&
                string.IsNullOrWhiteSpace(amka_combobox.Text))
            {
                MessageBox.Show("Enter PatientID or AMKA", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
            {
                conn.Open();
                string sql = @"SELECT HistoryID, hp.PatientID, hp.AMKA, hp.FirstName, hp.LastName, AdmissionID, 
                               RecordType, StartDate, EndDate, Summary 
                               FROM Hospital.MedicalHistories hmh
                               JOIN Hospital.Patients hp
                               ON hmh.PatientID = hp.PatientID
                               WHERE 1=1";
                
                SqlCommand command = new SqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(id_combobox.Text))
                {
                    sql += " AND hp.PatientID = @id";
                    command.Parameters.AddWithValue("@id", id_combobox.Text.Trim());
                }

                if (!string.IsNullOrWhiteSpace(amka_combobox.Text))
                {
                    sql += " AND hp.AMKA LIKE @amka";
                    command.Parameters.AddWithValue("@amka", $"%{amka_combobox.Text.Trim()}%");
                }
                command.CommandText = sql;
                
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                da.Fill(dt);
                medicalHistory_table.DataSource = dt;
            }
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            InsertMedicalHistory history = new InsertMedicalHistory();
            if(history.ShowDialog() == DialogResult.OK)
                    ComboBoxValues_Refresh();
        }

        private void Update_button_Click(object sender, EventArgs e)
        {
            if (medicalHistory_table.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a record to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = medicalHistory_table.SelectedRows[0];
            int historyID = Convert.ToInt32(row.Cells["HistoryID"].Value);
            int id = Convert.ToInt32(row.Cells["PatientID"].Value);
            string type = row.Cells["RecordType"].Value.ToString();
            DateTime startDate = Convert.ToDateTime(row.Cells["StartDate"].Value);
            DateTime? endDate = row.Cells["EndDate"].Value == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(row.Cells["EndDate"].Value);
            string summary = row.Cells["Summary"].Value.ToString();
            int? admission = row.Cells["AdmissionID"].Value == DBNull.Value
               ? (int?)null
               : Convert.ToInt32(row.Cells["AdmissionID"].Value);

            UpdateMedicalHistory update = new UpdateMedicalHistory(
                historyID, id, type, startDate, endDate, summary, admission);
            if (update.ShowDialog() == DialogResult.OK)
                ComboBoxValues_Refresh();
        }

        private void Delete_button_Click(object sender, EventArgs e)
        {
            if (medicalHistory_table.SelectedRows.Count == 0)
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

            DataGridViewRow row = medicalHistory_table.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["HistoryID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"DELETE FROM Hospital.MedicalHistories 
                               WHERE HistoryID = @id";
                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@id", id);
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
                    ComboBoxValues_Refresh();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error occurred " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LabResults_menu_Click(object sender, EventArgs e)
        {
            LabResults results = new LabResults();
            results.Show();
            this.Hide();
        }

        private void Consultations_menu_Click(object sender, EventArgs e)
        {
            Consultations consultations = new Consultations();
            consultations.Show();
            this.Hide();
        }

        private void Bill_menu_Click(object sender, EventArgs e)
        {
            Billing billing = new Billing();
            billing.Show();
            this.Hide();
        }
    }
}
