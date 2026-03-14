namespace Hospital
{
    partial class UpdateMedicalHistory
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
            this.id_box = new System.Windows.Forms.TextBox();
            this.type_box = new System.Windows.Forms.TextBox();
            this.startDate_picker = new System.Windows.Forms.DateTimePicker();
            this.endDate_picker = new System.Windows.Forms.DateTimePicker();
            this.summary_box = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Update_button = new System.Windows.Forms.Button();
            this.admission_combobox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // id_box
            // 
            this.id_box.BackColor = System.Drawing.Color.Gainsboro;
            this.id_box.Enabled = false;
            this.id_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_box.Location = new System.Drawing.Point(233, 76);
            this.id_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_box.Name = "id_box";
            this.id_box.Size = new System.Drawing.Size(308, 22);
            this.id_box.TabIndex = 0;
            // 
            // type_box
            // 
            this.type_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.type_box.Location = new System.Drawing.Point(233, 149);
            this.type_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.type_box.Name = "type_box";
            this.type_box.Size = new System.Drawing.Size(308, 22);
            this.type_box.TabIndex = 1;
            // 
            // startDate_picker
            // 
            this.startDate_picker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.startDate_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDate_picker.Location = new System.Drawing.Point(233, 217);
            this.startDate_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.startDate_picker.Name = "startDate_picker";
            this.startDate_picker.Size = new System.Drawing.Size(308, 22);
            this.startDate_picker.TabIndex = 2;
            // 
            // endDate_picker
            // 
            this.endDate_picker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.endDate_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.endDate_picker.Location = new System.Drawing.Point(233, 286);
            this.endDate_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.endDate_picker.Name = "endDate_picker";
            this.endDate_picker.ShowCheckBox = true;
            this.endDate_picker.Size = new System.Drawing.Size(308, 22);
            this.endDate_picker.TabIndex = 3;
            // 
            // summary_box
            // 
            this.summary_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.summary_box.Location = new System.Drawing.Point(233, 445);
            this.summary_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.summary_box.Multiline = true;
            this.summary_box.Name = "summary_box";
            this.summary_box.Size = new System.Drawing.Size(308, 100);
            this.summary_box.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(147, 70);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 24);
            this.label1.TabIndex = 6;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(35, 144);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 24);
            this.label2.TabIndex = 7;
            this.label2.Text = "RecordType";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(72, 212);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 24);
            this.label3.TabIndex = 8;
            this.label3.Text = "StartDate";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(76, 282);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 24);
            this.label4.TabIndex = 9;
            this.label4.Text = "EndDate";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label5.Location = new System.Drawing.Point(34, 367);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 24);
            this.label5.TabIndex = 10;
            this.label5.Text = "AdmissionID";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label6.Location = new System.Drawing.Point(68, 440);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 24);
            this.label6.TabIndex = 11;
            this.label6.Text = "Summary";
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(667, 470);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(147, 52);
            this.Update_button.TabIndex = 12;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // admission_combobox
            // 
            this.admission_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.admission_combobox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.admission_combobox.FormattingEnabled = true;
            this.admission_combobox.Location = new System.Drawing.Point(233, 369);
            this.admission_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.admission_combobox.Name = "admission_combobox";
            this.admission_combobox.Size = new System.Drawing.Size(308, 24);
            this.admission_combobox.TabIndex = 13;
            // 
            // UpdateMedicalHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(995, 590);
            this.Controls.Add(this.admission_combobox);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.summary_box);
            this.Controls.Add(this.endDate_picker);
            this.Controls.Add(this.startDate_picker);
            this.Controls.Add(this.type_box);
            this.Controls.Add(this.id_box);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "UpdateMedicalHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UpdateMedicalHistory";
            this.Load += new System.EventHandler(this.UpdateMedicalHistory_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox id_box;
        private System.Windows.Forms.TextBox type_box;
        private System.Windows.Forms.DateTimePicker startDate_picker;
        private System.Windows.Forms.DateTimePicker endDate_picker;
        private System.Windows.Forms.TextBox summary_box;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.ComboBox admission_combobox;
    }
}