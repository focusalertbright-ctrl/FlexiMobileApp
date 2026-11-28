namespace Manishee
{
    partial class frm_financialyear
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
            this.pnl_head = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_new = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.financialyear = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.txt_seqid = new System.Windows.Forms.TextBox();
            this.lbl_lastediton = new System.Windows.Forms.Label();
            this.lbl_createdon = new System.Windows.Forms.Label();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_finyr = new System.Windows.Forms.TextBox();
            this.lbl_finname = new System.Windows.Forms.Label();
            this.txt_financyrname = new System.Windows.Forms.TextBox();
            this.dt_todt = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dt_frmdt = new System.Windows.Forms.DateTimePicker();
            this.lbl_frmdt = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse6 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_head.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_head.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_new);
            this.pnl_head.Controls.Add(this.btn_edit);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.financialyear);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(911, 53);
            this.pnl_head.TabIndex = 0;
            this.pnl_head.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_head_Paint);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(773, 10);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(98, 29);
            this.btn_close.TabIndex = 8;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_new
            // 
            this.btn_new.BackColor = System.Drawing.Color.White;
            this.btn_new.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_new.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_new.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_new.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_new.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_new.Location = new System.Drawing.Point(648, 10);
            this.btn_new.Name = "btn_new";
            this.btn_new.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_new.Size = new System.Drawing.Size(98, 29);
            this.btn_new.TabIndex = 7;
            this.btn_new.Text = "&New";
            this.btn_new.UseVisualStyleBackColor = false;
            this.btn_new.Click += new System.EventHandler(this.btn_new_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.Color.White;
            this.btn_edit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_edit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_edit.Location = new System.Drawing.Point(524, 10);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_edit.Size = new System.Drawing.Size(98, 29);
            this.btn_edit.TabIndex = 6;
            this.btn_edit.Text = "&Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(400, 9);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(98, 29);
            this.btn_save.TabIndex = 5;
            this.btn_save.Tag = "0";
            this.btn_save.Text = "&Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_testconnection_Click);
            this.btn_save.KeyDown += new System.Windows.Forms.KeyEventHandler(this.btn_testconnection_KeyDown);
            // 
            // financialyear
            // 
            this.financialyear.AutoSize = true;
            this.financialyear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.financialyear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.financialyear.Location = new System.Drawing.Point(23, 13);
            this.financialyear.Name = "financialyear";
            this.financialyear.Size = new System.Drawing.Size(172, 21);
            this.financialyear.TabIndex = 20;
            this.financialyear.Text = "Financial Year Master";
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_body.Controls.Add(this.txt_seqid);
            this.pnl_body.Controls.Add(this.lbl_lastediton);
            this.pnl_body.Controls.Add(this.lbl_createdon);
            this.pnl_body.Controls.Add(this.txt_mid);
            this.pnl_body.Controls.Add(this.label2);
            this.pnl_body.Controls.Add(this.txt_finyr);
            this.pnl_body.Controls.Add(this.lbl_finname);
            this.pnl_body.Controls.Add(this.txt_financyrname);
            this.pnl_body.Controls.Add(this.dt_todt);
            this.pnl_body.Controls.Add(this.label1);
            this.pnl_body.Controls.Add(this.dt_frmdt);
            this.pnl_body.Controls.Add(this.lbl_frmdt);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 53);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(911, 297);
            this.pnl_body.TabIndex = 1;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_body_Paint);
            // 
            // txt_seqid
            // 
            this.txt_seqid.Enabled = false;
            this.txt_seqid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_seqid.Location = new System.Drawing.Point(689, 42);
            this.txt_seqid.Name = "txt_seqid";
            this.txt_seqid.Size = new System.Drawing.Size(90, 23);
            this.txt_seqid.TabIndex = 47;
            this.txt_seqid.Visible = false;
            // 
            // lbl_lastediton
            // 
            this.lbl_lastediton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_lastediton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_lastediton.Location = new System.Drawing.Point(594, 254);
            this.lbl_lastediton.Name = "lbl_lastediton";
            this.lbl_lastediton.Size = new System.Drawing.Size(264, 21);
            this.lbl_lastediton.TabIndex = 46;
            this.lbl_lastediton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_createdon
            // 
            this.lbl_createdon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_createdon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_createdon.Location = new System.Drawing.Point(594, 220);
            this.lbl_createdon.Name = "lbl_createdon";
            this.lbl_createdon.Size = new System.Drawing.Size(264, 21);
            this.lbl_createdon.TabIndex = 45;
            this.lbl_createdon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_createdon.Click += new System.EventHandler(this.lbl_createdon_Click);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(689, 13);
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(90, 23);
            this.txt_mid.TabIndex = 44;
            this.txt_mid.Visible = false;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label2.Location = new System.Drawing.Point(24, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 15);
            this.label2.TabIndex = 43;
            this.label2.Text = "Financial Year";
            // 
            // txt_finyr
            // 
            this.txt_finyr.Enabled = false;
            this.txt_finyr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_finyr.Location = new System.Drawing.Point(200, 170);
            this.txt_finyr.Name = "txt_finyr";
            this.txt_finyr.Size = new System.Drawing.Size(190, 23);
            this.txt_finyr.TabIndex = 4;
            // 
            // lbl_finname
            // 
            this.lbl_finname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_finname.AutoSize = true;
            this.lbl_finname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_finname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_finname.Location = new System.Drawing.Point(24, 119);
            this.lbl_finname.Name = "lbl_finname";
            this.lbl_finname.Size = new System.Drawing.Size(117, 15);
            this.lbl_finname.TabIndex = 41;
            this.lbl_finname.Text = "Financial Year Name";
            // 
            // txt_financyrname
            // 
            this.txt_financyrname.Enabled = false;
            this.txt_financyrname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_financyrname.Location = new System.Drawing.Point(200, 115);
            this.txt_financyrname.Name = "txt_financyrname";
            this.txt_financyrname.Size = new System.Drawing.Size(190, 23);
            this.txt_financyrname.TabIndex = 3;
            // 
            // dt_todt
            // 
            this.dt_todt.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todt.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todt.CustomFormat = "dd/MM/yyyy";
            this.dt_todt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_todt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_todt.Location = new System.Drawing.Point(200, 62);
            this.dt_todt.Name = "dt_todt";
            this.dt_todt.Size = new System.Drawing.Size(190, 25);
            this.dt_todt.TabIndex = 2;
            this.dt_todt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dt_todt_KeyPress);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label1.Location = new System.Drawing.Point(24, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 38;
            this.label1.Text = "To Date";
            // 
            // dt_frmdt
            // 
            this.dt_frmdt.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_frmdt.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_frmdt.CustomFormat = "dd/MM/yyyy";
            this.dt_frmdt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_frmdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_frmdt.Location = new System.Drawing.Point(200, 12);
            this.dt_frmdt.Name = "dt_frmdt";
            this.dt_frmdt.Size = new System.Drawing.Size(190, 25);
            this.dt_frmdt.TabIndex = 1;
            this.dt_frmdt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dt_frmdt_KeyPress);
            this.dt_frmdt.Leave += new System.EventHandler(this.dt_frmdt_Leave);
            // 
            // lbl_frmdt
            // 
            this.lbl_frmdt.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_frmdt.AutoSize = true;
            this.lbl_frmdt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_frmdt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_frmdt.Location = new System.Drawing.Point(24, 16);
            this.lbl_frmdt.Name = "lbl_frmdt";
            this.lbl_frmdt.Size = new System.Drawing.Size(66, 15);
            this.lbl_frmdt.TabIndex = 36;
            this.lbl_frmdt.Text = "From Date";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_save;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_save;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_edit;
            // 
            // bunifuElipse5
            // 
            this.bunifuElipse5.ElipseRadius = 25;
            this.bunifuElipse5.TargetControl = this.btn_new;
            // 
            // bunifuElipse6
            // 
            this.bunifuElipse6.ElipseRadius = 25;
            this.bunifuElipse6.TargetControl = this.btn_close;
            // 
            // frm_financialyear
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(911, 350);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_financialyear";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_financialyear";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_financialyear_FormClosing);
            this.Load += new System.EventHandler(this.frm_financialyear_Load);
            this.Shown += new System.EventHandler(this.frm_financialyear_Shown);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label financialyear;
        private System.Windows.Forms.Label lbl_frmdt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dt_frmdt;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.DateTimePicker dt_todt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_finyr;
        private System.Windows.Forms.Label lbl_finname;
        private System.Windows.Forms.TextBox txt_financyrname;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_lastediton;
        private System.Windows.Forms.Label lbl_createdon;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_new;
        private System.Windows.Forms.Button btn_edit;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse6;
        private System.Windows.Forms.TextBox txt_seqid;
    }
}