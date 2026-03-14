namespace Triage
{
    partial class Insert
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
            this.label5 = new System.Windows.Forms.Label();
            this.triage_combobox = new System.Windows.Forms.ComboBox();
            this.amka_box = new System.Windows.Forms.TextBox();
            this.notes_box = new System.Windows.Forms.TextBox();
            this.insert_button = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.select_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.update_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.delete_menu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label1.Location = new System.Drawing.Point(267, 123);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "AMKA";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label3.Location = new System.Drawing.Point(206, 204);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "TriageLevel";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label4.Location = new System.Drawing.Point(272, 282);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "Notes";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.label5.Location = new System.Drawing.Point(441, 54);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Insert";
            // 
            // triage_combobox
            // 
            this.triage_combobox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.triage_combobox.FormattingEnabled = true;
            this.triage_combobox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.triage_combobox.Location = new System.Drawing.Point(447, 207);
            this.triage_combobox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.triage_combobox.Name = "triage_combobox";
            this.triage_combobox.Size = new System.Drawing.Size(172, 28);
            this.triage_combobox.TabIndex = 7;
            // 
            // amka_box
            // 
            this.amka_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.amka_box.Location = new System.Drawing.Point(447, 127);
            this.amka_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.amka_box.Name = "amka_box";
            this.amka_box.Size = new System.Drawing.Size(414, 26);
            this.amka_box.TabIndex = 8;
            // 
            // notes_box
            // 
            this.notes_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.notes_box.Location = new System.Drawing.Point(447, 285);
            this.notes_box.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.notes_box.Multiline = true;
            this.notes_box.Name = "notes_box";
            this.notes_box.Size = new System.Drawing.Size(414, 110);
            this.notes_box.TabIndex = 10;
            // 
            // insert_button
            // 
            this.insert_button.BackColor = System.Drawing.Color.SeaGreen;
            this.insert_button.FlatAppearance.BorderSize = 0;
            this.insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.insert_button.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.insert_button.ForeColor = System.Drawing.Color.White;
            this.insert_button.Location = new System.Drawing.Point(412, 432);
            this.insert_button.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.insert_button.Name = "insert_button";
            this.insert_button.Size = new System.Drawing.Size(131, 39);
            this.insert_button.TabIndex = 11;
            this.insert_button.Text = "Insert";
            this.insert_button.UseVisualStyleBackColor = false;
            this.insert_button.Click += new System.EventHandler(this.insert_button_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(979, 24);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.select_menu,
            this.update_menu,
            this.delete_menu});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(37, 20);
            this.toolStripMenuItem1.Text = "File";
            // 
            // select_menu
            // 
            this.select_menu.Name = "select_menu";
            this.select_menu.Size = new System.Drawing.Size(180, 22);
            this.select_menu.Text = "Select";
            this.select_menu.Click += new System.EventHandler(this.select_menu_Click);
            // 
            // update_menu
            // 
            this.update_menu.Name = "update_menu";
            this.update_menu.Size = new System.Drawing.Size(180, 22);
            this.update_menu.Text = "Update";
            this.update_menu.Click += new System.EventHandler(this.update_menu_Click);
            // 
            // delete_menu
            // 
            this.delete_menu.Name = "delete_menu";
            this.delete_menu.Size = new System.Drawing.Size(180, 22);
            this.delete_menu.Text = "Delete";
            this.delete_menu.Click += new System.EventHandler(this.delete_menu_Click);
            // 
            // Insert
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(979, 560);
            this.Controls.Add(this.insert_button);
            this.Controls.Add(this.notes_box);
            this.Controls.Add(this.amka_box);
            this.Controls.Add(this.triage_combobox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(161)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Insert";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Insert";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Insert_FormClosing);
            this.Load += new System.EventHandler(this.Insert_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox triage_combobox;
        private System.Windows.Forms.TextBox amka_box;
        private System.Windows.Forms.TextBox notes_box;
        private System.Windows.Forms.Button insert_button;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem select_menu;
        private System.Windows.Forms.ToolStripMenuItem update_menu;
        private System.Windows.Forms.ToolStripMenuItem delete_menu;
    }
}