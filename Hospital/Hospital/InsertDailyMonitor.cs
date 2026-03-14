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
    public partial class InsertDailyMonitor : Form
    {
        private int _admission;
        private int _doctorID;

        public InsertDailyMonitor()
        {
            InitializeComponent();
        }

        public InsertDailyMonitor(int admission, int doctorID)
        {
            InitializeComponent();

            _admission = admission;
            _doctorID = doctorID;
        }

        private void Insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                using(SqlConnection conn = new SqlConnection("Data Source = HospitalExam_database.mssql.somee.com; Initial Catalog = HospitalExam_database; Persist Security Info = True; User ID = lalala_SQLLogin_1; Password = cremp5ozxk; Encrypt = False; TrustServerCertificate = True"))
                {
                    conn.Open();
                    string sql = @"INSERT INTO Hospital.DailyMonitoring
                                   (
                                      AdmissionID,
                                      UserID,
                                      Vitals,
                                      Medications,
                                      NursingNotes,
                                      RecordedAt
                                   )
                                   VALUES
                                   (
                                      @admission,
                                      @doctor,
                                      @vitals,
                                      @medications,
                                      @notes,
                                      GETDATE()
                                   );";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@admission", _admission);
                    command.Parameters.AddWithValue("@doctor", _doctorID);
                    command.Parameters.AddWithValue("@vitals", vitals_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@medications", medication_box.Text.ToString().Trim());
                    command.Parameters.AddWithValue("@notes", notes_box.Text.ToString().Trim());
                    int rows = command.ExecuteNonQuery();

                    if(rows > 0)
                    {
                        MessageBox.Show("Monitor inserted succesfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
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
