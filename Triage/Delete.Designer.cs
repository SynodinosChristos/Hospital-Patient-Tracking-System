namespace Triage
{
    partial class Delete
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
            this.delete_table = new System.Windows.Forms.DataGridView();
            this.delete_button = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.select_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.insert_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.update_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.date_picker = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.delete_table)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // delete_table
            // 
            this.delete_table.AllowUserToAddRows = false;
            this.delete_table.BackgroundColor = System.Drawing.Color.White;
            this.delete_table.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.delete_table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.delete_table.ColumnHeadersVisible = false;
            this.delete_table.EnableHeadersVisualStyles = false;
            this.delete_table.Location = new System.Drawing.Point(28, 261);
            this.delete_table.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.delete_table.MultiSelect = false;
            this.delete_table.Name = "delete_table";
            this.delete_table.ReadOnly = true;
            this.delete_table.RowHeadersVisible = false;
            this.delete_table.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.delete_table.Size = new System.Drawing.Size(941, 306);
            this.delete_table.TabIndex = 0;
            this.delete_table.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.delete_table_CellClick);
            // 
            // delete_button
            // 
            this.delete_button.BackColor = System.Drawing.Color.IndianRed;
            this.delete_button.FlatAppearance.BorderSize = 0;
            this.delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_button.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.delete_button.ForeColor = System.Drawing.Color.White;
            this.delete_button.Location = new System.Drawing.Point(421, 182);
            this.delete_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.delete_button.Name = "delete_button";
            this.delete_button.Size = new System.Drawing.Size(144, 55);
            this.delete_button.TabIndex = 1;
            this.delete_button.Text = "Delete";
            this.delete_button.UseVisualStyleBackColor = false;
            this.delete_button.Click += new System.EventHandler(this.delete_button_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1000, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.select_menu,
            this.insert_menu,
            this.update_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "File";
            // 
            // select_menu
            // 
            this.select_menu.Name = "select_menu";
            this.select_menu.Size = new System.Drawing.Size(112, 22);
            this.select_menu.Text = "Select";
            this.select_menu.Click += new System.EventHandler(this.select_menu_Click);
            // 
            // insert_menu
            // 
            this.insert_menu.Name = "insert_menu";
            this.insert_menu.Size = new System.Drawing.Size(112, 22);
            this.insert_menu.Text = "Insert";
            this.insert_menu.Click += new System.EventHandler(this.insert_menu_Click);
            // 
            // update_menu
            // 
            this.update_menu.Name = "update_menu";
            this.update_menu.Size = new System.Drawing.Size(112, 22);
            this.update_menu.Text = "Update";
            this.update_menu.Click += new System.EventHandler(this.update_menu_Click);
            // 
            // date_picker
            // 
            this.date_picker.CalendarFont = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.date_picker.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.date_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.date_picker.Location = new System.Drawing.Point(373, 91);
            this.date_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.date_picker.Name = "date_picker";
            this.date_picker.Size = new System.Drawing.Size(236, 25);
            this.date_picker.TabIndex = 4;
            this.date_picker.Value = new System.DateTime(2025, 12, 26, 12, 28, 1, 0);
            this.date_picker.ValueChanged += new System.EventHandler(this.date_picker_ValueChanged);
            // 
            // Delete
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1000, 580);
            this.Controls.Add(this.date_picker);
            this.Controls.Add(this.delete_button);
            this.Controls.Add(this.delete_table);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Delete";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Delete";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Delete_FormClosing);
            this.Load += new System.EventHandler(this.Delete_Load);
            ((System.ComponentModel.ISupportInitialize)(this.delete_table)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView delete_table;
        private System.Windows.Forms.Button delete_button;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem select_menu;
        private System.Windows.Forms.ToolStripMenuItem insert_menu;
        private System.Windows.Forms.ToolStripMenuItem update_menu;
        private System.Windows.Forms.DateTimePicker date_picker;
    }
}