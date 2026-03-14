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
    public partial class Select : Form
    {
        private int _staffid;
        public Select(int staffid)
        {
            InitializeComponent();
            _staffid = staffid;
        }

        private void insert_menu_Click(object sender, EventArgs e)
        {
            Insert insert = new Insert(_staffid);
            insert.Show();
            this.Hide();
        }

        private void Update_menu_Click(object sender, EventArgs e)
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

       
        private void TriagebyDate(DateTime selectedDate)
        {
            SqlConnection conn = new SqlConnection("Data Source=HospitalExam_database.mssql.somee.com;Initial Catalog=HospitalExam_database;Persist Security Info=True;User ID=lalala_SQLLogin_1;Password=cremp5ozxk;Encrypt=False;TrustServerCertificate=True");
            conn.Open();
            string sql = @"SELECT StaffID, AMKA, TriageLevel, Notes, ReportedAt 
                           FROM Ambulance.TriageReports 
                           WHERE ReportedAt >= @startDate
                             AND ReportedAt < @endDate";

            SqlCommand command = new SqlCommand(sql, conn);
            DateTime startDate = selectedDate.Date;
            DateTime endDate = selectedDate.AddDays(1);

            command.Parameters.AddWithValue("@startDate", startDate);
            command.Parameters.AddWithValue("@endDate", endDate);

            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            da.Fill(dt);
            show_datagridview.DataSource = dt;
        }

        private void Select_Load(object sender, EventArgs e)
        {
            date_picker.Value = DateTime.Today;
            TriagebyDate(DateTime.Today);

        }

        private void date_picker_ValueChanged(object sender, EventArgs e)
        {
            TriagebyDate(date_picker.Value);
        }

        private void Select_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
