namespace Manishee
{
    partial class frm_backup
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
            this.components = new System.ComponentModel.Container();
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_googledrive = new System.Windows.Forms.Button();
            this.txt_backupflg = new System.Windows.Forms.TextBox();
            this.lbl_process = new System.Windows.Forms.Label();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_backup = new System.Windows.Forms.Button();
            this.lbl_heading = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.lbl_database = new System.Windows.Forms.Label();
            this.txt_database = new System.Windows.Forms.TextBox();
            this.lbl_filename = new System.Windows.Forms.Label();
            this.txt_filename = new System.Windows.Forms.TextBox();
            this.lbl_path = new System.Windows.Forms.Label();
            this.btn_select = new System.Windows.Forms.Button();
            this.txt_path = new System.Windows.Forms.TextBox();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_top.Controls.Add(this.btn_googledrive);
            this.pnl_top.Controls.Add(this.txt_backupflg);
            this.pnl_top.Controls.Add(this.lbl_process);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_backup);
            this.pnl_top.Controls.Add(this.lbl_heading);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1487, 64);
            this.pnl_top.TabIndex = 0;
            // 
            // btn_googledrive
            // 
            this.btn_googledrive.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_googledrive.BackColor = System.Drawing.Color.White;
            this.btn_googledrive.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_googledrive.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_googledrive.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_googledrive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_googledrive.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_googledrive.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_googledrive.Location = new System.Drawing.Point(1033, 12);
            this.btn_googledrive.Margin = new System.Windows.Forms.Padding(4);
            this.btn_googledrive.Name = "btn_googledrive";
            this.btn_googledrive.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_googledrive.Size = new System.Drawing.Size(147, 36);
            this.btn_googledrive.TabIndex = 58;
            this.btn_googledrive.TabStop = false;
            this.btn_googledrive.Text = "       &Google Drive";
            this.btn_googledrive.UseVisualStyleBackColor = false;
            this.btn_googledrive.Click += new System.EventHandler(this.btn_googledrive_Click);
            // 
            // txt_backupflg
            // 
            this.txt_backupflg.Enabled = false;
            this.txt_backupflg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_backupflg.Location = new System.Drawing.Point(556, 16);
            this.txt_backupflg.Margin = new System.Windows.Forms.Padding(4);
            this.txt_backupflg.MaxLength = 100;
            this.txt_backupflg.Name = "txt_backupflg";
            this.txt_backupflg.Size = new System.Drawing.Size(368, 27);
            this.txt_backupflg.TabIndex = 57;
            this.txt_backupflg.Visible = false;
            // 
            // lbl_process
            // 
            this.lbl_process.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_process.AutoSize = true;
            this.lbl_process.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_process.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_process.Location = new System.Drawing.Point(694, 21);
            this.lbl_process.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_process.Name = "lbl_process";
            this.lbl_process.Size = new System.Drawing.Size(0, 20);
            this.lbl_process.TabIndex = 56;
            // 
            // btn_close
            // 
            this.btn_close.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.Image = global::Manishee.Properties.Resources.CloseManishee;
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_close.Location = new System.Drawing.Point(1324, 12);
            this.btn_close.Margin = new System.Windows.Forms.Padding(4);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_close.Size = new System.Drawing.Size(113, 36);
            this.btn_close.TabIndex = 27;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_backup
            // 
            this.btn_backup.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_backup.BackColor = System.Drawing.Color.White;
            this.btn_backup.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_backup.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_backup.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_backup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_backup.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_backup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_backup.Location = new System.Drawing.Point(1188, 12);
            this.btn_backup.Margin = new System.Windows.Forms.Padding(4);
            this.btn_backup.Name = "btn_backup";
            this.btn_backup.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_backup.Size = new System.Drawing.Size(128, 36);
            this.btn_backup.TabIndex = 26;
            this.btn_backup.TabStop = false;
            this.btn_backup.Text = "       &Backup";
            this.btn_backup.UseVisualStyleBackColor = false;
            this.btn_backup.Click += new System.EventHandler(this.btn_backup_Click);
            // 
            // lbl_heading
            // 
            this.lbl_heading.AutoSize = true;
            this.lbl_heading.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_heading.Location = new System.Drawing.Point(29, 16);
            this.lbl_heading.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_heading.Name = "lbl_heading";
            this.lbl_heading.Size = new System.Drawing.Size(81, 28);
            this.lbl_heading.TabIndex = 21;
            this.lbl_heading.Text = "Backup";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_bottom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 703);
            this.pnl_bottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1487, 64);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_body.Controls.Add(this.lbl_database);
            this.pnl_body.Controls.Add(this.txt_database);
            this.pnl_body.Controls.Add(this.lbl_filename);
            this.pnl_body.Controls.Add(this.txt_filename);
            this.pnl_body.Controls.Add(this.lbl_path);
            this.pnl_body.Controls.Add(this.btn_select);
            this.pnl_body.Controls.Add(this.txt_path);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 64);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1487, 639);
            this.pnl_body.TabIndex = 2;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_body_Paint);
            // 
            // lbl_database
            // 
            this.lbl_database.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_database.AutoSize = true;
            this.lbl_database.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_database.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_database.Location = new System.Drawing.Point(30, 168);
            this.lbl_database.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_database.Name = "lbl_database";
            this.lbl_database.Size = new System.Drawing.Size(74, 20);
            this.lbl_database.TabIndex = 80;
            this.lbl_database.Text = "Database";
            // 
            // txt_database
            // 
            this.txt_database.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txt_database.Enabled = false;
            this.txt_database.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_database.Location = new System.Drawing.Point(169, 162);
            this.txt_database.Margin = new System.Windows.Forms.Padding(4);
            this.txt_database.MaxLength = 100;
            this.txt_database.Name = "txt_database";
            this.txt_database.Size = new System.Drawing.Size(368, 27);
            this.txt_database.TabIndex = 79;
            // 
            // lbl_filename
            // 
            this.lbl_filename.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_filename.AutoSize = true;
            this.lbl_filename.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_filename.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_filename.Location = new System.Drawing.Point(30, 99);
            this.lbl_filename.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_filename.Name = "lbl_filename";
            this.lbl_filename.Size = new System.Drawing.Size(72, 20);
            this.lbl_filename.TabIndex = 78;
            this.lbl_filename.Text = "Filename";
            // 
            // txt_filename
            // 
            this.txt_filename.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txt_filename.Enabled = false;
            this.txt_filename.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_filename.Location = new System.Drawing.Point(171, 94);
            this.txt_filename.Margin = new System.Windows.Forms.Padding(4);
            this.txt_filename.MaxLength = 100;
            this.txt_filename.Name = "txt_filename";
            this.txt_filename.Size = new System.Drawing.Size(368, 27);
            this.txt_filename.TabIndex = 77;
            // 
            // lbl_path
            // 
            this.lbl_path.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_path.AutoSize = true;
            this.lbl_path.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_path.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_path.Location = new System.Drawing.Point(30, 35);
            this.lbl_path.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_path.Name = "lbl_path";
            this.lbl_path.Size = new System.Drawing.Size(96, 20);
            this.lbl_path.TabIndex = 76;
            this.lbl_path.Text = "Backup Path";
            // 
            // btn_select
            // 
            this.btn_select.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_select.BackColor = System.Drawing.Color.White;
            this.btn_select.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_select.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_select.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_select.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_select.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_select.Location = new System.Drawing.Point(569, 25);
            this.btn_select.Margin = new System.Windows.Forms.Padding(4);
            this.btn_select.Name = "btn_select";
            this.btn_select.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_select.Size = new System.Drawing.Size(141, 37);
            this.btn_select.TabIndex = 75;
            this.btn_select.TabStop = false;
            this.btn_select.Text = "Select &Folder";
            this.btn_select.UseVisualStyleBackColor = false;
            this.btn_select.Click += new System.EventHandler(this.btn_select_Click);
            // 
            // txt_path
            // 
            this.txt_path.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txt_path.Enabled = false;
            this.txt_path.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_path.Location = new System.Drawing.Point(169, 30);
            this.txt_path.Margin = new System.Windows.Forms.Padding(4);
            this.txt_path.MaxLength = 100;
            this.txt_path.Name = "txt_path";
            this.txt_path.Size = new System.Drawing.Size(368, 27);
            this.txt_path.TabIndex = 2;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this.btn_select;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_backup;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_close;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_googledrive;
            // 
            // frm_backup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1487, 767);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_backup";
            this.Text = "Backup";
            this.Load += new System.EventHandler(this.frm_backup_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label lbl_heading;
        private System.Windows.Forms.TextBox txt_path;
        private System.Windows.Forms.Button btn_select;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Label lbl_path;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_backup;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.Label lbl_filename;
        private System.Windows.Forms.TextBox txt_filename;
        private System.Windows.Forms.Label lbl_database;
        private System.Windows.Forms.TextBox txt_database;
        private System.Windows.Forms.Label lbl_process;
        private System.Windows.Forms.TextBox txt_backupflg;
        private System.Windows.Forms.Button btn_googledrive;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
    }
}