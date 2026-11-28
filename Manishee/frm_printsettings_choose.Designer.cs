namespace Manishee
{
    partial class frm_printsettings_choose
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.txt_vno = new System.Windows.Forms.TextBox();
            this.txt_finid = new System.Windows.Forms.TextBox();
            this.txt_vindex = new System.Windows.Forms.TextBox();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.txt_countrycode = new System.Windows.Forms.TextBox();
            this.lbl_email = new System.Windows.Forms.Label();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.lbl_mobile = new System.Windows.Forms.Label();
            this.txt_mobile = new System.Windows.Forms.TextBox();
            this.grp_choose = new System.Windows.Forms.GroupBox();
            this.rbtn_email = new System.Windows.Forms.RadioButton();
            this.rbtn_whatsapp = new System.Windows.Forms.RadioButton();
            this.rbtn_printer = new System.Windows.Forms.RadioButton();
            this.cmb_filename = new System.Windows.Forms.ComboBox();
            this.lbl_filename = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.grp_choose.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.txt_vno);
            this.pnl_top.Controls.Add(this.txt_finid);
            this.pnl_top.Controls.Add(this.txt_vindex);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(632, 65);
            this.pnl_top.TabIndex = 0;
            // 
            // txt_vno
            // 
            this.txt_vno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_vno.Location = new System.Drawing.Point(188, 20);
            this.txt_vno.Margin = new System.Windows.Forms.Padding(4);
            this.txt_vno.MaxLength = 50;
            this.txt_vno.Name = "txt_vno";
            this.txt_vno.Size = new System.Drawing.Size(80, 27);
            this.txt_vno.TabIndex = 105;
            this.txt_vno.Visible = false;
            // 
            // txt_finid
            // 
            this.txt_finid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_finid.Location = new System.Drawing.Point(99, 20);
            this.txt_finid.Margin = new System.Windows.Forms.Padding(4);
            this.txt_finid.MaxLength = 50;
            this.txt_finid.Name = "txt_finid";
            this.txt_finid.Size = new System.Drawing.Size(80, 27);
            this.txt_finid.TabIndex = 104;
            this.txt_finid.Visible = false;
            // 
            // txt_vindex
            // 
            this.txt_vindex.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_vindex.Location = new System.Drawing.Point(9, 20);
            this.txt_vindex.Margin = new System.Windows.Forms.Padding(4);
            this.txt_vindex.MaxLength = 50;
            this.txt_vindex.Name = "txt_vindex";
            this.txt_vindex.Size = new System.Drawing.Size(80, 27);
            this.txt_vindex.TabIndex = 103;
            this.txt_vindex.Visible = false;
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
            this.btn_close.Location = new System.Drawing.Point(503, 15);
            this.btn_close.Margin = new System.Windows.Forms.Padding(4);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_close.Size = new System.Drawing.Size(113, 36);
            this.btn_close.TabIndex = 85;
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
            this.btn_save.Location = new System.Drawing.Point(368, 15);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_save.Size = new System.Drawing.Size(113, 36);
            this.btn_save.TabIndex = 80;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Ok";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.Controls.Add(this.txt_countrycode);
            this.pnl_body.Controls.Add(this.lbl_email);
            this.pnl_body.Controls.Add(this.txt_email);
            this.pnl_body.Controls.Add(this.lbl_mobile);
            this.pnl_body.Controls.Add(this.txt_mobile);
            this.pnl_body.Controls.Add(this.grp_choose);
            this.pnl_body.Controls.Add(this.cmb_filename);
            this.pnl_body.Controls.Add(this.lbl_filename);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 65);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(632, 229);
            this.pnl_body.TabIndex = 1;
            // 
            // txt_countrycode
            // 
            this.txt_countrycode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_countrycode.Location = new System.Drawing.Point(283, 71);
            this.txt_countrycode.MaxLength = 20;
            this.txt_countrycode.Name = "txt_countrycode";
            this.txt_countrycode.Size = new System.Drawing.Size(52, 27);
            this.txt_countrycode.TabIndex = 106;
            this.txt_countrycode.Visible = false;
            // 
            // lbl_email
            // 
            this.lbl_email.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_email.AutoSize = true;
            this.lbl_email.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_email.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_email.Location = new System.Drawing.Point(166, 116);
            this.lbl_email.Name = "lbl_email";
            this.lbl_email.Size = new System.Drawing.Size(47, 20);
            this.lbl_email.TabIndex = 110;
            this.lbl_email.Text = "Email";
            this.lbl_email.Visible = false;
            // 
            // txt_email
            // 
            this.txt_email.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_email.Location = new System.Drawing.Point(283, 113);
            this.txt_email.MaxLength = 250;
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(315, 27);
            this.txt_email.TabIndex = 108;
            this.txt_email.Visible = false;
            // 
            // lbl_mobile
            // 
            this.lbl_mobile.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_mobile.AutoSize = true;
            this.lbl_mobile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mobile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_mobile.Location = new System.Drawing.Point(166, 74);
            this.lbl_mobile.Name = "lbl_mobile";
            this.lbl_mobile.Size = new System.Drawing.Size(57, 20);
            this.lbl_mobile.TabIndex = 109;
            this.lbl_mobile.Text = "Mobile";
            this.lbl_mobile.Visible = false;
            // 
            // txt_mobile
            // 
            this.txt_mobile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mobile.Location = new System.Drawing.Point(339, 71);
            this.txt_mobile.MaxLength = 10;
            this.txt_mobile.Name = "txt_mobile";
            this.txt_mobile.Size = new System.Drawing.Size(259, 27);
            this.txt_mobile.TabIndex = 107;
            this.txt_mobile.Visible = false;
            // 
            // grp_choose
            // 
            this.grp_choose.Controls.Add(this.rbtn_email);
            this.grp_choose.Controls.Add(this.rbtn_whatsapp);
            this.grp_choose.Controls.Add(this.rbtn_printer);
            this.grp_choose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grp_choose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.grp_choose.Location = new System.Drawing.Point(21, 7);
            this.grp_choose.Name = "grp_choose";
            this.grp_choose.Size = new System.Drawing.Size(130, 138);
            this.grp_choose.TabIndex = 103;
            this.grp_choose.TabStop = false;
            this.grp_choose.Text = "Print Type";
            this.grp_choose.Visible = false;
            // 
            // rbtn_email
            // 
            this.rbtn_email.AutoSize = true;
            this.rbtn_email.Location = new System.Drawing.Point(17, 107);
            this.rbtn_email.Name = "rbtn_email";
            this.rbtn_email.Size = new System.Drawing.Size(68, 24);
            this.rbtn_email.TabIndex = 2;
            this.rbtn_email.TabStop = true;
            this.rbtn_email.Text = "Email";
            this.rbtn_email.UseVisualStyleBackColor = true;
            this.rbtn_email.Click += new System.EventHandler(this.rbtn_email_Click);
            // 
            // rbtn_whatsapp
            // 
            this.rbtn_whatsapp.AutoSize = true;
            this.rbtn_whatsapp.Location = new System.Drawing.Point(17, 65);
            this.rbtn_whatsapp.Name = "rbtn_whatsapp";
            this.rbtn_whatsapp.Size = new System.Drawing.Size(104, 24);
            this.rbtn_whatsapp.TabIndex = 1;
            this.rbtn_whatsapp.TabStop = true;
            this.rbtn_whatsapp.Text = "WhatsApp";
            this.rbtn_whatsapp.UseVisualStyleBackColor = true;
            this.rbtn_whatsapp.Click += new System.EventHandler(this.rbtn_whatsapp_Click);
            // 
            // rbtn_printer
            // 
            this.rbtn_printer.AutoSize = true;
            this.rbtn_printer.Location = new System.Drawing.Point(17, 26);
            this.rbtn_printer.Name = "rbtn_printer";
            this.rbtn_printer.Size = new System.Drawing.Size(78, 24);
            this.rbtn_printer.TabIndex = 0;
            this.rbtn_printer.TabStop = true;
            this.rbtn_printer.Text = "Printer";
            this.rbtn_printer.UseVisualStyleBackColor = true;
            this.rbtn_printer.Click += new System.EventHandler(this.rbtn_printer_Click);
            // 
            // cmb_filename
            // 
            this.cmb_filename.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_filename.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_filename.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_filename.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_filename.FormattingEnabled = true;
            this.cmb_filename.Location = new System.Drawing.Point(283, 32);
            this.cmb_filename.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_filename.Name = "cmb_filename";
            this.cmb_filename.Size = new System.Drawing.Size(315, 28);
            this.cmb_filename.TabIndex = 101;
            // 
            // lbl_filename
            // 
            this.lbl_filename.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_filename.AutoSize = true;
            this.lbl_filename.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_filename.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_filename.Location = new System.Drawing.Point(166, 35);
            this.lbl_filename.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_filename.Name = "lbl_filename";
            this.lbl_filename.Size = new System.Drawing.Size(42, 20);
            this.lbl_filename.TabIndex = 102;
            this.lbl_filename.Text = "Type";
            // 
            // frm_printsettings_choose
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(632, 294);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_printsettings_choose";
            this.Text = "frm_printsettings_choose";
            this.Load += new System.EventHandler(this.frm_printsettings_choose_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.grp_choose.ResumeLayout(false);
            this.grp_choose.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.ComboBox cmb_filename;
        private System.Windows.Forms.Label lbl_filename;
        private System.Windows.Forms.TextBox txt_vindex;
        private System.Windows.Forms.TextBox txt_vno;
        private System.Windows.Forms.TextBox txt_finid;
        private System.Windows.Forms.GroupBox grp_choose;
        private System.Windows.Forms.RadioButton rbtn_printer;
        private System.Windows.Forms.RadioButton rbtn_email;
        private System.Windows.Forms.RadioButton rbtn_whatsapp;
        private System.Windows.Forms.TextBox txt_countrycode;
        private System.Windows.Forms.Label lbl_email;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.Label lbl_mobile;
        private System.Windows.Forms.TextBox txt_mobile;
    }
}