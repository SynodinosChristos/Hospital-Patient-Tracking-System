namespace Triage
{
    partial class Select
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
            this.show_datagridview = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.insert_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.Update_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.delete_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.date_picker = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.show_datagridview)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // show_datagridview
            // 
            this.show_datagridview.AllowUserToAddRows = false;
            this.show_datagridview.BackgroundColor = System.Drawing.Color.White;
            this.show_datagridview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.show_datagridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.show_datagridview.ColumnHeadersVisible = false;
            this.show_datagridview.EnableHeadersVisualStyles = false;
            this.show_datagridview.Location = new System.Drawing.Point(34, 241);
            this.show_datagridview.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.show_datagridview.MultiSelect = false;
            this.show_datagridview.Name = "show_datagridview";
            this.show_datagridview.ReadOnly = true;
            this.show_datagridview.RowHeadersVisible = false;
            this.show_datagridview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.show_datagridview.Size = new System.Drawing.Size(896, 300);
            this.show_datagridview.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(964, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.insert_menu,
            this.Update_menu,
            this.delete_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "File";
            // 
            // insert_menu
            // 
            this.insert_menu.Name = "insert_menu";
            this.insert_menu.Size = new System.Drawing.Size(180, 22);
            this.insert_menu.Text = "Insert";
            this.insert_menu.Click += new System.EventHandler(this.insert_menu_Click);
            // 
            // Update_menu
            // 
            this.Update_menu.Name = "Update_menu";
            this.Update_menu.Size = new System.Drawing.Size(180, 22);
            this.Update_menu.Text = "Update";
            this.Update_menu.Click += new System.EventHandler(this.Update_menu_Click);
            // 
            // delete_menu
            // 
            this.delete_menu.Name = "delete_menu";
            this.delete_menu.Size = new System.Drawing.Size(180, 22);
            this.delete_menu.Text = "Delete";
            this.delete_menu.Click += new System.EventHandler(this.delete_menu_Click);
            // 
            // date_picker
            // 
            this.date_picker.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.date_picker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.date_picker.Location = new System.Drawing.Point(384, 140);
            this.date_picker.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.date_picker.Name = "date_picker";
            this.date_picker.Size = new System.Drawing.Size(193, 26);
            this.date_picker.TabIndex = 3;
            this.date_picker.Value = new System.DateTime(2025, 12, 24, 11, 59, 29, 0);
            this.date_picker.ValueChanged += new System.EventHandler(this.date_picker_ValueChanged);
            // 
            // Select
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(964, 555);
            this.Controls.Add(this.date_picker);
            this.Controls.Add(this.show_datagridview);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Select";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Select_FormClosing);
            this.Load += new System.EventHandler(this.Select_Load);
            ((System.ComponentModel.ISupportInitialize)(this.show_datagridview)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView show_datagridview;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem insert_menu;
        private System.Windows.Forms.ToolStripMenuItem Update_menu;
        private System.Windows.Forms.ToolStripMenuItem delete_menu;
        private System.Windows.Forms.DateTimePicker date_picker;
    }
}