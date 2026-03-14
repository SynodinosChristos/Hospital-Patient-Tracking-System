namespace Hospital
{
    partial class MedicalHistory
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
            this.medicalHistory_table = new System.Windows.Forms.DataGridView();
            this.id_combobox = new System.Windows.Forms.ComboBox();
            this.amka_combobox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Search_button = new System.Windows.Forms.Button();
            this.Insert_button = new System.Windows.Forms.Button();
            this.Update_button = new System.Windows.Forms.Button();
            this.Delete_button = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.LabResults_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Consultations_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Bill_menu = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.medicalHistory_table)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // medicalHistory_table
            // 
            this.medicalHistory_table.AllowUserToAddRows = false;
            this.medicalHistory_table.BackgroundColor = System.Drawing.Color.White;
            this.medicalHistory_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.medicalHistory_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.medicalHistory_table.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.medicalHistory_table.EnableHeadersVisualStyles = false;
            this.medicalHistory_table.Location = new System.Drawing.Point(0, 259);
            this.medicalHistory_table.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.medicalHistory_table.MultiSelect = false;
            this.medicalHistory_table.Name = "medicalHistory_table";
            this.medicalHistory_table.ReadOnly = true;
            this.medicalHistory_table.RowHeadersVisible = false;
            this.medicalHistory_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.medicalHistory_table.Size = new System.Drawing.Size(996, 269);
            this.medicalHistory_table.TabIndex = 0;
            // 
            // id_combobox
            // 
            this.id_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_combobox.FormattingEnabled = true;
            this.id_combobox.Location = new System.Drawing.Point(170, 60);
            this.id_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_combobox.Name = "id_combobox";
            this.id_combobox.Size = new System.Drawing.Size(209, 23);
            this.id_combobox.TabIndex = 1;
            // 
            // amka_combobox
            // 
            this.amka_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.amka_combobox.FormattingEnabled = true;
            this.amka_combobox.Location = new System.Drawing.Point(170, 114);
            this.amka_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amka_combobox.Name = "amka_combobox";
            this.amka_combobox.Size = new System.Drawing.Size(209, 23);
            this.amka_combobox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(55, 63);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "PatientID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(55, 118);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "AMKA";
            // 
            // Search_button
            // 
            this.Search_button.BackColor = System.Drawing.Color.DimGray;
            this.Search_button.FlatAppearance.BorderSize = 0;
            this.Search_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Search_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Search_button.ForeColor = System.Drawing.Color.White;
            this.Search_button.Location = new System.Drawing.Point(154, 192);
            this.Search_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Search_button.Name = "Search_button";
            this.Search_button.Size = new System.Drawing.Size(128, 40);
            this.Search_button.TabIndex = 5;
            this.Search_button.Text = "Search";
            this.Search_button.UseVisualStyleBackColor = false;
            this.Search_button.Click += new System.EventHandler(this.Search_button_Click);
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(601, 77);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(130, 42);
            this.Insert_button.TabIndex = 6;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(377, 192);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(128, 40);
            this.Update_button.TabIndex = 7;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // Delete_button
            // 
            this.Delete_button.BackColor = System.Drawing.Color.IndianRed;
            this.Delete_button.FlatAppearance.BorderSize = 0;
            this.Delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Delete_button.ForeColor = System.Drawing.Color.White;
            this.Delete_button.Location = new System.Drawing.Point(601, 192);
            this.Delete_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Delete_button.Name = "Delete_button";
            this.Delete_button.Size = new System.Drawing.Size(130, 39);
            this.Delete_button.TabIndex = 8;
            this.Delete_button.Text = "Delete";
            this.Delete_button.UseVisualStyleBackColor = false;
            this.Delete_button.Click += new System.EventHandler(this.Delete_button_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(996, 24);
            this.menuStrip1.TabIndex = 9;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LabResults_menu,
            this.Consultations_menu,
            this.Bill_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "File";
            // 
            // LabResults_menu
            // 
            this.LabResults_menu.Name = "LabResults_menu";
            this.LabResults_menu.Size = new System.Drawing.Size(147, 22);
            this.LabResults_menu.Text = "Lab Results";
            this.LabResults_menu.Click += new System.EventHandler(this.LabResults_menu_Click);
            // 
            // Consultations_menu
            // 
            this.Consultations_menu.Name = "Consultations_menu";
            this.Consultations_menu.Size = new System.Drawing.Size(147, 22);
            this.Consultations_menu.Text = "Consultations";
            this.Consultations_menu.Click += new System.EventHandler(this.Consultations_menu_Click);
            // 
            // Bill_menu
            // 
            this.Bill_menu.Name = "Bill_menu";
            this.Bill_menu.Size = new System.Drawing.Size(147, 22);
            this.Bill_menu.Text = "Billing";
            this.Bill_menu.Click += new System.EventHandler(this.Bill_menu_Click);
            // 
            // MedicalHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(996, 528);
            this.Controls.Add(this.Delete_button);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.Search_button);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.amka_combobox);
            this.Controls.Add(this.id_combobox);
            this.Controls.Add(this.medicalHistory_table);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "MedicalHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MedicalHistory";
            this.Load += new System.EventHandler(this.MedicalHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.medicalHistory_table)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView medicalHistory_table;
        private System.Windows.Forms.ComboBox id_combobox;
        private System.Windows.Forms.ComboBox amka_combobox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Search_button;
        private System.Windows.Forms.Button Insert_button;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.Button Delete_button;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem LabResults_menu;
        private System.Windows.Forms.ToolStripMenuItem Consultations_menu;
        private System.Windows.Forms.ToolStripMenuItem Bill_menu;
    }
}