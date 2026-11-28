namespace Manishee
{
    partial class Email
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Email));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_sve = new System.Windows.Forms.Button();
            this.lbl_emailtemplate = new System.Windows.Forms.Label();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.txt_isfail = new System.Windows.Forms.TextBox();
            this.lbl_ftmp = new System.Windows.Forms.Label();
            this.txt_temp = new System.Windows.Forms.TextBox();
            this.lbl_isfailure = new System.Windows.Forms.Label();
            this.lbl_vouchertype = new System.Windows.Forms.Label();
            this.cmb_vouchertype = new System.Windows.Forms.ComboBox();
            this.txt_dttime = new System.Windows.Forms.TextBox();
            this.lbl_emaidttime = new System.Windows.Forms.Label();
            this.cmb_names = new System.Windows.Forms.ComboBox();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.btn_sve);
            this.pnl_top.Controls.Add(this.lbl_emailtemplate);
            this.pnl_top.Controls.Add(this.txt_mid);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1120, 53);
            this.pnl_top.TabIndex = 4;
            // 
            // btn_sve
            // 
            this.btn_sve.BackColor = System.Drawing.Color.White;
            this.btn_sve.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_sve.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_sve.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_sve.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sve.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_sve.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_sve.Location = new System.Drawing.Point(710, 15);
            this.btn_sve.Margin = new System.Windows.Forms.Padding(2);
            this.btn_sve.Name = "btn_sve";
            this.btn_sve.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btn_sve.Size = new System.Drawing.Size(85, 29);
            this.btn_sve.TabIndex = 66;
            this.btn_sve.TabStop = false;
            this.btn_sve.Text = "      &Save";
            this.btn_sve.UseVisualStyleBackColor = false;
            this.btn_sve.Click += new System.EventHandler(this.btn_sve_Click);
            // 
            // lbl_emailtemplate
            // 
            this.lbl_emailtemplate.AutoSize = true;
            this.lbl_emailtemplate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emailtemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emailtemplate.Location = new System.Drawing.Point(40, 22);
            this.lbl_emailtemplate.Name = "lbl_emailtemplate";
            this.lbl_emailtemplate.Size = new System.Drawing.Size(128, 21);
            this.lbl_emailtemplate.TabIndex = 64;
            this.lbl_emailtemplate.Text = "Email Template";
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(222, 25);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 63;
            this.txt_mid.Visible = false;
            // 
            // btn_send
            // 
            this.btn_send.BackColor = System.Drawing.Color.White;
            this.btn_send.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_send.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_send.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_send.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_send.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_send.Location = new System.Drawing.Point(710, 35);
            this.btn_send.Name = "btn_send";
            this.btn_send.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_send.Size = new System.Drawing.Size(85, 29);
            this.btn_send.TabIndex = 67;
            this.btn_send.TabStop = false;
            this.btn_send.Text = "Send Mail";
            this.btn_send.UseVisualStyleBackColor = false;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.txt_isfail);
            this.pnl_center.Controls.Add(this.lbl_ftmp);
            this.pnl_center.Controls.Add(this.txt_temp);
            this.pnl_center.Controls.Add(this.lbl_isfailure);
            this.pnl_center.Controls.Add(this.lbl_vouchertype);
            this.pnl_center.Controls.Add(this.cmb_vouchertype);
            this.pnl_center.Controls.Add(this.txt_dttime);
            this.pnl_center.Controls.Add(this.lbl_emaidttime);
            this.pnl_center.Controls.Add(this.cmb_names);
            this.pnl_center.Controls.Add(this.btn_send);
            this.pnl_center.Controls.Add(this.pnl_buttom);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1120, 428);
            this.pnl_center.TabIndex = 6;
            // 
            // txt_isfail
            // 
            this.txt_isfail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_isfail.Location = new System.Drawing.Point(222, 251);
            this.txt_isfail.MaxLength = 70;
            this.txt_isfail.Name = "txt_isfail";
            this.txt_isfail.Size = new System.Drawing.Size(275, 23);
            this.txt_isfail.TabIndex = 5;
            this.txt_isfail.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_isfail_KeyPress_1);
            // 
            // lbl_ftmp
            // 
            this.lbl_ftmp.AutoSize = true;
            this.lbl_ftmp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ftmp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_ftmp.Location = new System.Drawing.Point(40, 101);
            this.lbl_ftmp.Name = "lbl_ftmp";
            this.lbl_ftmp.Size = new System.Drawing.Size(128, 21);
            this.lbl_ftmp.TabIndex = 116;
            this.lbl_ftmp.Text = "Email Template";
            // 
            // txt_temp
            // 
            this.txt_temp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_temp.Location = new System.Drawing.Point(222, 101);
            this.txt_temp.MaxLength = 70;
            this.txt_temp.Name = "txt_temp";
            this.txt_temp.ReadOnly = true;
            this.txt_temp.Size = new System.Drawing.Size(275, 23);
            this.txt_temp.TabIndex = 2;
            this.txt_temp.UseSystemPasswordChar = true;
            // 
            // lbl_isfailure
            // 
            this.lbl_isfailure.AutoSize = true;
            this.lbl_isfailure.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_isfailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_isfailure.Location = new System.Drawing.Point(40, 249);
            this.lbl_isfailure.Name = "lbl_isfailure";
            this.lbl_isfailure.Size = new System.Drawing.Size(74, 21);
            this.lbl_isfailure.TabIndex = 113;
            this.lbl_isfailure.Text = "IsFailure";
            // 
            // lbl_vouchertype
            // 
            this.lbl_vouchertype.AutoSize = true;
            this.lbl_vouchertype.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_vouchertype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_vouchertype.Location = new System.Drawing.Point(40, 200);
            this.lbl_vouchertype.Name = "lbl_vouchertype";
            this.lbl_vouchertype.Size = new System.Drawing.Size(113, 21);
            this.lbl_vouchertype.TabIndex = 112;
            this.lbl_vouchertype.Text = "VoucherType ";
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
            this.cmb_vouchertype.Location = new System.Drawing.Point(222, 200);
            this.cmb_vouchertype.Name = "cmb_vouchertype";
            this.cmb_vouchertype.Size = new System.Drawing.Size(275, 23);
            this.cmb_vouchertype.TabIndex = 4;
            // 
            // txt_dttime
            // 
            this.txt_dttime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_dttime.Location = new System.Drawing.Point(222, 154);
            this.txt_dttime.MaxLength = 70;
            this.txt_dttime.Name = "txt_dttime";
            this.txt_dttime.ReadOnly = true;
            this.txt_dttime.Size = new System.Drawing.Size(275, 23);
            this.txt_dttime.TabIndex = 3;
            this.txt_dttime.UseSystemPasswordChar = true;
            // 
            // lbl_emaidttime
            // 
            this.lbl_emaidttime.AutoSize = true;
            this.lbl_emaidttime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emaidttime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_emaidttime.Location = new System.Drawing.Point(40, 154);
            this.lbl_emaidttime.Name = "lbl_emaidttime";
            this.lbl_emaidttime.Size = new System.Drawing.Size(131, 21);
            this.lbl_emaidttime.TabIndex = 109;
            this.lbl_emaidttime.Text = "Email DateTime";
            // 
            // cmb_names
            // 
            this.cmb_names.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_names.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_names.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_names.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_names.FormattingEnabled = true;
            this.cmb_names.Items.AddRange(new object[] {
            "0"});
            this.cmb_names.Location = new System.Drawing.Point(222, 39);
            this.cmb_names.Name = "cmb_names";
            this.cmb_names.Size = new System.Drawing.Size(275, 23);
            this.cmb_names.TabIndex = 1;
            this.cmb_names.SelectedIndexChanged += new System.EventHandler(this.cmb_names_SelectedIndexChanged);
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 390);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1120, 38);
            this.pnl_buttom.TabIndex = 107;
            // 
            // Email
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 481);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Email";
            this.Text = "Email History";
            this.Load += new System.EventHandler(this.Email_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.ComboBox cmb_names;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_emailtemplate;
        private System.Windows.Forms.Label lbl_emaidttime;
        private System.Windows.Forms.TextBox txt_dttime;
        private System.Windows.Forms.ComboBox cmb_vouchertype;
        private System.Windows.Forms.Label lbl_isfailure;
        private System.Windows.Forms.Label lbl_vouchertype;
        private System.Windows.Forms.Button btn_sve;
        private System.Windows.Forms.Label lbl_ftmp;
        private System.Windows.Forms.TextBox txt_temp;
        private System.Windows.Forms.TextBox txt_isfail;
    }
}