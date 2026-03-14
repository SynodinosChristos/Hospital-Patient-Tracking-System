namespace Hospital
{
    partial class DailyMonitor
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
            this.monitor_table = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.admission_box = new System.Windows.Forms.TextBox();
            this.doctor_box = new System.Windows.Forms.TextBox();
            this.vitals_box = new System.Windows.Forms.TextBox();
            this.medication_box = new System.Windows.Forms.TextBox();
            this.notes_box = new System.Windows.Forms.TextBox();
            this.Update_button = new System.Windows.Forms.Button();
            this.Insert_button = new System.Windows.Forms.Button();
            this.Delete_button = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.triage_box = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.monitor_table)).BeginInit();
            this.SuspendLayout();
            // 
            // monitor_table
            // 
            this.monitor_table.AllowUserToAddRows = false;
            this.monitor_table.BackgroundColor = System.Drawing.Color.White;
            this.monitor_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.monitor_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.monitor_table.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.monitor_table.EnableHeadersVisualStyles = false;
            this.monitor_table.Location = new System.Drawing.Point(0, 320);
            this.monitor_table.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.monitor_table.Name = "monitor_table";
            this.monitor_table.ReadOnly = true;
            this.monitor_table.RowHeadersVisible = false;
            this.monitor_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.monitor_table.Size = new System.Drawing.Size(1130, 262);
            this.monitor_table.TabIndex = 0;
            this.monitor_table.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.monitor_table_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(14, 65);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "AdmissionID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(41, 134);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "DoctorID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(41, 205);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 24);
            this.label3.TabIndex = 3;
            this.label3.Text = "Vitals";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(419, 62);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 24);
            this.label4.TabIndex = 4;
            this.label4.Text = "Medications";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label5.Location = new System.Drawing.Point(486, 160);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 24);
            this.label5.TabIndex = 5;
            this.label5.Text = "Notes";
            // 
            // admission_box
            // 
            this.admission_box.BackColor = System.Drawing.Color.Gainsboro;
            this.admission_box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.admission_box.Enabled = false;
            this.admission_box.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.admission_box.ForeColor = System.Drawing.Color.DimGray;
            this.admission_box.Location = new System.Drawing.Point(177, 66);
            this.admission_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.admission_box.Name = "admission_box";
            this.admission_box.Size = new System.Drawing.Size(201, 23);
            this.admission_box.TabIndex = 6;
            // 
            // doctor_box
            // 
            this.doctor_box.BackColor = System.Drawing.Color.Gainsboro;
            this.doctor_box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.doctor_box.Enabled = false;
            this.doctor_box.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.doctor_box.ForeColor = System.Drawing.Color.DimGray;
            this.doctor_box.Location = new System.Drawing.Point(177, 136);
            this.doctor_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.doctor_box.Name = "doctor_box";
            this.doctor_box.Size = new System.Drawing.Size(201, 23);
            this.doctor_box.TabIndex = 7;
            // 
            // vitals_box
            // 
            this.vitals_box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.vitals_box.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.vitals_box.Location = new System.Drawing.Point(177, 205);
            this.vitals_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.vitals_box.Multiline = true;
            this.vitals_box.Name = "vitals_box";
            this.vitals_box.Size = new System.Drawing.Size(250, 76);
            this.vitals_box.TabIndex = 8;
            // 
            // medication_box
            // 
            this.medication_box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.medication_box.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.medication_box.Location = new System.Drawing.Point(590, 68);
            this.medication_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.medication_box.Multiline = true;
            this.medication_box.Name = "medication_box";
            this.medication_box.Size = new System.Drawing.Size(182, 67);
            this.medication_box.TabIndex = 9;
            // 
            // notes_box
            // 
            this.notes_box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.notes_box.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.notes_box.Location = new System.Drawing.Point(580, 166);
            this.notes_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.notes_box.Multiline = true;
            this.notes_box.Name = "notes_box";
            this.notes_box.Size = new System.Drawing.Size(332, 112);
            this.notes_box.TabIndex = 10;
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(962, 201);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(138, 39);
            this.Update_button.TabIndex = 11;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(962, 160);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(138, 33);
            this.Insert_button.TabIndex = 12;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // Delete_button
            // 
            this.Delete_button.BackColor = System.Drawing.Color.IndianRed;
            this.Delete_button.FlatAppearance.BorderSize = 0;
            this.Delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete_button.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Delete_button.ForeColor = System.Drawing.Color.White;
            this.Delete_button.Location = new System.Drawing.Point(962, 253);
            this.Delete_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Delete_button.Name = "Delete_button";
            this.Delete_button.Size = new System.Drawing.Size(138, 36);
            this.Delete_button.TabIndex = 13;
            this.Delete_button.Text = "Delete";
            this.Delete_button.UseVisualStyleBackColor = false;
            this.Delete_button.Click += new System.EventHandler(this.Delete_button_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label6.Location = new System.Drawing.Point(804, 67);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Triage";
            // 
            // triage_box
            // 
            this.triage_box.BackColor = System.Drawing.Color.Gainsboro;
            this.triage_box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.triage_box.Enabled = false;
            this.triage_box.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.triage_box.ForeColor = System.Drawing.Color.DimGray;
            this.triage_box.Location = new System.Drawing.Point(877, 62);
            this.triage_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.triage_box.Multiline = true;
            this.triage_box.Name = "triage_box";
            this.triage_box.Size = new System.Drawing.Size(206, 71);
            this.triage_box.TabIndex = 15;
            // 
            // DailyMonitor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1130, 582);
            this.Controls.Add(this.triage_box);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.Delete_button);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.notes_box);
            this.Controls.Add(this.medication_box);
            this.Controls.Add(this.vitals_box);
            this.Controls.Add(this.doctor_box);
            this.Controls.Add(this.admission_box);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.monitor_table);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "DailyMonitor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DailyMonitor";
            this.Load += new System.EventHandler(this.DailyMonitor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.monitor_table)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView monitor_table;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox admission_box;
        private System.Windows.Forms.TextBox doctor_box;
        private System.Windows.Forms.TextBox vitals_box;
        private System.Windows.Forms.TextBox medication_box;
        private System.Windows.Forms.TextBox notes_box;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.Button Insert_button;
        private System.Windows.Forms.Button Delete_button;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox triage_box;
    }
}