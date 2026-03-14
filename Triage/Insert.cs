using System;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Triage
{
    public partial class Insert : Form
    {
        private int _staffid;
        public Insert(int staffid)
        {
            InitializeComponent();
            _staffid = staffid;
        }

        private void Insert_Load(object sender, EventArgs e)
        {
            triage_combobox.SelectedIndex = 0;
        }

        private void insert_button_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True"))
            { 
                conn.Open();
                string sql = @"INSERT INTO Ambulance.TriageReports 
                               (StaffID, AMKA, TriageLevel, Notes)
                               VALUES (@StaffID, @AMKA, @TriageLevel, @Notes)";

                using (SqlCommand command = new SqlCommand(sql, conn))
                {                   
                    
                    command.Parameters.AddWithValue("@AMKA", amka_box.Text.Trim());
                    command.Parameters.AddWithValue("@TriageLevel", Convert.ToInt32(triage_combobox.SelectedItem));
                    command.Parameters.AddWithValue("@Notes", notes_box.Text);
                    command.Parameters.AddWithValue("@StaffID", _staffid);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Record inserted succesfully",
                        "Success", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }           
        }

        private void select_menu_Click(object sender, EventArgs e)
        {
            Select select = new Select(_staffid);
            select.Show();
            this.Hide();
        }

        private void update_menu_Click(object sender, EventArgs e)
        {
            Update update = new Update();
            update.Show();
            this.Hide();
        }

        private void delete_menu_Click(object sender, EventArgs e)
        {
            Delete delete = new Delete();
            delete.Show();
            this.Hide();
        }

        private void Insert_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
