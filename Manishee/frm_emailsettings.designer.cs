namespace Manishee
{
    partial class frm_emailsettings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_emailsettings));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_sendtstmail = new System.Windows.Forms.Button();
            this.btn_get = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_masterid = new System.Windows.Forms.TextBox();
            this.lbl_emailsettings = new System.Windows.Forms.Label();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.lbl_potnum = new System.Windows.Forms.Label();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.txt_password = new System.Windows.Forms.MaskedTextBox();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.txt_foutgoingportno = new System.Windows.Forms.TextBox();
            this.txt_foutgoingaddress = new System.Windows.Forms.TextBox();
            this.txt_fincomingportno = new System.Windows.Forms.TextBox();
            this.cmb_fservertype = new System.Windows.Forms.ComboBox();
            this.cmb_femaildpt = new System.Windows.Forms.ComboBox();
            this.txt_fincomingads = new System.Windows.Forms.TextBox();
            this.lbl_password = new System.Windows.Forms.Label();
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_outgoingptno = new System.Windows.Forms.Label();
            this.lbl_outgoingads = new System.Windows.Forms.Label();
            this.lbl_incomingptno = new System.Windows.Forms.Label();
            this.lbl_incomingads = new System.Windows.Forms.Label();
            this.lbl_servertype = new System.Windows.Forms.Label();
            this.lbl_femaildpt = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_buttom.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.btn_sendtstmail);
            this.pnl_top.Controls.Add(this.btn_get);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.txt_masterid);
            this.pnl_top.Controls.Add(this.lbl_emailsettings);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(946, 69);
            this.pnl_top.TabIndex = 1;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // btn_sendtstmail
            // 
            this.btn_sendtstmail.BackColor = System.Drawing.Color.White;
            this.btn_sendtstmail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_sendtstmail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_sendtstmail.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_sendtstmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sendtstmail.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_sendtstmail.Location = new System.Drawing.Point(836, 22);
            this.btn_sendtstmail.Name = "btn_sendtstmail";
            this.btn_sendtstmail.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_sendtstmail.Size = new System.Drawing.Size(85, 29);
            this.btn_sendtstmail.TabIndex = 67;
            this.btn_sendtstmail.TabStop = false;
            this.btn_sendtstmail.Text = "Send Test Mail";
            this.btn_sendtstmail.UseVisualStyleBackColor = false;
            this.btn_sendtstmail.Click += new System.EventHandler(this.btn_sendtstmail_Click);
            // 
            // btn_get
            // 
            this.btn_get.BackColor = System.Drawing.Color.White;
            this.btn_get.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_get.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_get.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_get.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_get.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_get.Location = new System.Drawing.Point(745, 22);
            this.btn_get.Name = "btn_get";
            this.btn_get.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_get.Size = new System.Drawing.Size(85, 29);
            this.btn_get.TabIndex = 66;
            this.btn_get.TabStop = false;
            this.btn_get.Text = "Get";
            this.btn_get.UseVisualStyleBackColor = false;
            this.btn_get.Click += new System.EventHandler(this.btn_get_Click_1);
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
            this.btn_save.Location = new System.Drawing.Point(655, 22);
            this.btn_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 65;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_masterid
            // 
            this.txt_masterid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_masterid.Location = new System.Drawing.Point(188, 26);
            this.txt_masterid.MaxLength = 70;
            this.txt_masterid.Name = "txt_masterid";
            this.txt_masterid.Size = new System.Drawing.Size(40, 23);
            this.txt_masterid.TabIndex = 1;
            // 
            // lbl_emailsettings
            // 
            this.lbl_emailsettings.AutoSize = true;
            this.lbl_emailsettings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailsettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailsettings.Location = new System.Drawing.Point(40, 23);
            this.lbl_emailsettings.Name = "lbl_emailsettings";
            this.lbl_emailsettings.Size = new System.Drawing.Size(119, 21);
            this.lbl_emailsettings.TabIndex = 22;
            this.lbl_emailsettings.Text = "Email Settings";
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Controls.Add(this.lbl_potnum);
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 351);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(946, 76);
            this.pnl_buttom.TabIndex = 2;
            // 
            // lbl_potnum
            // 
            this.lbl_potnum.AutoSize = true;
            this.lbl_potnum.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_potnum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_potnum.Location = new System.Drawing.Point(40, 37);
            this.lbl_potnum.Name = "lbl_potnum";
            this.lbl_potnum.Size = new System.Drawing.Size(288, 21);
            this.lbl_potnum.TabIndex = 23;
            this.lbl_potnum.Text = "For gmail outgoing port number 587";
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.txt_password);
            this.pnl_center.Controls.Add(this.txt_username);
            this.pnl_center.Controls.Add(this.txt_foutgoingportno);
            this.pnl_center.Controls.Add(this.txt_foutgoingaddress);
            this.pnl_center.Controls.Add(this.txt_fincomingportno);
            this.pnl_center.Controls.Add(this.cmb_fservertype);
            this.pnl_center.Controls.Add(this.cmb_femaildpt);
            this.pnl_center.Controls.Add(this.txt_fincomingads);
            this.pnl_center.Controls.Add(this.lbl_password);
            this.pnl_center.Controls.Add(this.lbl_username);
            this.pnl_center.Controls.Add(this.lbl_outgoingptno);
            this.pnl_center.Controls.Add(this.lbl_outgoingads);
            this.pnl_center.Controls.Add(this.lbl_incomingptno);
            this.pnl_center.Controls.Add(this.lbl_incomingads);
            this.pnl_center.Controls.Add(this.lbl_servertype);
            this.pnl_center.Controls.Add(this.lbl_femaildpt);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 69);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(946, 282);
            this.pnl_center.TabIndex = 3;
            // 
            // txt_password
            // 
            this.txt_password.Location = new System.Drawing.Point(654, 191);
            this.txt_password.Margin = new System.Windows.Forms.Padding(2);
            this.txt_password.Name = "txt_password";
            this.txt_password.PasswordChar = '*';
            this.txt_password.Size = new System.Drawing.Size(275, 20);
            this.txt_password.TabIndex = 9;
            // 
            // txt_username
            // 
            this.txt_username.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_username.Location = new System.Drawing.Point(655, 134);
            this.txt_username.MaxLength = 100;
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(275, 23);
            this.txt_username.TabIndex = 8;
            // 
            // txt_foutgoingportno
            // 
            this.txt_foutgoingportno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_foutgoingportno.Location = new System.Drawing.Point(655, 89);
            this.txt_foutgoingportno.MaxLength = 100;
            this.txt_foutgoingportno.Name = "txt_foutgoingportno";
            this.txt_foutgoingportno.Size = new System.Drawing.Size(275, 23);
            this.txt_foutgoingportno.TabIndex = 7;
            // 
            // txt_foutgoingaddress
            // 
            this.txt_foutgoingaddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_foutgoingaddress.Location = new System.Drawing.Point(655, 40);
            this.txt_foutgoingaddress.MaxLength = 100;
            this.txt_foutgoingaddress.Name = "txt_foutgoingaddress";
            this.txt_foutgoingaddress.Size = new System.Drawing.Size(275, 23);
            this.txt_foutgoingaddress.TabIndex = 6;
            this.txt_foutgoingaddress.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txt_fincomingportno
            // 
            this.txt_fincomingportno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fincomingportno.Location = new System.Drawing.Point(195, 187);
            this.txt_fincomingportno.MaxLength = 100;
            this.txt_fincomingportno.Name = "txt_fincomingportno";
            this.txt_fincomingportno.Size = new System.Drawing.Size(275, 23);
            this.txt_fincomingportno.TabIndex = 5;
            // 
            // cmb_fservertype
            // 
            this.cmb_fservertype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_fservertype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_fservertype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_fservertype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_fservertype.FormattingEnabled = true;
            this.cmb_fservertype.Items.AddRange(new object[] {
            "gmail",
            "imap",
            "pop3"});
            this.cmb_fservertype.Location = new System.Drawing.Point(195, 92);
            this.cmb_fservertype.Name = "cmb_fservertype";
            this.cmb_fservertype.Size = new System.Drawing.Size(275, 23);
            this.cmb_fservertype.TabIndex = 3;
            this.cmb_fservertype.SelectedIndexChanged += new System.EventHandler(this.cmb_fservertype_SelectedIndexChanged);
            // 
            // cmb_femaildpt
            // 
            this.cmb_femaildpt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_femaildpt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_femaildpt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_femaildpt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_femaildpt.FormattingEnabled = true;
            this.cmb_femaildpt.Items.AddRange(new object[] {
            "0"});
            this.cmb_femaildpt.Location = new System.Drawing.Point(195, 40);
            this.cmb_femaildpt.Name = "cmb_femaildpt";
            this.cmb_femaildpt.Size = new System.Drawing.Size(275, 23);
            this.cmb_femaildpt.TabIndex = 2;
            this.cmb_femaildpt.SelectedIndexChanged += new System.EventHandler(this.cmb_femaildpt_SelectedIndexChanged);
            // 
            // txt_fincomingads
            // 
            this.txt_fincomingads.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fincomingads.Location = new System.Drawing.Point(195, 133);
            this.txt_fincomingads.MaxLength = 100;
            this.txt_fincomingads.Name = "txt_fincomingads";
            this.txt_fincomingads.Size = new System.Drawing.Size(275, 23);
            this.txt_fincomingads.TabIndex = 4;
            this.txt_fincomingads.TextChanged += new System.EventHandler(this.txt__TextChanged);
            // 
            // lbl_password
            // 
            this.lbl_password.AutoSize = true;
            this.lbl_password.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_password.Location = new System.Drawing.Point(503, 184);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(82, 21);
            this.lbl_password.TabIndex = 31;
            this.lbl_password.Text = "Password";
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_username.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_username.Location = new System.Drawing.Point(503, 130);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(87, 21);
            this.lbl_username.TabIndex = 30;
            this.lbl_username.Text = "Username";
            // 
            // lbl_outgoingptno
            // 
            this.lbl_outgoingptno.AutoSize = true;
            this.lbl_outgoingptno.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_outgoingptno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_outgoingptno.Location = new System.Drawing.Point(503, 85);
            this.lbl_outgoingptno.Name = "lbl_outgoingptno";
            this.lbl_outgoingptno.Size = new System.Drawing.Size(139, 21);
            this.lbl_outgoingptno.TabIndex = 29;
            this.lbl_outgoingptno.Text = "Outgoing Portno";
            // 
            // lbl_outgoingads
            // 
            this.lbl_outgoingads.AutoSize = true;
            this.lbl_outgoingads.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_outgoingads.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_outgoingads.Location = new System.Drawing.Point(503, 40);
            this.lbl_outgoingads.Name = "lbl_outgoingads";
            this.lbl_outgoingads.Size = new System.Drawing.Size(147, 21);
            this.lbl_outgoingads.TabIndex = 28;
            this.lbl_outgoingads.Text = "Outgoing Address";
            // 
            // lbl_incomingptno
            // 
            this.lbl_incomingptno.AutoSize = true;
            this.lbl_incomingptno.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_incomingptno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_incomingptno.Location = new System.Drawing.Point(40, 184);
            this.lbl_incomingptno.Name = "lbl_incomingptno";
            this.lbl_incomingptno.Size = new System.Drawing.Size(139, 21);
            this.lbl_incomingptno.TabIndex = 27;
            this.lbl_incomingptno.Text = "Incoming Portno";
            // 
            // lbl_incomingads
            // 
            this.lbl_incomingads.AutoSize = true;
            this.lbl_incomingads.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_incomingads.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_incomingads.Location = new System.Drawing.Point(40, 130);
            this.lbl_incomingads.Name = "lbl_incomingads";
            this.lbl_incomingads.Size = new System.Drawing.Size(147, 21);
            this.lbl_incomingads.TabIndex = 26;
            this.lbl_incomingads.Text = "Incoming Address";
            // 
            // lbl_servertype
            // 
            this.lbl_servertype.AutoSize = true;
            this.lbl_servertype.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_servertype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_servertype.Location = new System.Drawing.Point(40, 92);
            this.lbl_servertype.Name = "lbl_servertype";
            this.lbl_servertype.Size = new System.Drawing.Size(93, 21);
            this.lbl_servertype.TabIndex = 25;
            this.lbl_servertype.Text = "Servertype";
            // 
            // lbl_femaildpt
            // 
            this.lbl_femaildpt.AutoSize = true;
            this.lbl_femaildpt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_femaildpt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_femaildpt.Location = new System.Drawing.Point(40, 40);
            this.lbl_femaildpt.Name = "lbl_femaildpt";
            this.lbl_femaildpt.Size = new System.Drawing.Size(102, 21);
            this.lbl_femaildpt.TabIndex = 24;
            this.lbl_femaildpt.Text = "Department";
            // 
            // frm_emailsettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(946, 427);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_top);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_emailsettings";
            this.Text = "Email Settings";
            this.Load += new System.EventHandler(this.frm_emailsettings_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_buttom.ResumeLayout(false);
            this.pnl_buttom.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Label lbl_emailsettings;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.Label lbl_outgoingptno;
        private System.Windows.Forms.Label lbl_outgoingads;
        private System.Windows.Forms.Label lbl_incomingptno;
        private System.Windows.Forms.Label lbl_incomingads;
        private System.Windows.Forms.Label lbl_servertype;
        private System.Windows.Forms.Label lbl_femaildpt;
        public System.Windows.Forms.TextBox txt_fincomingads;
        private System.Windows.Forms.ComboBox cmb_femaildpt;
        private System.Windows.Forms.ComboBox cmb_fservertype;
        public System.Windows.Forms.TextBox txt_fincomingportno;
        public System.Windows.Forms.TextBox txt_foutgoingaddress;
        public System.Windows.Forms.TextBox txt_username;
        public System.Windows.Forms.TextBox txt_foutgoingportno;
        public System.Windows.Forms.TextBox txt_masterid;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_sendtstmail;
        private System.Windows.Forms.Button btn_get;
        private System.Windows.Forms.Label lbl_potnum;
        private System.Windows.Forms.MaskedTextBox txt_password;
    }
}