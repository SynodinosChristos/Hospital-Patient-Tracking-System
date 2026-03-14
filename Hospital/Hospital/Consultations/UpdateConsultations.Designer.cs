namespace Hospital
{
    partial class UpdateConsultations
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
            this.label5 = new System.Windows.Forms.Label();
            this.id_box = new System.Windows.Forms.TextBox();
            this.doctor_combobox = new System.Windows.Forms.ComboBox();
            this.diagnosis_box = new System.Windows.Forms.TextBox();
            this.treatment_box = new System.Windows.Forms.TextBox();
            this.admission_combobox = new System.Windows.Forms.ComboBox();
            this.Update_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(96, 92);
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
            this.label2.Location = new System.Drawing.Point(96, 151);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "DoctorID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(96, 230);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Diagnosis";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(96, 340);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(172, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Treatment Plan";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label5.Location = new System.Drawing.Point(96, 493);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Admission";
            // 
            // id_box
            // 
            this.id_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_box.Location = new System.Drawing.Point(355, 97);
            this.id_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_box.Name = "id_box";
            this.id_box.Size = new System.Drawing.Size(380, 25);
            this.id_box.TabIndex = 5;
            // 
            // doctor_combobox
            // 
            this.doctor_combobox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.doctor_combobox.FormattingEnabled = true;
            this.doctor_combobox.Location = new System.Drawing.Point(355, 155);
            this.doctor_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.doctor_combobox.Name = "doctor_combobox";
            this.doctor_combobox.Size = new System.Drawing.Size(380, 25);
            this.doctor_combobox.TabIndex = 6;
            // 
            // diagnosis_box
            // 
            this.diagnosis_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.diagnosis_box.Location = new System.Drawing.Point(355, 234);
            this.diagnosis_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.diagnosis_box.Multiline = true;
            this.diagnosis_box.Name = "diagnosis_box";
            this.diagnosis_box.Size = new System.Drawing.Size(380, 80);
            this.diagnosis_box.TabIndex = 7;
            // 
            // treatment_box
            // 
            this.treatment_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.treatment_box.Location = new System.Drawing.Point(355, 345);
            this.treatment_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.treatment_box.Multiline = true;
            this.treatment_box.Name = "treatment_box";
            this.treatment_box.Size = new System.Drawing.Size(380, 125);
            this.treatment_box.TabIndex = 8;
            // 
            // admission_combobox
            // 
            this.admission_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.admission_combobox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.admission_combobox.FormattingEnabled = true;
            this.admission_combobox.Location = new System.Drawing.Point(355, 496);
            this.admission_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.admission_combobox.Name = "admission_combobox";
            this.admission_combobox.Size = new System.Drawing.Size(380, 25);
            this.admission_combobox.TabIndex = 9;
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(808, 400);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(121, 46);
            this.Update_button.TabIndex = 10;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // UpdateConsultations
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(997, 584);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.admission_combobox);
            this.Controls.Add(this.treatment_box);
            this.Controls.Add(this.diagnosis_box);
            this.Controls.Add(this.doctor_combobox);
            this.Controls.Add(this.id_box);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "UpdateConsultations";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UpdateConsultations";
            this.Load += new System.EventHandler(this.UpdateConsultations_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox id_box;
        private System.Windows.Forms.ComboBox doctor_combobox;
        private System.Windows.Forms.TextBox diagnosis_box;
        private System.Windows.Forms.TextBox treatment_box;
        private System.Windows.Forms.ComboBox admission_combobox;
        private System.Windows.Forms.Button Update_button;
    }
}