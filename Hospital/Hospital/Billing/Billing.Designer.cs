namespace Hospital
{
    partial class Billing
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
            this.Delete_button = new System.Windows.Forms.Button();
            this.Update_button = new System.Windows.Forms.Button();
            this.Insert_button = new System.Windows.Forms.Button();
            this.Search_button = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.amka_combobox = new System.Windows.Forms.ComboBox();
            this.id_combobox = new System.Windows.Forms.ComboBox();
            this.bill_table = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.History_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Results_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Consultations_menu = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.bill_table)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Delete_button
            // 
            this.Delete_button.BackColor = System.Drawing.Color.IndianRed;
            this.Delete_button.FlatAppearance.BorderSize = 0;
            this.Delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Delete_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Delete_button.ForeColor = System.Drawing.Color.White;
            this.Delete_button.Location = new System.Drawing.Point(639, 167);
            this.Delete_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Delete_button.Name = "Delete_button";
            this.Delete_button.Size = new System.Drawing.Size(128, 40);
            this.Delete_button.TabIndex = 31;
            this.Delete_button.Text = "Delete";
            this.Delete_button.UseVisualStyleBackColor = false;
            this.Delete_button.Click += new System.EventHandler(this.Delete_button_Click);
            // 
            // Update_button
            // 
            this.Update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.Update_button.FlatAppearance.BorderSize = 0;
            this.Update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Update_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Update_button.ForeColor = System.Drawing.Color.White;
            this.Update_button.Location = new System.Drawing.Point(411, 167);
            this.Update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(128, 40);
            this.Update_button.TabIndex = 30;
            this.Update_button.Text = "Update";
            this.Update_button.UseVisualStyleBackColor = false;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // Insert_button
            // 
            this.Insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.Insert_button.FlatAppearance.BorderSize = 0;
            this.Insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Insert_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Insert_button.ForeColor = System.Drawing.Color.White;
            this.Insert_button.Location = new System.Drawing.Point(539, 59);
            this.Insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Insert_button.Name = "Insert_button";
            this.Insert_button.Size = new System.Drawing.Size(134, 38);
            this.Insert_button.TabIndex = 29;
            this.Insert_button.Text = "Insert";
            this.Insert_button.UseVisualStyleBackColor = false;
            this.Insert_button.Click += new System.EventHandler(this.Insert_button_Click);
            // 
            // Search_button
            // 
            this.Search_button.BackColor = System.Drawing.Color.DimGray;
            this.Search_button.FlatAppearance.BorderSize = 0;
            this.Search_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Search_button.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.Search_button.ForeColor = System.Drawing.Color.White;
            this.Search_button.Location = new System.Drawing.Point(176, 167);
            this.Search_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Search_button.Name = "Search_button";
            this.Search_button.Size = new System.Drawing.Size(128, 40);
            this.Search_button.TabIndex = 28;
            this.Search_button.Text = "Search";
            this.Search_button.UseVisualStyleBackColor = false;
            this.Search_button.Click += new System.EventHandler(this.Search_button_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(61, 95);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 20);
            this.label2.TabIndex = 27;
            this.label2.Text = "AMKA";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(61, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 26;
            this.label1.Text = "PatientID";
            // 
            // amka_combobox
            // 
            this.amka_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.amka_combobox.FormattingEnabled = true;
            this.amka_combobox.Location = new System.Drawing.Point(176, 91);
            this.amka_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amka_combobox.Name = "amka_combobox";
            this.amka_combobox.Size = new System.Drawing.Size(209, 23);
            this.amka_combobox.TabIndex = 25;
            // 
            // id_combobox
            // 
            this.id_combobox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.id_combobox.FormattingEnabled = true;
            this.id_combobox.Location = new System.Drawing.Point(176, 37);
            this.id_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.id_combobox.Name = "id_combobox";
            this.id_combobox.Size = new System.Drawing.Size(209, 23);
            this.id_combobox.TabIndex = 24;
            // 
            // bill_table
            // 
            this.bill_table.AllowUserToAddRows = false;
            this.bill_table.BackgroundColor = System.Drawing.Color.White;
            this.bill_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.bill_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bill_table.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bill_table.EnableHeadersVisualStyles = false;
            this.bill_table.Location = new System.Drawing.Point(0, 227);
            this.bill_table.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.bill_table.MultiSelect = false;
            this.bill_table.Name = "bill_table";
            this.bill_table.ReadOnly = true;
            this.bill_table.RowHeadersVisible = false;
            this.bill_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.bill_table.Size = new System.Drawing.Size(1008, 293);
            this.bill_table.TabIndex = 23;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1008, 24);
            this.menuStrip1.TabIndex = 32;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.History_menu,
            this.Results_menu,
            this.Consultations_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "File";
            // 
            // History_menu
            // 
            this.History_menu.Name = "History_menu";
            this.History_menu.Size = new System.Drawing.Size(157, 22);
            this.History_menu.Text = "Medical History";
            this.History_menu.Click += new System.EventHandler(this.History_menu_Click);
            // 
            // Results_menu
            // 
            this.Results_menu.Name = "Results_menu";
            this.Results_menu.Size = new System.Drawing.Size(157, 22);
            this.Results_menu.Text = "Lab Results";
            this.Results_menu.Click += new System.EventHandler(this.Results_menu_Click);
            // 
            // Consultations_menu
            // 
            this.Consultations_menu.Name = "Consultations_menu";
            this.Consultations_menu.Size = new System.Drawing.Size(157, 22);
            this.Consultations_menu.Text = "Consultations";
            this.Consultations_menu.Click += new System.EventHandler(this.Consultations_menu_Click);
            // 
            // Billing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1008, 520);
            this.Controls.Add(this.Delete_button);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.Insert_button);
            this.Controls.Add(this.Search_button);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.amka_combobox);
            this.Controls.Add(this.id_combobox);
            this.Controls.Add(this.bill_table);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Billing";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billing";
            this.Load += new System.EventHandler(this.Billing_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bill_table)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Delete_button;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.Button Insert_button;
        private System.Windows.Forms.Button Search_button;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox amka_combobox;
        private System.Windows.Forms.ComboBox id_combobox;
        private System.Windows.Forms.DataGridView bill_table;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem History_menu;
        private System.Windows.Forms.ToolStripMenuItem Results_menu;
        private System.Windows.Forms.ToolStripMenuItem Consultations_menu;
    }
}