namespace Manishee
{
    partial class Email_Templates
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Email_Templates));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_send = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_masterid = new System.Windows.Forms.TextBox();
            this.lbl_emailtemplate = new System.Windows.Forms.Label();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.grp_email = new System.Windows.Forms.GroupBox();
            this.radiobtnonsave = new System.Windows.Forms.RadioButton();
            this.radiobtnonupt = new System.Windows.Forms.RadioButton();
            this.radiobtnondte = new System.Windows.Forms.RadioButton();
            this.radiobtnonsveonupt = new System.Windows.Forms.RadioButton();
            this.radiobtnall = new System.Windows.Forms.RadioButton();
            this.lbl_mulf = new System.Windows.Forms.Label();
            this.dgv_emailtemplate = new System.Windows.Forms.DataGridView();
            this.lbl_fullpath = new System.Windows.Forms.Label();
            this.txt_emtmpname = new System.Windows.Forms.TextBox();
            this.lbl_emailtmpname = new System.Windows.Forms.Label();
            this.lbl_attach = new System.Windows.Forms.Label();
            this.btn_choosefiles = new System.Windows.Forms.Button();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.txt_tomail = new System.Windows.Forms.TextBox();
            this.txt_emailsubject = new System.Windows.Forms.TextBox();
            this.cmb_emaipntfmt = new System.Windows.Forms.ComboBox();
            this.cmb_vouchertype = new System.Windows.Forms.ComboBox();
            this.txt_emailbody = new System.Windows.Forms.TextBox();
            this.lbl_tomail = new System.Windows.Forms.Label();
            this.lbl_emailprintformat = new System.Windows.Forms.Label();
            this.lbl_emailattach = new System.Windows.Forms.Label();
            this.lbl_emailbody = new System.Windows.Forms.Label();
            this.lbl_emailsubject = new System.Windows.Forms.Label();
            this.lbl_vouchertype = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.grp_email.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_emailtemplate)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_delete);
            this.pnl_top.Controls.Add(this.btn_clear);
            this.pnl_top.Controls.Add(this.btn_send);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.txt_masterid);
            this.pnl_top.Controls.Add(this.lbl_emailtemplate);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1028, 53);
            this.pnl_top.TabIndex = 3;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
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
            this.btn_close.Location = new System.Drawing.Point(931, 15);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 90;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.White;
            this.btn_delete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_delete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.Image = global::Manishee.Properties.Resources.ManisheeDel;
            this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_delete.Location = new System.Drawing.Point(752, 15);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_delete.Size = new System.Drawing.Size(85, 29);
            this.btn_delete.TabIndex = 89;
            this.btn_delete.TabStop = false;
            this.btn_delete.Text = "       &Delete";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_clear
            // 
            this.btn_clear.BackColor = System.Drawing.Color.White;
            this.btn_clear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_clear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_clear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_clear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_clear.Image = global::Manishee.Properties.Resources.ManisheeNew1;
            this.btn_clear.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_clear.Location = new System.Drawing.Point(661, 15);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_clear.Size = new System.Drawing.Size(85, 29);
            this.btn_clear.TabIndex = 88;
            this.btn_clear.TabStop = false;
            this.btn_clear.Text = "      &New";
            this.btn_clear.UseVisualStyleBackColor = false;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // btn_send
            // 
            this.btn_send.BackColor = System.Drawing.Color.White;
            this.btn_send.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_send.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_send.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_send.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_send.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_send.Location = new System.Drawing.Point(843, 15);
            this.btn_send.Name = "btn_send";
            this.btn_send.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_send.Size = new System.Drawing.Size(85, 29);
            this.btn_send.TabIndex = 67;
            this.btn_send.TabStop = false;
            this.btn_send.Text = "Send Mail";
            this.btn_send.UseVisualStyleBackColor = false;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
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
            this.btn_save.Location = new System.Drawing.Point(571, 15);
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
            this.txt_masterid.Location = new System.Drawing.Point(222, 20);
            this.txt_masterid.MaxLength = 70;
            this.txt_masterid.Name = "txt_masterid";
            this.txt_masterid.Size = new System.Drawing.Size(40, 23);
            this.txt_masterid.TabIndex = 63;
            this.txt_masterid.Visible = false;
            // 
            // lbl_emailtemplate
            // 
            this.lbl_emailtemplate.AutoSize = true;
            this.lbl_emailtemplate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailtemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailtemplate.Location = new System.Drawing.Point(25, 19);
            this.lbl_emailtemplate.Name = "lbl_emailtemplate";
            this.lbl_emailtemplate.Size = new System.Drawing.Size(128, 21);
            this.lbl_emailtemplate.TabIndex = 22;
            this.lbl_emailtemplate.Text = "Email Template";
            this.lbl_emailtemplate.Click += new System.EventHandler(this.lbl_emailtemplate_Click);
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.grp_email);
            this.pnl_center.Controls.Add(this.lbl_mulf);
            this.pnl_center.Controls.Add(this.dgv_emailtemplate);
            this.pnl_center.Controls.Add(this.lbl_fullpath);
            this.pnl_center.Controls.Add(this.txt_emtmpname);
            this.pnl_center.Controls.Add(this.lbl_emailtmpname);
            this.pnl_center.Controls.Add(this.lbl_attach);
            this.pnl_center.Controls.Add(this.btn_choosefiles);
            this.pnl_center.Controls.Add(this.pnl_buttom);
            this.pnl_center.Controls.Add(this.txt_tomail);
            this.pnl_center.Controls.Add(this.txt_emailsubject);
            this.pnl_center.Controls.Add(this.cmb_emaipntfmt);
            this.pnl_center.Controls.Add(this.cmb_vouchertype);
            this.pnl_center.Controls.Add(this.txt_emailbody);
            this.pnl_center.Controls.Add(this.lbl_tomail);
            this.pnl_center.Controls.Add(this.lbl_emailprintformat);
            this.pnl_center.Controls.Add(this.lbl_emailattach);
            this.pnl_center.Controls.Add(this.lbl_emailbody);
            this.pnl_center.Controls.Add(this.lbl_emailsubject);
            this.pnl_center.Controls.Add(this.lbl_vouchertype);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1028, 556);
            this.pnl_center.TabIndex = 5;
            // 
            // grp_email
            // 
            this.grp_email.Controls.Add(this.radiobtnonsave);
            this.grp_email.Controls.Add(this.radiobtnonupt);
            this.grp_email.Controls.Add(this.radiobtnondte);
            this.grp_email.Controls.Add(this.radiobtnonsveonupt);
            this.grp_email.Controls.Add(this.radiobtnall);
            this.grp_email.Location = new System.Drawing.Point(514, 22);
            this.grp_email.Margin = new System.Windows.Forms.Padding(2);
            this.grp_email.Name = "grp_email";
            this.grp_email.Padding = new System.Windows.Forms.Padding(2);
            this.grp_email.Size = new System.Drawing.Size(420, 63);
            this.grp_email.TabIndex = 91;
            this.grp_email.TabStop = false;
            this.grp_email.Text = "Action";
            // 
            // radiobtnonsave
            // 
            this.radiobtnonsave.AutoSize = true;
            this.radiobtnonsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnonsave.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnonsave.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radiobtnonsave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.radiobtnonsave.Location = new System.Drawing.Point(16, 32);
            this.radiobtnonsave.Name = "radiobtnonsave";
            this.radiobtnonsave.Size = new System.Drawing.Size(64, 17);
            this.radiobtnonsave.TabIndex = 110;
            this.radiobtnonsave.TabStop = true;
            this.radiobtnonsave.Text = "OnSave";
            this.radiobtnonsave.UseVisualStyleBackColor = true;
            this.radiobtnonsave.CheckedChanged += new System.EventHandler(this.radiobtnonsave_CheckedChanged);
            // 
            // radiobtnonupt
            // 
            this.radiobtnonupt.AutoSize = true;
            this.radiobtnonupt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnonupt.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnonupt.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radiobtnonupt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.radiobtnonupt.Location = new System.Drawing.Point(88, 32);
            this.radiobtnonupt.Name = "radiobtnonupt";
            this.radiobtnonupt.Size = new System.Drawing.Size(79, 17);
            this.radiobtnonupt.TabIndex = 111;
            this.radiobtnonupt.TabStop = true;
            this.radiobtnonupt.Text = "OnUpdate";
            this.radiobtnonupt.UseVisualStyleBackColor = true;
            // 
            // radiobtnondte
            // 
            this.radiobtnondte.AutoSize = true;
            this.radiobtnondte.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnondte.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnondte.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radiobtnondte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.radiobtnondte.Location = new System.Drawing.Point(172, 32);
            this.radiobtnondte.Name = "radiobtnondte";
            this.radiobtnondte.Size = new System.Drawing.Size(74, 17);
            this.radiobtnondte.TabIndex = 112;
            this.radiobtnondte.TabStop = true;
            this.radiobtnondte.Text = "OnDelete";
            this.radiobtnondte.UseVisualStyleBackColor = true;
            // 
            // radiobtnonsveonupt
            // 
            this.radiobtnonsveonupt.AutoSize = true;
            this.radiobtnonsveonupt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnonsveonupt.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnonsveonupt.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radiobtnonsveonupt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.radiobtnonsveonupt.Location = new System.Drawing.Point(251, 32);
            this.radiobtnonsveonupt.Name = "radiobtnonsveonupt";
            this.radiobtnonsveonupt.Size = new System.Drawing.Size(122, 17);
            this.radiobtnonsveonupt.TabIndex = 113;
            this.radiobtnonsveonupt.TabStop = true;
            this.radiobtnonsveonupt.Text = "OnSave/OnUpdate";
            this.radiobtnonsveonupt.UseVisualStyleBackColor = true;
            // 
            // radiobtnall
            // 
            this.radiobtnall.AutoSize = true;
            this.radiobtnall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnall.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.radiobtnall.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radiobtnall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.radiobtnall.Location = new System.Drawing.Point(376, 32);
            this.radiobtnall.Name = "radiobtnall";
            this.radiobtnall.Size = new System.Drawing.Size(38, 17);
            this.radiobtnall.TabIndex = 114;
            this.radiobtnall.TabStop = true;
            this.radiobtnall.Text = "All";
            this.radiobtnall.UseVisualStyleBackColor = true;
            // 
            // lbl_mulf
            // 
            this.lbl_mulf.AutoSize = true;
            this.lbl_mulf.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mulf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_mulf.Location = new System.Drawing.Point(343, 245);
            this.lbl_mulf.Name = "lbl_mulf";
            this.lbl_mulf.Size = new System.Drawing.Size(69, 21);
            this.lbl_mulf.TabIndex = 151;
            this.lbl_mulf.Text = "No files";
            this.lbl_mulf.Click += new System.EventHandler(this.lbl_mulf_Click);
            // 
            // dgv_emailtemplate
            // 
            this.dgv_emailtemplate.AllowUserToAddRows = false;
            this.dgv_emailtemplate.AllowUserToResizeColumns = false;
            this.dgv_emailtemplate.AllowUserToResizeRows = false;
            this.dgv_emailtemplate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_emailtemplate.BackgroundColor = System.Drawing.Color.White;
            this.dgv_emailtemplate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_emailtemplate.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_emailtemplate.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_emailtemplate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_emailtemplate.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_emailtemplate.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_emailtemplate.EnableHeadersVisualStyles = false;
            this.dgv_emailtemplate.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_emailtemplate.Location = new System.Drawing.Point(0, 372);
            this.dgv_emailtemplate.MultiSelect = false;
            this.dgv_emailtemplate.Name = "dgv_emailtemplate";
            this.dgv_emailtemplate.ReadOnly = true;
            this.dgv_emailtemplate.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_emailtemplate.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_emailtemplate.RowHeadersVisible = false;
            this.dgv_emailtemplate.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_emailtemplate.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_emailtemplate.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_emailtemplate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_emailtemplate.Size = new System.Drawing.Size(1029, 146);
            this.dgv_emailtemplate.TabIndex = 150;
            this.dgv_emailtemplate.TabStop = false;
            this.dgv_emailtemplate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_emailtemplate_CellClick);
            this.dgv_emailtemplate.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_emailtemplate_CellContentClick);
            // 
            // lbl_fullpath
            // 
            this.lbl_fullpath.AutoSize = true;
            this.lbl_fullpath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fullpath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_fullpath.Location = new System.Drawing.Point(413, 245);
            this.lbl_fullpath.Name = "lbl_fullpath";
            this.lbl_fullpath.Size = new System.Drawing.Size(0, 21);
            this.lbl_fullpath.TabIndex = 119;
            this.lbl_fullpath.Visible = false;
            this.lbl_fullpath.Click += new System.EventHandler(this.lbl_fullpath_Click);
            // 
            // txt_emtmpname
            // 
            this.txt_emtmpname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_emtmpname.Location = new System.Drawing.Point(222, 9);
            this.txt_emtmpname.MaxLength = 100;
            this.txt_emtmpname.Name = "txt_emtmpname";
            this.txt_emtmpname.Size = new System.Drawing.Size(275, 23);
            this.txt_emtmpname.TabIndex = 1;
            // 
            // lbl_emailtmpname
            // 
            this.lbl_emailtmpname.AutoSize = true;
            this.lbl_emailtmpname.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailtmpname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailtmpname.Location = new System.Drawing.Point(25, 6);
            this.lbl_emailtmpname.Name = "lbl_emailtmpname";
            this.lbl_emailtmpname.Size = new System.Drawing.Size(178, 21);
            this.lbl_emailtmpname.TabIndex = 117;
            this.lbl_emailtmpname.Text = "Email Template Name";
            // 
            // lbl_attach
            // 
            this.lbl_attach.AutoSize = true;
            this.lbl_attach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_attach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_attach.Location = new System.Drawing.Point(484, 245);
            this.lbl_attach.Name = "lbl_attach";
            this.lbl_attach.Size = new System.Drawing.Size(69, 21);
            this.lbl_attach.TabIndex = 116;
            this.lbl_attach.Text = "No files";
            this.lbl_attach.Visible = false;
            this.lbl_attach.Click += new System.EventHandler(this.lbl_attach_Click);
            // 
            // btn_choosefiles
            // 
            this.btn_choosefiles.BackColor = System.Drawing.Color.White;
            this.btn_choosefiles.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_choosefiles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_choosefiles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_choosefiles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_choosefiles.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_choosefiles.Location = new System.Drawing.Point(222, 245);
            this.btn_choosefiles.Name = "btn_choosefiles";
            this.btn_choosefiles.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_choosefiles.Size = new System.Drawing.Size(102, 22);
            this.btn_choosefiles.TabIndex = 5;
            this.btn_choosefiles.TabStop = false;
            this.btn_choosefiles.Text = "Choose Files";
            this.btn_choosefiles.UseVisualStyleBackColor = false;
            this.btn_choosefiles.Click += new System.EventHandler(this.btn_choosefiles_Click);
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 518);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1028, 38);
            this.pnl_buttom.TabIndex = 107;
            // 
            // txt_tomail
            // 
            this.txt_tomail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_tomail.Location = new System.Drawing.Point(222, 331);
            this.txt_tomail.MaxLength = 100;
            this.txt_tomail.Name = "txt_tomail";
            this.txt_tomail.Size = new System.Drawing.Size(275, 23);
            this.txt_tomail.TabIndex = 7;
            // 
            // txt_emailsubject
            // 
            this.txt_emailsubject.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_emailsubject.Location = new System.Drawing.Point(222, 91);
            this.txt_emailsubject.MaxLength = 100;
            this.txt_emailsubject.Name = "txt_emailsubject";
            this.txt_emailsubject.Size = new System.Drawing.Size(275, 23);
            this.txt_emailsubject.TabIndex = 3;
            // 
            // cmb_emaipntfmt
            // 
            this.cmb_emaipntfmt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_emaipntfmt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_emaipntfmt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_emaipntfmt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_emaipntfmt.FormattingEnabled = true;
            this.cmb_emaipntfmt.Items.AddRange(new object[] {
            "0"});
            this.cmb_emaipntfmt.Location = new System.Drawing.Point(222, 289);
            this.cmb_emaipntfmt.Name = "cmb_emaipntfmt";
            this.cmb_emaipntfmt.Size = new System.Drawing.Size(275, 23);
            this.cmb_emaipntfmt.TabIndex = 6;
            // 
            // cmb_vouchertype
            // 
            this.cmb_vouchertype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_vouchertype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_vouchertype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_vouchertype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_vouchertype.FormattingEnabled = true;
            this.cmb_vouchertype.Items.AddRange(new object[] {
            "0"});
            this.cmb_vouchertype.Location = new System.Drawing.Point(222, 50);
            this.cmb_vouchertype.Name = "cmb_vouchertype";
            this.cmb_vouchertype.Size = new System.Drawing.Size(275, 23);
            this.cmb_vouchertype.TabIndex = 2;
            // 
            // txt_emailbody
            // 
            this.txt_emailbody.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_emailbody.Location = new System.Drawing.Point(222, 133);
            this.txt_emailbody.MaxLength = 100;
            this.txt_emailbody.Multiline = true;
            this.txt_emailbody.Name = "txt_emailbody";
            this.txt_emailbody.Size = new System.Drawing.Size(275, 88);
            this.txt_emailbody.TabIndex = 4;
            // 
            // lbl_tomail
            // 
            this.lbl_tomail.AutoSize = true;
            this.lbl_tomail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tomail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_tomail.Location = new System.Drawing.Point(25, 327);
            this.lbl_tomail.Name = "lbl_tomail";
            this.lbl_tomail.Size = new System.Drawing.Size(75, 21);
            this.lbl_tomail.TabIndex = 29;
            this.lbl_tomail.Text = "To Email";
            // 
            // lbl_emailprintformat
            // 
            this.lbl_emailprintformat.AutoSize = true;
            this.lbl_emailprintformat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailprintformat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailprintformat.Location = new System.Drawing.Point(25, 286);
            this.lbl_emailprintformat.Name = "lbl_emailprintformat";
            this.lbl_emailprintformat.Size = new System.Drawing.Size(152, 21);
            this.lbl_emailprintformat.TabIndex = 28;
            this.lbl_emailprintformat.Text = "Email Print Format";
            // 
            // lbl_emailattach
            // 
            this.lbl_emailattach.AutoSize = true;
            this.lbl_emailattach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailattach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailattach.Location = new System.Drawing.Point(25, 239);
            this.lbl_emailattach.Name = "lbl_emailattach";
            this.lbl_emailattach.Size = new System.Drawing.Size(154, 21);
            this.lbl_emailattach.TabIndex = 27;
            this.lbl_emailattach.Text = "Email Attachments";
            // 
            // lbl_emailbody
            // 
            this.lbl_emailbody.AutoSize = true;
            this.lbl_emailbody.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailbody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailbody.Location = new System.Drawing.Point(25, 133);
            this.lbl_emailbody.Name = "lbl_emailbody";
            this.lbl_emailbody.Size = new System.Drawing.Size(96, 21);
            this.lbl_emailbody.TabIndex = 26;
            this.lbl_emailbody.Text = "Email Body";
            // 
            // lbl_emailsubject
            // 
            this.lbl_emailsubject.AutoSize = true;
            this.lbl_emailsubject.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailsubject.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailsubject.Location = new System.Drawing.Point(25, 91);
            this.lbl_emailsubject.Name = "lbl_emailsubject";
            this.lbl_emailsubject.Size = new System.Drawing.Size(114, 21);
            this.lbl_emailsubject.TabIndex = 25;
            this.lbl_emailsubject.Text = "Email Subject";
            // 
            // lbl_vouchertype
            // 
            this.lbl_vouchertype.AutoSize = true;
            this.lbl_vouchertype.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_vouchertype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_vouchertype.Location = new System.Drawing.Point(25, 47);
            this.lbl_vouchertype.Name = "lbl_vouchertype";
            this.lbl_vouchertype.Size = new System.Drawing.Size(113, 21);
            this.lbl_vouchertype.TabIndex = 24;
            this.lbl_vouchertype.Text = "VoucherType ";
            // 
            // Email_Templates
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1028, 609);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Email_Templates";
            this.Text = "Email Template";
            this.Load += new System.EventHandler(this.Email_Templates_Load);
            this.Shown += new System.EventHandler(this.Email_Templates_Shown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            this.grp_email.ResumeLayout(false);
            this.grp_email.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_emailtemplate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.Button btn_save;
        public System.Windows.Forms.TextBox txt_masterid;
        private System.Windows.Forms.Label lbl_emailtemplate;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Button btn_choosefiles;
        private System.Windows.Forms.RadioButton radiobtnall;
        private System.Windows.Forms.RadioButton radiobtnonsveonupt;
        private System.Windows.Forms.RadioButton radiobtnondte;
        private System.Windows.Forms.RadioButton radiobtnonupt;
        private System.Windows.Forms.RadioButton radiobtnonsave;
        private System.Windows.Forms.Panel pnl_buttom;
        public System.Windows.Forms.TextBox txt_tomail;
        public System.Windows.Forms.TextBox txt_emailsubject;
        private System.Windows.Forms.ComboBox cmb_emaipntfmt;
        private System.Windows.Forms.ComboBox cmb_vouchertype;
        public System.Windows.Forms.TextBox txt_emailbody;
        private System.Windows.Forms.Label lbl_tomail;
        private System.Windows.Forms.Label lbl_emailprintformat;
        private System.Windows.Forms.Label lbl_emailattach;
        private System.Windows.Forms.Label lbl_emailbody;
        private System.Windows.Forms.Label lbl_emailsubject;
        private System.Windows.Forms.Label lbl_vouchertype;
        private System.Windows.Forms.Label lbl_attach;
        public System.Windows.Forms.TextBox txt_emtmpname;
        private System.Windows.Forms.Label lbl_emailtmpname;
        private System.Windows.Forms.Label lbl_fullpath;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.DataGridView dgv_emailtemplate;
        private System.Windows.Forms.Label lbl_mulf;
        private System.Windows.Forms.GroupBox grp_email;
    }
}