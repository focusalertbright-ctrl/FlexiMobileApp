namespace Manishee
{
    partial class frm_restore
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
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_restore = new System.Windows.Forms.Button();
            this.lbl_head = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.lbl_compname = new System.Windows.Forms.Label();
            this.txt_company = new System.Windows.Forms.TextBox();
            this.ldf_location = new System.Windows.Forms.Label();
            this.txt_ldflocation = new System.Windows.Forms.TextBox();
            this.lbl_mdflocation = new System.Windows.Forms.Label();
            this.txt_mdflocation = new System.Windows.Forms.TextBox();
            this.lbl_database = new System.Windows.Forms.Label();
            this.txt_database = new System.Windows.Forms.TextBox();
            this.lbl_path = new System.Windows.Forms.Label();
            this.btn_select = new System.Windows.Forms.Button();
            this.txt_path = new System.Windows.Forms.TextBox();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.lbl_process = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_top.Controls.Add(this.lbl_process);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_restore);
            this.pnl_top.Controls.Add(this.lbl_head);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 53);
            this.pnl_top.TabIndex = 0;
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.Image = global::Manishee.Properties.Resources.CloseManishee;
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_close.Location = new System.Drawing.Point(1015, 10);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 29;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_restore
            // 
            this.btn_restore.BackColor = System.Drawing.Color.White;
            this.btn_restore.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_restore.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_restore.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_restore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_restore.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_restore.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_restore.Location = new System.Drawing.Point(913, 10);
            this.btn_restore.Name = "btn_restore";
            this.btn_restore.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_restore.Size = new System.Drawing.Size(96, 29);
            this.btn_restore.TabIndex = 28;
            this.btn_restore.TabStop = false;
            this.btn_restore.Text = "       &Restore";
            this.btn_restore.UseVisualStyleBackColor = false;
            this.btn_restore.Click += new System.EventHandler(this.btn_restore_Click);
            // 
            // lbl_head
            // 
            this.lbl_head.AutoSize = true;
            this.lbl_head.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_head.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_head.Location = new System.Drawing.Point(23, 16);
            this.lbl_head.Name = "lbl_head";
            this.lbl_head.Size = new System.Drawing.Size(67, 21);
            this.lbl_head.TabIndex = 27;
            this.lbl_head.Text = "Restore";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_bottom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 513);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1115, 53);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_body.Controls.Add(this.lbl_compname);
            this.pnl_body.Controls.Add(this.txt_company);
            this.pnl_body.Controls.Add(this.ldf_location);
            this.pnl_body.Controls.Add(this.txt_ldflocation);
            this.pnl_body.Controls.Add(this.lbl_mdflocation);
            this.pnl_body.Controls.Add(this.txt_mdflocation);
            this.pnl_body.Controls.Add(this.lbl_database);
            this.pnl_body.Controls.Add(this.txt_database);
            this.pnl_body.Controls.Add(this.lbl_path);
            this.pnl_body.Controls.Add(this.btn_select);
            this.pnl_body.Controls.Add(this.txt_path);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 53);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1115, 460);
            this.pnl_body.TabIndex = 2;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_body_Paint);
            // 
            // lbl_compname
            // 
            this.lbl_compname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_compname.AutoSize = true;
            this.lbl_compname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_compname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_compname.Location = new System.Drawing.Point(24, 254);
            this.lbl_compname.Name = "lbl_compname";
            this.lbl_compname.Size = new System.Drawing.Size(94, 15);
            this.lbl_compname.TabIndex = 95;
            this.lbl_compname.Text = "Company Name";
            // 
            // txt_company
            // 
            this.txt_company.Enabled = false;
            this.txt_company.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_company.Location = new System.Drawing.Point(168, 251);
            this.txt_company.MaxLength = 100;
            this.txt_company.Name = "txt_company";
            this.txt_company.Size = new System.Drawing.Size(277, 23);
            this.txt_company.TabIndex = 94;
            // 
            // ldf_location
            // 
            this.ldf_location.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ldf_location.AutoSize = true;
            this.ldf_location.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ldf_location.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.ldf_location.Location = new System.Drawing.Point(24, 197);
            this.ldf_location.Name = "ldf_location";
            this.ldf_location.Size = new System.Drawing.Size(78, 15);
            this.ldf_location.TabIndex = 93;
            this.ldf_location.Text = "LDF Location";
            // 
            // txt_ldflocation
            // 
            this.txt_ldflocation.Enabled = false;
            this.txt_ldflocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ldflocation.Location = new System.Drawing.Point(168, 194);
            this.txt_ldflocation.MaxLength = 100;
            this.txt_ldflocation.Name = "txt_ldflocation";
            this.txt_ldflocation.Size = new System.Drawing.Size(277, 23);
            this.txt_ldflocation.TabIndex = 92;
            // 
            // lbl_mdflocation
            // 
            this.lbl_mdflocation.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_mdflocation.AutoSize = true;
            this.lbl_mdflocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mdflocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_mdflocation.Location = new System.Drawing.Point(24, 138);
            this.lbl_mdflocation.Name = "lbl_mdflocation";
            this.lbl_mdflocation.Size = new System.Drawing.Size(83, 15);
            this.lbl_mdflocation.TabIndex = 91;
            this.lbl_mdflocation.Text = "MDF Location";
            // 
            // txt_mdflocation
            // 
            this.txt_mdflocation.Enabled = false;
            this.txt_mdflocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mdflocation.Location = new System.Drawing.Point(168, 135);
            this.txt_mdflocation.MaxLength = 100;
            this.txt_mdflocation.Name = "txt_mdflocation";
            this.txt_mdflocation.Size = new System.Drawing.Size(277, 23);
            this.txt_mdflocation.TabIndex = 90;
            // 
            // lbl_database
            // 
            this.lbl_database.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_database.AutoSize = true;
            this.lbl_database.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_database.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_database.Location = new System.Drawing.Point(24, 87);
            this.lbl_database.Name = "lbl_database";
            this.lbl_database.Size = new System.Drawing.Size(58, 15);
            this.lbl_database.TabIndex = 85;
            this.lbl_database.Text = "Database";
            // 
            // txt_database
            // 
            this.txt_database.Enabled = false;
            this.txt_database.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_database.Location = new System.Drawing.Point(168, 84);
            this.txt_database.MaxLength = 100;
            this.txt_database.Name = "txt_database";
            this.txt_database.Size = new System.Drawing.Size(277, 23);
            this.txt_database.TabIndex = 84;
            // 
            // lbl_path
            // 
            this.lbl_path.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_path.AutoSize = true;
            this.lbl_path.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_path.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_path.Location = new System.Drawing.Point(24, 33);
            this.lbl_path.Name = "lbl_path";
            this.lbl_path.Size = new System.Drawing.Size(79, 15);
            this.lbl_path.TabIndex = 83;
            this.lbl_path.Text = "Restore Path";
            // 
            // btn_select
            // 
            this.btn_select.BackColor = System.Drawing.Color.White;
            this.btn_select.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_select.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_select.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_select.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_select.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_select.Location = new System.Drawing.Point(468, 26);
            this.btn_select.Name = "btn_select";
            this.btn_select.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_select.Size = new System.Drawing.Size(106, 30);
            this.btn_select.TabIndex = 82;
            this.btn_select.TabStop = false;
            this.btn_select.Text = "Select &File";
            this.btn_select.UseVisualStyleBackColor = false;
            this.btn_select.Click += new System.EventHandler(this.btn_select_Click);
            // 
            // txt_path
            // 
            this.txt_path.Enabled = false;
            this.txt_path.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_path.Location = new System.Drawing.Point(168, 30);
            this.txt_path.MaxLength = 100;
            this.txt_path.Name = "txt_path";
            this.txt_path.Size = new System.Drawing.Size(277, 23);
            this.txt_path.TabIndex = 81;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this.btn_select;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_restore;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_close;
            // 
            // lbl_process
            // 
            this.lbl_process.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_process.AutoSize = true;
            this.lbl_process.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_process.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_process.Location = new System.Drawing.Point(491, 17);
            this.lbl_process.Name = "lbl_process";
            this.lbl_process.Size = new System.Drawing.Size(0, 15);
            this.lbl_process.TabIndex = 55;
            // 
            // frm_restore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 566);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_restore";
            this.Text = "frm_restore";
            this.Load += new System.EventHandler(this.frm_restore_Load);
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
        private System.Windows.Forms.Label lbl_head;
        private System.Windows.Forms.Label lbl_database;
        private System.Windows.Forms.TextBox txt_database;
        private System.Windows.Forms.Label lbl_path;
        private System.Windows.Forms.Button btn_select;
        private System.Windows.Forms.TextBox txt_path;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_restore;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Label ldf_location;
        private System.Windows.Forms.TextBox txt_ldflocation;
        private System.Windows.Forms.Label lbl_mdflocation;
        private System.Windows.Forms.TextBox txt_mdflocation;
        private System.Windows.Forms.Label lbl_compname;
        private System.Windows.Forms.TextBox txt_company;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label lbl_process;
    }
}