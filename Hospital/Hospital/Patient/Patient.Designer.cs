namespace Hospital
{
    partial class Patient
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.patient_table = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.Search_button = new System.Windows.Forms.Button();
            this.Update_button = new System.Windows.Forms.Button();
            this.Delete_button = new System.Windows.Forms.Button();
            this.Insert_button = new System.Windows.Forms.Button();
            this.amka_combobox = new System.Windows.Forms.ComboBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.Admission_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.MedicalHistory_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.LabResults_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Consultations_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Bill_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Monitor_button = new System.Windows.Forms.Button();
            this.triage_combobox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.patient_table)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // patient_table
            // 
            this.patient_table.AllowUserToAddRows = false;
            this.patient_table.BackgroundColor = System.Drawing.Color.White;
            this.patient_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.patient_table.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.patient_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.patient_table.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.patient_table.EnableHeadersVisualStyles = false;
            this.patient_table.Location = new System.Drawing.Point(0, 249);
            this.patient_table.Margin = new System.Windows.Forms.Padding(4);
            this.patient_table.MultiSelect = false;
            this.patient_table.Name = "patient_table";
            this.patient_table.ReadOnly = true;
            this.patient_table.RowHeadersVisible = false;
            this.patient_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.patient_table.Size = new System.Drawing.Size(990, 219);
            this.patient_table.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(85, 112);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "AMKA";
            // 
            // Search_button
            // 
            this.Search_button.BackColor = System.Drawing.Color.DimGray;
            this.Search_button.FlatAppearance.BorderSize = 0;
            this.Search_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Search_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Search_button.ForeColor = System.Drawing.Color.White;
            this.Search_button.Location = new System.Drawing.Point(170, 170);
            this.Search_button.Margin = new System.Windows.Forms.Padding(4);
            this.Search_button.Name = "Search_button";
            this.Search_button.Size = new System.Drawing.Size(139, 47);
            this.Search_button.TabIndex = 3;
            this.Search_button.Text = "Search";
            this.Search_button.UseVisualStyleBackColor = false;
            this.Search_button.Click += new System.EventHandler(this.search_button_Click);
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(380, 170);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(134, 47);
            this.Update_button.TabIndex = 4;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.update_button_Click);
            // 
            // Delete_button
            // 
            this.Delete_button.BackColor = System.Drawing.Color.IndianRed;
            this.Delete_button.FlatAppearance.BorderSize = 0;
            this.Delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Delete_button.ForeColor = System.Drawing.Color.White;
            this.Delete_button.Location = new System.Drawing.Point(578, 171);
            this.Delete_button.Margin = new System.Windows.Forms.Padding(4);
            this.Delete_button.Name = "Delete_button";
            this.Delete_button.Size = new System.Drawing.Size(133, 46);
            this.Delete_button.TabIndex = 5;
            this.Delete_button.Text = "Delete";
            this.Delete_button.UseVisualStyleBackColor = false;
            this.Delete_button.Click += new System.EventHandler(this.delete_button_Click);
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(415, 97);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(133, 46);
            this.Insert_button.TabIndex = 6;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.insert_button_Click);
            // 
            // amka_combobox
            // 
            this.amka_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.amka_combobox.FormattingEnabled = true;
            this.amka_combobox.Location = new System.Drawing.Point(172, 107);
            this.amka_combobox.Margin = new System.Windows.Forms.Padding(4);
            this.amka_combobox.Name = "amka_combobox";
            this.amka_combobox.Size = new System.Drawing.Size(207, 23);
            this.amka_combobox.TabIndex = 7;
            this.amka_combobox.SelectionChangeCommitted += new System.EventHandler(this.amka_combobox_SelectionChangeCommitted);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(990, 25);
            this.menuStrip1.TabIndex = 8;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Admission_menu,
            this.MedicalHistory_menu,
            this.LabResults_menu,
            this.Consultations_menu,
            this.Bill_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 19);
            this.toolStripMenuItem1.Text = "File";
            // 
            // Admission_menu
            // 
            this.Admission_menu.Name = "Admission_menu";
            this.Admission_menu.Size = new System.Drawing.Size(157, 22);
            this.Admission_menu.Text = "Admission";
            this.Admission_menu.Click += new System.EventHandler(this.Admission_menu_Click);
            // 
            // MedicalHistory_menu
            // 
            this.MedicalHistory_menu.Name = "MedicalHistory_menu";
            this.MedicalHistory_menu.Size = new System.Drawing.Size(157, 22);
            this.MedicalHistory_menu.Text = "Medical History";
            this.MedicalHistory_menu.Click += new System.EventHandler(this.MedicalHistory_menu_Click);
            // 
            // LabResults_menu
            // 
            this.LabResults_menu.Name = "LabResults_menu";
            this.LabResults_menu.Size = new System.Drawing.Size(157, 22);
            this.LabResults_menu.Text = "Lab Results";
            this.LabResults_menu.Click += new System.EventHandler(this.LabResults_menu_Click);
            // 
            // Consultations_menu
            // 
            this.Consultations_menu.Name = "Consultations_menu";
            this.Consultations_menu.Size = new System.Drawing.Size(157, 22);
            this.Consultations_menu.Text = "Consultations";
            this.Consultations_menu.Click += new System.EventHandler(this.Consultations_menu_Click);
            // 
            // Bill_menu
            // 
            this.Bill_menu.Name = "Bill_menu";
            this.Bill_menu.Size = new System.Drawing.Size(157, 22);
            this.Bill_menu.Text = "Billing";
            this.Bill_menu.Click += new System.EventHandler(this.Bill_menu_Click);
            // 
            // Monitor_button
            // 
            this.Monitor_button.BackColor = System.Drawing.Color.SkyBlue;
            this.Monitor_button.FlatAppearance.BorderSize = 0;
            this.Monitor_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Monitor_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Monitor_button.ForeColor = System.Drawing.Color.White;
            this.Monitor_button.Location = new System.Drawing.Point(643, 97);
            this.Monitor_button.Margin = new System.Windows.Forms.Padding(4);
            this.Monitor_button.Name = "Monitor_button";
            this.Monitor_button.Size = new System.Drawing.Size(131, 46);
            this.Monitor_button.TabIndex = 9;
            this.Monitor_button.Text = "Monitor";
            this.Monitor_button.UseVisualStyleBackColor = false;
            this.Monitor_button.Click += new System.EventHandler(this.Monitor_button_Click);
            // 
            // triage_combobox
            // 
            this.triage_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.triage_combobox.FormattingEnabled = true;
            this.triage_combobox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.triage_combobox.Location = new System.Drawing.Point(172, 55);
            this.triage_combobox.Margin = new System.Windows.Forms.Padding(4);
            this.triage_combobox.Name = "triage_combobox";
            this.triage_combobox.Size = new System.Drawing.Size(207, 23);
            this.triage_combobox.TabIndex = 10;
            this.triage_combobox.SelectionChangeCommitted += new System.EventHandler(this.triage_combobox_SelectionChangeCommitted);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(84, 52);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 20);
            this.label2.TabIndex = 11;
            this.label2.Text = "Triage";
            // 
            // Patient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(990, 468);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.triage_combobox);
            this.Controls.Add(this.Monitor_button);
            this.Controls.Add(this.amka_combobox);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.Delete_button);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.Search_button);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.patient_table);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Patient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Patient";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Patient_FormClosing);
            this.Load += new System.EventHandler(this.Patient_Load);
            ((System.ComponentModel.ISupportInitialize)(this.patient_table)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView patient_table;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Search_button;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.Button Delete_button;
        private System.Windows.Forms.Button Insert_button;
        private System.Windows.Forms.ComboBox amka_combobox;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem Admission_menu;
        private System.Windows.Forms.ToolStripMenuItem MedicalHistory_menu;
        private System.Windows.Forms.ToolStripMenuItem LabResults_menu;
        private System.Windows.Forms.ToolStripMenuItem Consultations_menu;
        private System.Windows.Forms.ToolStripMenuItem Bill_menu;
        private System.Windows.Forms.Button Monitor_button;
        private System.Windows.Forms.ComboBox triage_combobox;
        private System.Windows.Forms.Label label2;
    }
}