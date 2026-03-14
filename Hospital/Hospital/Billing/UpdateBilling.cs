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
    public partial class UpdateBilling : Form
    {
        private int _billID;
        private int? _admission;
        private DateTime? _paidAt;

        public UpdateBilling()
        {
            InitializeComponent();
        }

        public UpdateBilling(int billID, int id, decimal amount, DateTime dueDate,
                             DateTime? paidAt, int? admission)
        {
            InitializeComponent();

            _billID = billID;
            id_box.Text = id.ToString();
            amount_numeric.Value = amount;
            dueDate_picker.Value = dueDate;
            _paidAt = paidAt;
            _admission = admission;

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

        private void UpdateBilling_Load(object sender, EventArgs e)
        {
            Admission_ComboBoxValues();

            if (_paidAt.HasValue)
            {
                paidAt_picker.Value = _paidAt.Value;
                paidAt_picker.Checked = true;
            }
            else
                paidAt_picker.Checked = false;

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
                    string sql = @"UPDATE Hospital.Billing
                                   SET Amount = @amount,
                                       DueDate = @dueDate,
                                       PaidAt = @paidAt,
                                       AdmissionID = @admission
                                       WHERE BillID = @id";

                    SqlCommand command = new SqlCommand(sql, conn);
                    command.Parameters.AddWithValue("@amount", amount_numeric.Value);
                    command.Parameters.AddWithValue("@dueDate", dueDate_picker.Value);
                    command.Parameters.AddWithValue("@paidAt",
                        paidAt_picker.Checked ? paidAt_picker.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@admission",
                        admission_combobox.SelectedValue ?? DBNull.Value);
                    command.Parameters.AddWithValue("id", _billID);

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
