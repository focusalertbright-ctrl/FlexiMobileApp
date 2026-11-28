namespace Manishee
{
    partial class frm_emailprintsettings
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
            this.pnl_head = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_email = new System.Windows.Forms.Label();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.com_vind = new System.Windows.Forms.ComboBox();
            this.lbl_currname = new System.Windows.Forms.Label();
            this.chk_active = new System.Windows.Forms.CheckBox();
            this.txt_code = new System.Windows.Forms.TextBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.txt_googledrive = new System.Windows.Forms.TextBox();
            this.lbl_googledrive = new System.Windows.Forms.Label();
            this.pnl_head.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.txt_mid);
            this.pnl_head.Controls.Add(this.lbl_email);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(1143, 65);
            this.pnl_head.TabIndex = 1;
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
            this.btn_close.Location = new System.Drawing.Point(1015, 11);
            this.btn_close.Margin = new System.Windows.Forms.Padding(4);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_close.Size = new System.Drawing.Size(113, 36);
            this.btn_close.TabIndex = 97;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_save.Location = new System.Drawing.Point(894, 11);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_save.Size = new System.Drawing.Size(113, 36);
            this.btn_save.TabIndex = 94;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(210, 20);
            this.txt_mid.Margin = new System.Windows.Forms.Padding(4);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(52, 27);
            this.txt_mid.TabIndex = 93;
            this.txt_mid.Visible = false;
            // 
            // lbl_email
            // 
            this.lbl_email.AutoSize = true;
            this.lbl_email.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_email.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_email.Location = new System.Drawing.Point(9, 16);
            this.lbl_email.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_email.Name = "lbl_email";
            this.lbl_email.Size = new System.Drawing.Size(199, 28);
            this.lbl_email.TabIndex = 92;
            this.lbl_email.Text = "Email Print Settings";
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.txt_googledrive);
            this.pnl_center.Controls.Add(this.lbl_googledrive);
            this.pnl_center.Controls.Add(this.com_vind);
            this.pnl_center.Controls.Add(this.lbl_currname);
            this.pnl_center.Controls.Add(this.chk_active);
            this.pnl_center.Controls.Add(this.txt_code);
            this.pnl_center.Controls.Add(this.lbl_code);
            this.pnl_center.Controls.Add(this.txt_name);
            this.pnl_center.Controls.Add(this.lbl_name);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 65);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1143, 452);
            this.pnl_center.TabIndex = 2;
            // 
            // com_vind
            // 
            this.com_vind.FormattingEnabled = true;
            this.com_vind.Location = new System.Drawing.Point(144, 24);
            this.com_vind.Margin = new System.Windows.Forms.Padding(4);
            this.com_vind.Name = "com_vind";
            this.com_vind.Size = new System.Drawing.Size(368, 24);
            this.com_vind.TabIndex = 80;
            this.com_vind.Leave += new System.EventHandler(this.com_vind_Leave);
            // 
            // lbl_currname
            // 
            this.lbl_currname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currname.AutoSize = true;
            this.lbl_currname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currname.Location = new System.Drawing.Point(13, 28);
            this.lbl_currname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_currname.Name = "lbl_currname";
            this.lbl_currname.Size = new System.Drawing.Size(112, 20);
            this.lbl_currname.TabIndex = 79;
            this.lbl_currname.Text = "Voucher Name";
            // 
            // chk_active
            // 
            this.chk_active.AutoSize = true;
            this.chk_active.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_active.Checked = true;
            this.chk_active.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_active.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_active.FlatAppearance.BorderSize = 2;
            this.chk_active.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_active.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_active.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_active.ForeColor = System.Drawing.Color.White;
            this.chk_active.Location = new System.Drawing.Point(144, 203);
            this.chk_active.Margin = new System.Windows.Forms.Padding(4);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(68, 24);
            this.chk_active.TabIndex = 40;
            this.chk_active.Text = "Active";
            this.chk_active.UseVisualStyleBackColor = false;
            // 
            // txt_code
            // 
            this.txt_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_code.Location = new System.Drawing.Point(144, 112);
            this.txt_code.Margin = new System.Windows.Forms.Padding(4);
            this.txt_code.Name = "txt_code";
            this.txt_code.Size = new System.Drawing.Size(368, 27);
            this.txt_code.TabIndex = 2;
            // 
            // lbl_code
            // 
            this.lbl_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code.AutoSize = true;
            this.lbl_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code.Location = new System.Drawing.Point(16, 119);
            this.lbl_code.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(76, 20);
            this.lbl_code.TabIndex = 39;
            this.lbl_code.Text = "Password";
            // 
            // txt_name
            // 
            this.txt_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name.Location = new System.Drawing.Point(144, 67);
            this.txt_name.Margin = new System.Windows.Forms.Padding(4);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(368, 27);
            this.txt_name.TabIndex = 1;
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(13, 70);
            this.lbl_name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(80, 20);
            this.lbl_name.TabIndex = 38;
            this.lbl_name.Text = "Username";
            // 
            // txt_googledrive
            // 
            this.txt_googledrive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_googledrive.Location = new System.Drawing.Point(144, 158);
            this.txt_googledrive.Margin = new System.Windows.Forms.Padding(4);
            this.txt_googledrive.Name = "txt_googledrive";
            this.txt_googledrive.Size = new System.Drawing.Size(368, 27);
            this.txt_googledrive.TabIndex = 81;
            // 
            // lbl_googledrive
            // 
            this.lbl_googledrive.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_googledrive.AutoSize = true;
            this.lbl_googledrive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_googledrive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_googledrive.Location = new System.Drawing.Point(16, 165);
            this.lbl_googledrive.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_googledrive.Name = "lbl_googledrive";
            this.lbl_googledrive.Size = new System.Drawing.Size(100, 20);
            this.lbl_googledrive.TabIndex = 82;
            this.lbl_googledrive.Text = "Google Drive";
            // 
            // frm_emailprintsettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1143, 517);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_emailprintsettings";
            this.Text = "frm_emailprintsettings";
            this.Load += new System.EventHandler(this.frm_emailprintsettings_Load);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_email;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.ComboBox com_vind;
        private System.Windows.Forms.Label lbl_currname;
        private System.Windows.Forms.CheckBox chk_active;
        private System.Windows.Forms.TextBox txt_code;
        private System.Windows.Forms.Label lbl_code;
        public System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.TextBox txt_googledrive;
        private System.Windows.Forms.Label lbl_googledrive;
    }
}