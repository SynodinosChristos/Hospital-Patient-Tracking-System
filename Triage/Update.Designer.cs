namespace Triage
{
    partial class Update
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
            this.update_table = new System.Windows.Forms.DataGridView();
            this.update_button = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.staff_box = new System.Windows.Forms.TextBox();
            this.level_combobox = new System.Windows.Forms.ComboBox();
            this.notes_box = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.select_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.insert_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.delete_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.amka_box = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.update_table)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // update_table
            // 
            this.update_table.AllowUserToAddRows = false;
            this.update_table.BackgroundColor = System.Drawing.Color.White;
            this.update_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.update_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.update_table.ColumnHeadersVisible = false;
            this.update_table.EnableHeadersVisualStyles = false;
            this.update_table.Location = new System.Drawing.Point(30, 268);
            this.update_table.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.update_table.MultiSelect = false;
            this.update_table.Name = "update_table";
            this.update_table.ReadOnly = true;
            this.update_table.RowHeadersVisible = false;
            this.update_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.update_table.Size = new System.Drawing.Size(934, 295);
            this.update_table.TabIndex = 0;
            this.update_table.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.update_table_CellClick);
            // 
            // update_button
            // 
            this.update_button.BackColor = System.Drawing.Color.SteelBlue;
            this.update_button.FlatAppearance.BorderSize = 0;
            this.update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.update_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.update_button.ForeColor = System.Drawing.Color.White;
            this.update_button.Location = new System.Drawing.Point(382, 192);
            this.update_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.update_button.Name = "update_button";
            this.update_button.Size = new System.Drawing.Size(149, 59);
            this.update_button.TabIndex = 1;
            this.update_button.Text = "Update";
            this.update_button.UseVisualStyleBackColor = false;
            this.update_button.Click += new System.EventHandler(this.update_button_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(92, 44);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "StaffID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(432, 44);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "TriageLevel";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(497, 97);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 24);
            this.label4.TabIndex = 5;
            this.label4.Text = "Notes";
            // 
            // staff_box
            // 
            this.staff_box.BackColor = System.Drawing.Color.Gainsboro;
            this.staff_box.Location = new System.Drawing.Point(231, 47);
            this.staff_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.staff_box.Name = "staff_box";
            this.staff_box.Size = new System.Drawing.Size(151, 23);
            this.staff_box.TabIndex = 6;
            // 
            // level_combobox
            // 
            this.level_combobox.FormattingEnabled = true;
            this.level_combobox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.level_combobox.Location = new System.Drawing.Point(626, 50);
            this.level_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.level_combobox.Name = "level_combobox";
            this.level_combobox.Size = new System.Drawing.Size(216, 23);
            this.level_combobox.TabIndex = 8;
            // 
            // notes_box
            // 
            this.notes_box.Location = new System.Drawing.Point(626, 100);
            this.notes_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.notes_box.Multiline = true;
            this.notes_box.Name = "notes_box";
            this.notes_box.Size = new System.Drawing.Size(299, 130);
            this.notes_box.TabIndex = 9;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(992, 24);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.select_menu,
            this.insert_menu,
            this.delete_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "File";
            // 
            // select_menu
            // 
            this.select_menu.Name = "select_menu";
            this.select_menu.Size = new System.Drawing.Size(107, 22);
            this.select_menu.Text = "Select";
            this.select_menu.Click += new System.EventHandler(this.select_menu_Click);
            // 
            // insert_menu
            // 
            this.insert_menu.Name = "insert_menu";
            this.insert_menu.Size = new System.Drawing.Size(107, 22);
            this.insert_menu.Text = "Insert";
            this.insert_menu.Click += new System.EventHandler(this.insert_menu_Click);
            // 
            // delete_menu
            // 
            this.delete_menu.Name = "delete_menu";
            this.delete_menu.Size = new System.Drawing.Size(107, 22);
            this.delete_menu.Text = "Delete";
            this.delete_menu.Click += new System.EventHandler(this.delete_menu_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label2.Location = new System.Drawing.Point(92, 100);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 24);
            this.label2.TabIndex = 11;
            this.label2.Text = "AMKA";
            // 
            // amka_box
            // 
            this.amka_box.BackColor = System.Drawing.Color.Gainsboro;
            this.amka_box.Location = new System.Drawing.Point(226, 100);
            this.amka_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amka_box.Name = "amka_box";
            this.amka_box.Size = new System.Drawing.Size(206, 23);
            this.amka_box.TabIndex = 12;
            // 
            // Update
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(992, 577);
            this.Controls.Add(this.amka_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.notes_box);
            this.Controls.Add(this.level_combobox);
            this.Controls.Add(this.staff_box);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.update_button);
            this.Controls.Add(this.update_table);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Update";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Update";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Update_FormClosing);
            this.Load += new System.EventHandler(this.Update_Load);
            ((System.ComponentModel.ISupportInitialize)(this.update_table)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView update_table;
        private System.Windows.Forms.Button update_button;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox staff_box;
        private System.Windows.Forms.ComboBox level_combobox;
        private System.Windows.Forms.TextBox notes_box;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem select_menu;
        private System.Windows.Forms.ToolStripMenuItem insert_menu;
        private System.Windows.Forms.ToolStripMenuItem delete_menu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox amka_box;
    }
}