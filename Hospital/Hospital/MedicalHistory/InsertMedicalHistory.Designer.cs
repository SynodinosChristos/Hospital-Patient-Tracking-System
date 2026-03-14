namespace Hospital
{
    partial class InsertMedicalHistory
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.patient_combobox = new System.Windows.Forms.ComboBox();
            this.record_box = new System.Windows.Forms.TextBox();
            this.startDate_picker = new System.Windows.Forms.DateTimePicker();
            this.endDate_picker = new System.Windows.Forms.DateTimePicker();
            this.summary_box = new System.Windows.Forms.TextBox();
            this.Insert_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(75, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "PatientID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(75, 114);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "RecordType";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(75, 180);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "StartDate";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(75, 241);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "EndDate";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label6.Location = new System.Drawing.Point(75, 328);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Summary";
            // 
            // patient_combobox
            // 
            this.patient_combobox.FormattingEnabled = true;
            this.patient_combobox.Location = new System.Drawing.Point(285, 50);
            this.patient_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.patient_combobox.Name = "patient_combobox";
            this.patient_combobox.Size = new System.Drawing.Size(320, 23);
            this.patient_combobox.TabIndex = 6;
            // 
            // record_box
            // 
            this.record_box.Location = new System.Drawing.Point(285, 115);
            this.record_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.record_box.Name = "record_box";
            this.record_box.Size = new System.Drawing.Size(320, 23);
            this.record_box.TabIndex = 7;
            // 
            // startDate_picker
            // 
            this.startDate_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDate_picker.Location = new System.Drawing.Point(285, 181);
            this.startDate_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.startDate_picker.Name = "startDate_picker";
            this.startDate_picker.Size = new System.Drawing.Size(320, 23);
            this.startDate_picker.TabIndex = 8;
            // 
            // endDate_picker
            // 
            this.endDate_picker.Checked = false;
            this.endDate_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.endDate_picker.Location = new System.Drawing.Point(285, 242);
            this.endDate_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.endDate_picker.Name = "endDate_picker";
            this.endDate_picker.ShowCheckBox = true;
            this.endDate_picker.Size = new System.Drawing.Size(320, 23);
            this.endDate_picker.TabIndex = 9;
            // 
            // summary_box
            // 
            this.summary_box.Location = new System.Drawing.Point(285, 335);
            this.summary_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.summary_box.Multiline = true;
            this.summary_box.Name = "summary_box";
            this.summary_box.Size = new System.Drawing.Size(318, 156);
            this.summary_box.TabIndex = 11;
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(733, 445);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(134, 46);
            this.Insert_button.TabIndex = 12;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // InsertMedicalHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1008, 585);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.summary_box);
            this.Controls.Add(this.endDate_picker);
            this.Controls.Add(this.startDate_picker);
            this.Controls.Add(this.record_box);
            this.Controls.Add(this.patient_combobox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "InsertMedicalHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InsertMedicalHistory";
            this.Load += new System.EventHandler(this.InsertMedicalHistory_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox patient_combobox;
        private System.Windows.Forms.TextBox record_box;
        private System.Windows.Forms.DateTimePicker startDate_picker;
        private System.Windows.Forms.DateTimePicker endDate_picker;
        private System.Windows.Forms.TextBox summary_box;
        private System.Windows.Forms.Button Insert_button;
    }
}