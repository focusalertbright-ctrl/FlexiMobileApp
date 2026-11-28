namespace Manishee
{
    partial class frm_connectionsettings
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
            this.ConnectionSet = new System.Windows.Forms.Label();
            this.but_close = new System.Windows.Forms.Button();
            this.btn_testconnection = new System.Windows.Forms.Button();
            this.txt_ServerName = new System.Windows.Forms.TextBox();
            this.lbl_server = new System.Windows.Forms.Label();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_password = new System.Windows.Forms.Label();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.lbl_installtype = new System.Windows.Forms.Label();
            this.cmb_installtype = new System.Windows.Forms.ComboBox();
            this.cmb_connectiontype = new System.Windows.Forms.ComboBox();
            this.lbl_connectiontype = new System.Windows.Forms.Label();
            this.lbl_connectionstring = new System.Windows.Forms.Label();
            this.lbl_connectionresult = new System.Windows.Forms.Label();
            this.lbl_port = new System.Windows.Forms.Label();
            this.chk_usrpass = new System.Windows.Forms.CheckBox();
            this.pnl_head.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_head.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_head.Controls.Add(this.ConnectionSet);
            this.pnl_head.Controls.Add(this.but_close);
            this.pnl_head.Controls.Add(this.btn_testconnection);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(780, 53);
            this.pnl_head.TabIndex = 0;
            this.pnl_head.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_head_Paint);
            // 
            // ConnectionSet
            // 
            this.ConnectionSet.AutoSize = true;
            this.ConnectionSet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConnectionSet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.ConnectionSet.Location = new System.Drawing.Point(20, 13);
            this.ConnectionSet.Name = "ConnectionSet";
            this.ConnectionSet.Size = new System.Drawing.Size(164, 21);
            this.ConnectionSet.TabIndex = 19;
            this.ConnectionSet.Text = "Connection Settings";
            // 
            // but_close
            // 
            this.but_close.BackColor = System.Drawing.Color.White;
            this.but_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.but_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.but_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.but_close.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.but_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.but_close.Location = new System.Drawing.Point(661, 9);
            this.but_close.Name = "but_close";
            this.but_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.but_close.Size = new System.Drawing.Size(108, 30);
            this.but_close.TabIndex = 7;
            this.but_close.TabStop = false;
            this.but_close.Text = "&Close";
            this.but_close.UseVisualStyleBackColor = false;
            this.but_close.Click += new System.EventHandler(this.but_close_Click);
            // 
            // btn_testconnection
            // 
            this.btn_testconnection.BackColor = System.Drawing.Color.White;
            this.btn_testconnection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_testconnection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_testconnection.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_testconnection.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_testconnection.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_testconnection.Location = new System.Drawing.Point(510, 9);
            this.btn_testconnection.Name = "btn_testconnection";
            this.btn_testconnection.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_testconnection.Size = new System.Drawing.Size(123, 30);
            this.btn_testconnection.TabIndex = 6;
            this.btn_testconnection.Text = "&Test Connection";
            this.btn_testconnection.UseVisualStyleBackColor = false;
            this.btn_testconnection.Click += new System.EventHandler(this.btn_testconnection_Click);
            // 
            // txt_ServerName
            // 
            this.txt_ServerName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ServerName.Location = new System.Drawing.Point(150, 128);
            this.txt_ServerName.Name = "txt_ServerName";
            this.txt_ServerName.Size = new System.Drawing.Size(193, 23);
            this.txt_ServerName.TabIndex = 3;
            this.txt_ServerName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_ServerName_KeyPress);
            // 
            // lbl_server
            // 
            this.lbl_server.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_server.AutoSize = true;
            this.lbl_server.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_server.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_server.Location = new System.Drawing.Point(20, 131);
            this.lbl_server.Name = "lbl_server";
            this.lbl_server.Size = new System.Drawing.Size(106, 15);
            this.lbl_server.TabIndex = 33;
            this.lbl_server.Text = "SQL Server Name";
            // 
            // txt_username
            // 
            this.txt_username.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_username.Location = new System.Drawing.Point(150, 176);
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(193, 23);
            this.txt_username.TabIndex = 4;
            this.txt_username.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_username_KeyPress);
            // 
            // lbl_username
            // 
            this.lbl_username.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_username.AutoSize = true;
            this.lbl_username.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_username.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_username.Location = new System.Drawing.Point(20, 181);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(69, 15);
            this.lbl_username.TabIndex = 35;
            this.lbl_username.Text = "User Name";
            // 
            // lbl_password
            // 
            this.lbl_password.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_password.AutoSize = true;
            this.lbl_password.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_password.Location = new System.Drawing.Point(20, 231);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(59, 15);
            this.lbl_password.TabIndex = 36;
            this.lbl_password.Text = "Password";
            // 
            // txt_password
            // 
            this.txt_password.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_password.Location = new System.Drawing.Point(150, 224);
            this.txt_password.Name = "txt_password";
            this.txt_password.Size = new System.Drawing.Size(193, 23);
            this.txt_password.TabIndex = 5;
            this.txt_password.UseSystemPasswordChar = true;
            this.txt_password.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_password_KeyPress);
            // 
            // lbl_installtype
            // 
            this.lbl_installtype.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_installtype.AutoSize = true;
            this.lbl_installtype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_installtype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_installtype.Location = new System.Drawing.Point(20, 81);
            this.lbl_installtype.Name = "lbl_installtype";
            this.lbl_installtype.Size = new System.Drawing.Size(97, 15);
            this.lbl_installtype.TabIndex = 38;
            this.lbl_installtype.Text = "Installation Type";
            // 
            // cmb_installtype
            // 
            this.cmb_installtype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmb_installtype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_installtype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_installtype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_installtype.FormattingEnabled = true;
            this.cmb_installtype.Items.AddRange(new object[] {
            "",
            "Server",
            "Node"});
            this.cmb_installtype.Location = new System.Drawing.Point(150, 80);
            this.cmb_installtype.Name = "cmb_installtype";
            this.cmb_installtype.Size = new System.Drawing.Size(194, 23);
            this.cmb_installtype.TabIndex = 1;
            this.cmb_installtype.SelectedIndexChanged += new System.EventHandler(this.cmb_installtype_SelectedIndexChanged);
            this.cmb_installtype.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmb_installtype_KeyPress);
            // 
            // cmb_connectiontype
            // 
            this.cmb_connectiontype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmb_connectiontype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_connectiontype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_connectiontype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_connectiontype.FormattingEnabled = true;
            this.cmb_connectiontype.Items.AddRange(new object[] {
            "",
            "TCP",
            "UDP"});
            this.cmb_connectiontype.Location = new System.Drawing.Point(510, 80);
            this.cmb_connectiontype.Name = "cmb_connectiontype";
            this.cmb_connectiontype.Size = new System.Drawing.Size(194, 23);
            this.cmb_connectiontype.TabIndex = 2;
            this.cmb_connectiontype.Visible = false;
            this.cmb_connectiontype.SelectedIndexChanged += new System.EventHandler(this.cmb_connectiontype_SelectedIndexChanged);
            // 
            // lbl_connectiontype
            // 
            this.lbl_connectiontype.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_connectiontype.AutoSize = true;
            this.lbl_connectiontype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_connectiontype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_connectiontype.Location = new System.Drawing.Point(380, 81);
            this.lbl_connectiontype.Name = "lbl_connectiontype";
            this.lbl_connectiontype.Size = new System.Drawing.Size(99, 15);
            this.lbl_connectiontype.TabIndex = 41;
            this.lbl_connectiontype.Text = "Connection Type";
            this.lbl_connectiontype.Visible = false;
            // 
            // lbl_connectionstring
            // 
            this.lbl_connectionstring.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_connectionstring.AutoSize = true;
            this.lbl_connectionstring.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_connectionstring.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_connectionstring.Location = new System.Drawing.Point(20, 281);
            this.lbl_connectionstring.Name = "lbl_connectionstring";
            this.lbl_connectionstring.Size = new System.Drawing.Size(0, 15);
            this.lbl_connectionstring.TabIndex = 42;
            // 
            // lbl_connectionresult
            // 
            this.lbl_connectionresult.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_connectionresult.AutoSize = true;
            this.lbl_connectionresult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_connectionresult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_connectionresult.Location = new System.Drawing.Point(381, 231);
            this.lbl_connectionresult.Name = "lbl_connectionresult";
            this.lbl_connectionresult.Size = new System.Drawing.Size(0, 15);
            this.lbl_connectionresult.TabIndex = 43;
            // 
            // lbl_port
            // 
            this.lbl_port.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_port.AutoSize = true;
            this.lbl_port.Font = new System.Drawing.Font("Segoe Condensed", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_port.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_port.Location = new System.Drawing.Point(349, 132);
            this.lbl_port.Name = "lbl_port";
            this.lbl_port.Size = new System.Drawing.Size(128, 15);
            this.lbl_port.TabIndex = 44;
            this.lbl_port.Text = ",1433 Required ( if need)";
            this.lbl_port.Visible = false;
            // 
            // chk_usrpass
            // 
            this.chk_usrpass.AutoSize = true;
            this.chk_usrpass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_usrpass.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_usrpass.FlatAppearance.BorderSize = 2;
            this.chk_usrpass.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_usrpass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_usrpass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_usrpass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.chk_usrpass.Location = new System.Drawing.Point(352, 176);
            this.chk_usrpass.Name = "chk_usrpass";
            this.chk_usrpass.Size = new System.Drawing.Size(245, 19);
            this.chk_usrpass.TabIndex = 45;
            this.chk_usrpass.Text = "Connection With Username and Password";
            this.chk_usrpass.UseVisualStyleBackColor = false;
            this.chk_usrpass.Visible = false;
            this.chk_usrpass.CheckedChanged += new System.EventHandler(this.chk_usrpass_CheckedChanged);
            // 
            // frm_connectionsettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(780, 358);
            this.Controls.Add(this.chk_usrpass);
            this.Controls.Add(this.lbl_port);
            this.Controls.Add(this.lbl_connectionresult);
            this.Controls.Add(this.lbl_connectionstring);
            this.Controls.Add(this.lbl_connectiontype);
            this.Controls.Add(this.cmb_connectiontype);
            this.Controls.Add(this.cmb_installtype);
            this.Controls.Add(this.lbl_installtype);
            this.Controls.Add(this.txt_password);
            this.Controls.Add(this.lbl_password);
            this.Controls.Add(this.txt_username);
            this.Controls.Add(this.lbl_username);
            this.Controls.Add(this.txt_ServerName);
            this.Controls.Add(this.lbl_server);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_connectionsettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connection Settings";
            this.Load += new System.EventHandler(this.frm_connectionsettings_Load);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Label ConnectionSet;
        private System.Windows.Forms.TextBox txt_ServerName;
        private System.Windows.Forms.Label lbl_server;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.Label lbl_installtype;
        private System.Windows.Forms.ComboBox cmb_installtype;
        private System.Windows.Forms.ComboBox cmb_connectiontype;
        private System.Windows.Forms.Label lbl_connectiontype;
        private System.Windows.Forms.Button btn_testconnection;
        private System.Windows.Forms.Button but_close;
        private System.Windows.Forms.Label lbl_connectionstring;
        private System.Windows.Forms.Label lbl_connectionresult;
        private System.Windows.Forms.Label lbl_port;
        private System.Windows.Forms.CheckBox chk_usrpass;
    }
}