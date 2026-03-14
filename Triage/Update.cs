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
    public partial class Update : Form
    {
        private int selectedId = -1;
        private DateTime selectedDate;
        public Update()
        {
            InitializeComponent();
            staff_box.Enabled = false;
            amka_box.Enabled = false;
        }


        private void RefreshTable()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            {
                conn.Open();
                string sql = "SELECT DISTINCT StaffID, AMKA, TriageLevel, Notes, ReportedAt FROM Ambulance.TriageReports " +
                             "WHERE CAST(ReportedAt AS DATE) = CAST(GETDATE() AS DATE)";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                update_table.DataSource = dt;
            }

            selectedId = -1;
        }


        private void Update_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            { 
                conn.Open();
                string sql = "SELECT DISTINCT StaffID, AMKA, TriageLevel, Notes, ReportedAt FROM Ambulance.TriageReports " +
                             "WHERE CAST(ReportedAt AS DATE) = CAST(GETDATE() AS DATE)";
                SqlDataAdapter da = new SqlDataAdapter(sql,conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                update_table.DataSource = dt;
            }
        }

        private void update_table_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = update_table.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["StaffID"].Value);
                selectedDate = Convert.ToDateTime(row.Cells["ReportedAt"].Value);

                staff_box.Text = selectedId.ToString();
                amka_box.Text = row.Cells["AMKA"].Value.ToString();
                notes_box.Text = row.Cells["Notes"].Value.ToString();

                level_combobox.SelectedItem = row.Cells["TriageLevel"].Value.ToString();
            }
        }

        private void update_button_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Select a record",
                    "Warning",MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            {
                conn.Open();
                string sql = "UPDATE Ambulance.TriageReports " +
                    "SET TriageLevel = @level, Notes = @notes " +
                    "WHERE StaffID = @staffId AND AMKA = @amka AND ReportedAt = @date";
                SqlCommand command = new SqlCommand(sql, conn);
                command.Parameters.AddWithValue("@level", level_combobox.SelectedItem.ToString());
                command.Parameters.AddWithValue("@notes", notes_box.Text.Trim());
                command.Parameters.AddWithValue("@staffId", selectedId);
                command.Parameters.AddWithValue("@amka", amka_box.Text.Trim());
                command.Parameters.AddWithValue("@date", selectedDate);

                command.ExecuteNonQuery();
            }


            MessageBox.Show("Record Updated",
                "Succesful",MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            RefreshTable();
        }

        private void select_menu_Click(object sender, EventArgs e)
        {
            Select select = new Select(selectedId);
            select.Show();
            this.Hide();
        }

        private void insert_menu_Click(object sender, EventArgs e)
        {
            Insert insert = new Insert(selectedId);
            insert.Show();
            this.Hide();
        }

        private void delete_menu_Click(object sender, EventArgs e)
        {
            Delete delete = new Delete();
            delete.Show();
            this.Hide();
        }

        private void Update_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
