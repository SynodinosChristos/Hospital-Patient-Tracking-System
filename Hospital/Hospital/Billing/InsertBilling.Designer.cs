namespace Hospital
{
    partial class InsertBilling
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
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.id_combobox = new System.Windows.Forms.ComboBox();
            this.amount_numeric = new System.Windows.Forms.NumericUpDown();
            this.dueDate_picker = new System.Windows.Forms.DateTimePicker();
            this.paidAt_picker = new System.Windows.Forms.DateTimePicker();
            this.Insert_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.amount_numeric)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(126, 141);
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
            this.label2.Location = new System.Drawing.Point(122, 213);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Amount";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(126, 294);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Due Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label5.Location = new System.Drawing.Point(126, 384);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Paid At";
            // 
            // id_combobox
            // 
            this.id_combobox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_combobox.FormattingEnabled = true;
            this.id_combobox.Location = new System.Drawing.Point(346, 144);
            this.id_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_combobox.Name = "id_combobox";
            this.id_combobox.Size = new System.Drawing.Size(286, 25);
            this.id_combobox.TabIndex = 5;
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
            this.amount_numeric.Location = new System.Drawing.Point(346, 218);
            this.amount_numeric.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amount_numeric.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.amount_numeric.Name = "amount_numeric";
            this.amount_numeric.Size = new System.Drawing.Size(286, 25);
            this.amount_numeric.TabIndex = 6;
            this.amount_numeric.ThousandsSeparator = true;
            // 
            // dueDate_picker
            // 
            this.dueDate_picker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.dueDate_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dueDate_picker.Location = new System.Drawing.Point(346, 299);
            this.dueDate_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dueDate_picker.Name = "dueDate_picker";
            this.dueDate_picker.Size = new System.Drawing.Size(286, 25);
            this.dueDate_picker.TabIndex = 8;
            // 
            // paidAt_picker
            // 
            this.paidAt_picker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.paidAt_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.paidAt_picker.Location = new System.Drawing.Point(346, 389);
            this.paidAt_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.paidAt_picker.Name = "paidAt_picker";
            this.paidAt_picker.ShowCheckBox = true;
            this.paidAt_picker.Size = new System.Drawing.Size(286, 25);
            this.paidAt_picker.TabIndex = 9;
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(766, 369);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(117, 45);
            this.Insert_button.TabIndex = 10;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // InsertBilling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1007, 577);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.paidAt_picker);
            this.Controls.Add(this.dueDate_picker);
            this.Controls.Add(this.amount_numeric);
            this.Controls.Add(this.id_combobox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "InsertBilling";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "InsertBilling";
            this.Load += new System.EventHandler(this.InsertBilling_Load);
            ((System.ComponentModel.ISupportInitialize)(this.amount_numeric)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox id_combobox;
        private System.Windows.Forms.NumericUpDown amount_numeric;
        private System.Windows.Forms.DateTimePicker dueDate_picker;
        private System.Windows.Forms.DateTimePicker paidAt_picker;
        private System.Windows.Forms.Button Insert_button;
    }
}