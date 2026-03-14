namespace Hospital
{
    partial class UpdateBilling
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
            this.amount_numeric = new System.Windows.Forms.NumericUpDown();
            this.dueDate_picker = new System.Windows.Forms.DateTimePicker();
            this.paidAt_picker = new System.Windows.Forms.DateTimePicker();
            this.admission_combobox = new System.Windows.Forms.ComboBox();
            this.Update_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.amount_numeric)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(164, 85);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(164, 165);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Amount";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(160, 246);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Due Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(160, 332);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Paid At";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label5.Location = new System.Drawing.Point(160, 414);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Admission";
            // 
            // id_box
            // 
            this.id_box.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_box.Location = new System.Drawing.Point(399, 90);
            this.id_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_box.Name = "id_box";
            this.id_box.Size = new System.Drawing.Size(263, 25);
            this.id_box.TabIndex = 5;
            // 
            // amount_numeric
            // 
            this.amount_numeric.DecimalPlaces = 2;
            this.amount_numeric.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.amount_numeric.Increment = new decimal(new int[] {
            10,
            0,
            0,
            131072});
            this.amount_numeric.Location = new System.Drawing.Point(399, 170);
            this.amount_numeric.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amount_numeric.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.amount_numeric.Name = "amount_numeric";
            this.amount_numeric.Size = new System.Drawing.Size(264, 25);
            this.amount_numeric.TabIndex = 6;
            this.amount_numeric.ThousandsSeparator = true;
            // 
            // dueDate_picker
            // 
            this.dueDate_picker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.dueDate_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dueDate_picker.Location = new System.Drawing.Point(399, 250);
            this.dueDate_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dueDate_picker.Name = "dueDate_picker";
            this.dueDate_picker.Size = new System.Drawing.Size(263, 25);
            this.dueDate_picker.TabIndex = 7;
            // 
            // paidAt_picker
            // 
            this.paidAt_picker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.paidAt_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.paidAt_picker.Location = new System.Drawing.Point(399, 337);
            this.paidAt_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.paidAt_picker.Name = "paidAt_picker";
            this.paidAt_picker.ShowCheckBox = true;
            this.paidAt_picker.Size = new System.Drawing.Size(263, 25);
            this.paidAt_picker.TabIndex = 8;
            // 
            // admission_combobox
            // 
            this.admission_combobox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.admission_combobox.FormattingEnabled = true;
            this.admission_combobox.Location = new System.Drawing.Point(399, 418);
            this.admission_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.admission_combobox.Name = "admission_combobox";
            this.admission_combobox.Size = new System.Drawing.Size(263, 25);
            this.admission_combobox.TabIndex = 9;
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(799, 387);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(132, 47);
            this.Update_button.TabIndex = 10;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // UpdateBilling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1008, 587);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.admission_combobox);
            this.Controls.Add(this.paidAt_picker);
            this.Controls.Add(this.dueDate_picker);
            this.Controls.Add(this.amount_numeric);
            this.Controls.Add(this.id_box);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "UpdateBilling";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UpdateBilling";
            this.Load += new System.EventHandler(this.UpdateBilling_Load);
            ((System.ComponentModel.ISupportInitialize)(this.amount_numeric)).EndInit();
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
        private System.Windows.Forms.NumericUpDown amount_numeric;
        private System.Windows.Forms.DateTimePicker dueDate_picker;
        private System.Windows.Forms.DateTimePicker paidAt_picker;
        private System.Windows.Forms.ComboBox admission_combobox;
        private System.Windows.Forms.Button Update_button;
    }
}