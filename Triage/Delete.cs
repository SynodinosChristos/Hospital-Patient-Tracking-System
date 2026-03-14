using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Triage
{
    public partial class Delete : Form
    {
        private int selectedStaffId = -1;
        private string selectedAmka;
        private DateTime selectedDate;

        public Delete()
        {
            InitializeComponent();
        }

        private void DataLoad(DateTime date)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            {
                string sql = @"SELECT StaffID, AMKA, TriageLevel, Notes, ReportedAt
                              FROM Ambulance.TriageReports
                              WHERE CAST(ReportedAt AS DATE) = @date";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@date", date.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                delete_table.DataSource = dt;
            }
        }

        private void Delete_Load(object sender, EventArgs e)
        {
            date_picker.Value = DateTime.Today;
            DataLoad(DateTime.Today);
        }

        private void date_picker_ValueChanged(object sender, EventArgs e)
        {
            DataLoad(date_picker.Value);
        }

        private void delete_table_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = delete_table.Rows[e.RowIndex];
                selectedStaffId = Convert.ToInt32(row.Cells["StaffID"].Value);
                selectedAmka = row.Cells["AMKA"].Value.ToString();
                selectedDate = Convert.ToDateTime(row.Cells["ReportedAt"].Value);
            }
        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            if (selectedStaffId == -1)
            {
                MessageBox.Show("Select a record",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }


            DialogResult result = MessageBox.Show(
               "Are you sure you want to delete this record;",
               "Delete confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;


            using (SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            {
                conn.Open();
                string sql = "DELETE FROM Ambulance.TriageReports " +
                    "WHERE StaffID = @staffID AND AMKA = @amka " +
                    "AND ReportedAt = @reportedAt";

                SqlCommand command = new SqlCommand(sql, conn);
                command.Parameters.AddWithValue("@staffID", selectedStaffId);
                command.Parameters.AddWithValue("@amka", selectedAmka);
                command.Parameters.AddWithValue("@reportedAt", selectedDate);
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Record deleted succesfully",
                "Success",MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            
            DataLoad(date_picker.Value);
        }

        
        private void select_menu_Click(object sender, EventArgs e)
        {
            Select select = new Select(selectedStaffId);
            select.Show();
            this.Hide();
        }

        private void insert_menu_Click(object sender, EventArgs e)
        {
            Insert insert = new Insert(selectedStaffId);
            insert.Show();
            this.Hide();
        }

        private void update_menu_Click(object sender, EventArgs e)
        {
            Update update = new Update();
            update.Show();
            this.Hide();
        }

        private void Delete_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
