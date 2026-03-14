namespace Hospital
{
    partial class Admission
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
            this.admission_table = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.admit_button = new System.Windows.Forms.Button();
            this.discharge_button = new System.Windows.Forms.Button();
            this.patient_combobox = new System.Windows.Forms.ComboBox();
            this.Insert_button = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.amka_combobox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.admission_table)).BeginInit();
            this.SuspendLayout();
            // 
            // admission_table
            // 
            this.admission_table.AllowUserToAddRows = false;
            this.admission_table.BackgroundColor = System.Drawing.Color.White;
            this.admission_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.admission_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.admission_table.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.admission_table.EnableHeadersVisualStyles = false;
            this.admission_table.Location = new System.Drawing.Point(0, 303);
            this.admission_table.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.admission_table.MultiSelect = false;
            this.admission_table.Name = "admission_table";
            this.admission_table.ReadOnly = true;
            this.admission_table.RowHeadersVisible = false;
            this.admission_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.admission_table.Size = new System.Drawing.Size(993, 287);
            this.admission_table.TabIndex = 0;
            this.admission_table.SelectionChanged += new System.EventHandler(this.admission_table_SelectionChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(419, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Admission";
            // 
            // admit_button
            // 
            this.admit_button.BackColor = System.Drawing.Color.LightGray;
            this.admit_button.FlatAppearance.BorderSize = 0;
            this.admit_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.admit_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.admit_button.ForeColor = System.Drawing.Color.Black;
            this.admit_button.Location = new System.Drawing.Point(148, 194);
            this.admit_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.admit_button.Name = "admit_button";
            this.admit_button.Size = new System.Drawing.Size(149, 42);
            this.admit_button.TabIndex = 2;
            this.admit_button.Text = "Admit";
            this.admit_button.UseVisualStyleBackColor = false;
            this.admit_button.Click += new System.EventHandler(this.admit_button_Click);
            // 
            // discharge_button
            // 
            this.discharge_button.BackColor = System.Drawing.Color.LightGray;
            this.discharge_button.FlatAppearance.BorderSize = 0;
            this.discharge_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.discharge_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.discharge_button.ForeColor = System.Drawing.Color.Black;
            this.discharge_button.Location = new System.Drawing.Point(368, 194);
            this.discharge_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.discharge_button.Name = "discharge_button";
            this.discharge_button.Size = new System.Drawing.Size(148, 42);
            this.discharge_button.TabIndex = 3;
            this.discharge_button.Text = "Discharge";
            this.discharge_button.UseVisualStyleBackColor = false;
            this.discharge_button.Click += new System.EventHandler(this.discharge_button_Click);
            // 
            // patient_combobox
            // 
            this.patient_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.patient_combobox.FormattingEnabled = true;
            this.patient_combobox.Location = new System.Drawing.Point(700, 148);
            this.patient_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.patient_combobox.Name = "patient_combobox";
            this.patient_combobox.Size = new System.Drawing.Size(188, 23);
            this.patient_combobox.TabIndex = 4;
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(720, 194);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(141, 42);
            this.Insert_button.TabIndex = 5;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(717, 109);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(165, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Enter Patient for admission";
            // 
            // amka_combobox
            // 
            this.amka_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.amka_combobox.FormattingEnabled = true;
            this.amka_combobox.Location = new System.Drawing.Point(233, 133);
            this.amka_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amka_combobox.Name = "amka_combobox";
            this.amka_combobox.Size = new System.Drawing.Size(193, 23);
            this.amka_combobox.TabIndex = 7;
            this.amka_combobox.SelectedIndexChanged += new System.EventHandler(this.amka_combobox_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(284, 90);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 24);
            this.label3.TabIndex = 8;
            this.label3.Text = "AMKA";
            // 
            // Admission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(993, 590);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.amka_combobox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.patient_combobox);
            this.Controls.Add(this.discharge_button);
            this.Controls.Add(this.admit_button);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.admission_table);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Admission";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admission";
            this.Load += new System.EventHandler(this.Admission_Load);
            ((System.ComponentModel.ISupportInitialize)(this.admission_table)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView admission_table;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button admit_button;
        private System.Windows.Forms.Button discharge_button;
        private System.Windows.Forms.ComboBox patient_combobox;
        private System.Windows.Forms.Button Insert_button;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox amka_combobox;
        private System.Windows.Forms.Label label3;
    }
}