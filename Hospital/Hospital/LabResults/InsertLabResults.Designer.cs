namespace Hospital
{
    partial class InsertLabResults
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
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.id_box = new System.Windows.Forms.ComboBox();
            this.test_box = new System.Windows.Forms.ComboBox();
            this.date_picker = new System.Windows.Forms.DateTimePicker();
            this.Insert_button = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.doctor_box = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(216, 130);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(162, 275);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "TestID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(130, 367);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Test Date";
            // 
            // id_box
            // 
            this.id_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_box.FormattingEnabled = true;
            this.id_box.Location = new System.Drawing.Point(306, 137);
            this.id_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_box.Name = "id_box";
            this.id_box.Size = new System.Drawing.Size(243, 25);
            this.id_box.TabIndex = 5;
            // 
            // test_box
            // 
            this.test_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.test_box.FormattingEnabled = true;
            this.test_box.Location = new System.Drawing.Point(306, 282);
            this.test_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.test_box.Name = "test_box";
            this.test_box.Size = new System.Drawing.Size(243, 25);
            this.test_box.TabIndex = 7;
            // 
            // date_picker
            // 
            this.date_picker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.date_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.date_picker.Location = new System.Drawing.Point(306, 373);
            this.date_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.date_picker.Name = "date_picker";
            this.date_picker.Size = new System.Drawing.Size(243, 25);
            this.date_picker.TabIndex = 8;
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(694, 365);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(156, 51);
            this.Insert_button.TabIndex = 9;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(135, 194);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "DoctorID";
            // 
            // doctor_box
            // 
            this.doctor_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.doctor_box.FormattingEnabled = true;
            this.doctor_box.Location = new System.Drawing.Point(306, 201);
            this.doctor_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.doctor_box.Name = "doctor_box";
            this.doctor_box.Size = new System.Drawing.Size(243, 25);
            this.doctor_box.TabIndex = 11;
            // 
            // InsertLabResults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1003, 585);
            this.Controls.Add(this.doctor_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.date_picker);
            this.Controls.Add(this.test_box);
            this.Controls.Add(this.id_box);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "InsertLabResults";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InsertLabResults";
            this.Load += new System.EventHandler(this.InsertLabResults_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox id_box;
        private System.Windows.Forms.ComboBox test_box;
        private System.Windows.Forms.DateTimePicker date_picker;
        private System.Windows.Forms.Button Insert_button;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox doctor_box;
    }
}