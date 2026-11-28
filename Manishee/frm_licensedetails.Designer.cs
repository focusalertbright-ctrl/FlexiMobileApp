namespace Manishee
{
    partial class frm_licensedetails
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
            this.lbl_license = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_uninstall = new System.Windows.Forms.Button();
            this.txt_dealer = new System.Windows.Forms.TextBox();
            this.lbl_dealer = new System.Windows.Forms.Label();
            this.dt_subscription = new System.Windows.Forms.DateTimePicker();
            this.dt_caution = new System.Windows.Forms.DateTimePicker();
            this.btn_register = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.lbl_subscription = new System.Windows.Forms.Label();
            this.lbl_caution = new System.Windows.Forms.Label();
            this.txt_systemid = new System.Windows.Forms.TextBox();
            this.lbl_system = new System.Windows.Forms.Label();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.lbl_password = new System.Windows.Forms.Label();
            this.txt_licensename = new System.Windows.Forms.TextBox();
            this.lbl_licensename = new System.Windows.Forms.Label();
            this.txt_licenseid = new System.Windows.Forms.TextBox();
            this.lbl_licenseid = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.chk_active = new System.Windows.Forms.CheckBox();
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.lbl_license);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(688, 37);
            this.pnl_top.TabIndex = 0;
            // 
            // lbl_license
            // 
            this.lbl_license.AutoSize = true;
            this.lbl_license.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_license.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_license.Location = new System.Drawing.Point(12, 9);
            this.lbl_license.Name = "lbl_license";
            this.lbl_license.Size = new System.Drawing.Size(123, 21);
            this.lbl_license.TabIndex = 21;
            this.lbl_license.Text = "License Details";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 418);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(688, 28);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.chk_active);
            this.pnl_body.Controls.Add(this.btn_update);
            this.pnl_body.Controls.Add(this.btn_uninstall);
            this.pnl_body.Controls.Add(this.txt_dealer);
            this.pnl_body.Controls.Add(this.lbl_dealer);
            this.pnl_body.Controls.Add(this.dt_subscription);
            this.pnl_body.Controls.Add(this.dt_caution);
            this.pnl_body.Controls.Add(this.btn_register);
            this.pnl_body.Controls.Add(this.btn_cancel);
            this.pnl_body.Controls.Add(this.lbl_subscription);
            this.pnl_body.Controls.Add(this.lbl_caution);
            this.pnl_body.Controls.Add(this.txt_systemid);
            this.pnl_body.Controls.Add(this.lbl_system);
            this.pnl_body.Controls.Add(this.txt_password);
            this.pnl_body.Controls.Add(this.lbl_password);
            this.pnl_body.Controls.Add(this.txt_licensename);
            this.pnl_body.Controls.Add(this.lbl_licensename);
            this.pnl_body.Controls.Add(this.txt_licenseid);
            this.pnl_body.Controls.Add(this.lbl_licenseid);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 37);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(688, 381);
            this.pnl_body.TabIndex = 2;
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.Color.White;
            this.btn_update.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_update.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_update.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_update.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_update.Location = new System.Drawing.Point(273, 299);
            this.btn_update.Name = "btn_update";
            this.btn_update.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_update.Size = new System.Drawing.Size(103, 29);
            this.btn_update.TabIndex = 55;
            this.btn_update.Text = "&Update";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_uninstall
            // 
            this.btn_uninstall.BackColor = System.Drawing.Color.White;
            this.btn_uninstall.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_uninstall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_uninstall.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_uninstall.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_uninstall.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_uninstall.Location = new System.Drawing.Point(385, 299);
            this.btn_uninstall.Name = "btn_uninstall";
            this.btn_uninstall.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_uninstall.Size = new System.Drawing.Size(103, 29);
            this.btn_uninstall.TabIndex = 54;
            this.btn_uninstall.Text = "&Uninstall";
            this.btn_uninstall.UseVisualStyleBackColor = false;
            this.btn_uninstall.Click += new System.EventHandler(this.btn_uninstall_Click);
            // 
            // txt_dealer
            // 
            this.txt_dealer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_dealer.Location = new System.Drawing.Point(267, 97);
            this.txt_dealer.MaxLength = 70;
            this.txt_dealer.Name = "txt_dealer";
            this.txt_dealer.Size = new System.Drawing.Size(254, 23);
            this.txt_dealer.TabIndex = 52;
            // 
            // lbl_dealer
            // 
            this.lbl_dealer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_dealer.AutoSize = true;
            this.lbl_dealer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dealer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_dealer.Location = new System.Drawing.Point(131, 100);
            this.lbl_dealer.Name = "lbl_dealer";
            this.lbl_dealer.Size = new System.Drawing.Size(44, 15);
            this.lbl_dealer.TabIndex = 53;
            this.lbl_dealer.Text = "Dealer";
            // 
            // dt_subscription
            // 
            this.dt_subscription.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_subscription.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_subscription.CustomFormat = "dd/MM/yyyy";
            this.dt_subscription.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_subscription.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_subscription.Location = new System.Drawing.Point(267, 247);
            this.dt_subscription.Name = "dt_subscription";
            this.dt_subscription.Size = new System.Drawing.Size(254, 25);
            this.dt_subscription.TabIndex = 51;
            // 
            // dt_caution
            // 
            this.dt_caution.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_caution.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_caution.CustomFormat = "dd/MM/yyyy";
            this.dt_caution.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_caution.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_caution.Location = new System.Drawing.Point(267, 209);
            this.dt_caution.Name = "dt_caution";
            this.dt_caution.Size = new System.Drawing.Size(254, 25);
            this.dt_caution.TabIndex = 50;
            // 
            // btn_register
            // 
            this.btn_register.BackColor = System.Drawing.Color.White;
            this.btn_register.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_register.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_register.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_register.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_register.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_register.Location = new System.Drawing.Point(164, 299);
            this.btn_register.Name = "btn_register";
            this.btn_register.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_register.Size = new System.Drawing.Size(103, 29);
            this.btn_register.TabIndex = 49;
            this.btn_register.Text = "&Register";
            this.btn_register.UseVisualStyleBackColor = false;
            this.btn_register.Click += new System.EventHandler(this.btn_register_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_cancel.Location = new System.Drawing.Point(494, 299);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_cancel.Size = new System.Drawing.Size(103, 29);
            this.btn_cancel.TabIndex = 48;
            this.btn_cancel.Text = "&Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // lbl_subscription
            // 
            this.lbl_subscription.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_subscription.AutoSize = true;
            this.lbl_subscription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_subscription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_subscription.Location = new System.Drawing.Point(131, 255);
            this.lbl_subscription.Name = "lbl_subscription";
            this.lbl_subscription.Size = new System.Drawing.Size(106, 15);
            this.lbl_subscription.TabIndex = 47;
            this.lbl_subscription.Text = "Subscription Date";
            // 
            // lbl_caution
            // 
            this.lbl_caution.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_caution.AutoSize = true;
            this.lbl_caution.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_caution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_caution.Location = new System.Drawing.Point(131, 217);
            this.lbl_caution.Name = "lbl_caution";
            this.lbl_caution.Size = new System.Drawing.Size(79, 15);
            this.lbl_caution.TabIndex = 45;
            this.lbl_caution.Text = "Caution Date";
            // 
            // txt_systemid
            // 
            this.txt_systemid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_systemid.Location = new System.Drawing.Point(267, 174);
            this.txt_systemid.MaxLength = 50;
            this.txt_systemid.Name = "txt_systemid";
            this.txt_systemid.Size = new System.Drawing.Size(254, 23);
            this.txt_systemid.TabIndex = 42;
            // 
            // lbl_system
            // 
            this.lbl_system.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_system.AutoSize = true;
            this.lbl_system.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_system.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_system.Location = new System.Drawing.Point(131, 177);
            this.lbl_system.Name = "lbl_system";
            this.lbl_system.Size = new System.Drawing.Size(62, 15);
            this.lbl_system.TabIndex = 43;
            this.lbl_system.Text = "System Id";
            // 
            // txt_password
            // 
            this.txt_password.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_password.Location = new System.Drawing.Point(267, 135);
            this.txt_password.MaxLength = 50;
            this.txt_password.Name = "txt_password";
            this.txt_password.Size = new System.Drawing.Size(254, 23);
            this.txt_password.TabIndex = 40;
            // 
            // lbl_password
            // 
            this.lbl_password.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_password.AutoSize = true;
            this.lbl_password.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_password.Location = new System.Drawing.Point(131, 138);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(59, 15);
            this.lbl_password.TabIndex = 41;
            this.lbl_password.Text = "Password";
            // 
            // txt_licensename
            // 
            this.txt_licensename.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_licensename.Location = new System.Drawing.Point(267, 58);
            this.txt_licensename.MaxLength = 50;
            this.txt_licensename.Name = "txt_licensename";
            this.txt_licensename.Size = new System.Drawing.Size(254, 23);
            this.txt_licensename.TabIndex = 38;
            // 
            // lbl_licensename
            // 
            this.lbl_licensename.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_licensename.AutoSize = true;
            this.lbl_licensename.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_licensename.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_licensename.Location = new System.Drawing.Point(131, 61);
            this.lbl_licensename.Name = "lbl_licensename";
            this.lbl_licensename.Size = new System.Drawing.Size(84, 15);
            this.lbl_licensename.TabIndex = 39;
            this.lbl_licensename.Text = "License Name";
            // 
            // txt_licenseid
            // 
            this.txt_licenseid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_licenseid.Location = new System.Drawing.Point(267, 19);
            this.txt_licenseid.MaxLength = 50;
            this.txt_licenseid.Name = "txt_licenseid";
            this.txt_licenseid.Size = new System.Drawing.Size(254, 23);
            this.txt_licenseid.TabIndex = 36;
            // 
            // lbl_licenseid
            // 
            this.lbl_licenseid.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_licenseid.AutoSize = true;
            this.lbl_licenseid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_licenseid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_licenseid.Location = new System.Drawing.Point(131, 22);
            this.lbl_licenseid.Name = "lbl_licenseid";
            this.lbl_licenseid.Size = new System.Drawing.Size(62, 15);
            this.lbl_licenseid.TabIndex = 37;
            this.lbl_licenseid.Text = "License Id";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_register;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_cancel;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_uninstall;
            // 
            // bunifuElipse5
            // 
            this.bunifuElipse5.ElipseRadius = 25;
            this.bunifuElipse5.TargetControl = this.btn_update;
            // 
            // chk_active
            // 
            this.chk_active.AutoSize = true;
            this.chk_active.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_active.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_active.FlatAppearance.BorderSize = 2;
            this.chk_active.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_active.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_active.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_active.ForeColor = System.Drawing.Color.White;
            this.chk_active.Location = new System.Drawing.Point(541, 175);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(56, 19);
            this.chk_active.TabIndex = 56;
            this.chk_active.Text = "Active";
            this.chk_active.UseVisualStyleBackColor = false;
            this.chk_active.CheckedChanged += new System.EventHandler(this.chk_active_CheckedChanged);
            // 
            // frm_licensedetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 446);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_licensedetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_licensedetails";
            this.Load += new System.EventHandler(this.frm_licensedetails_Load);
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
        private System.Windows.Forms.Label lbl_license;
        private System.Windows.Forms.TextBox txt_licenseid;
        private System.Windows.Forms.Label lbl_licenseid;
        private System.Windows.Forms.TextBox txt_licensename;
        private System.Windows.Forms.Label lbl_licensename;
        private System.Windows.Forms.TextBox txt_systemid;
        private System.Windows.Forms.Label lbl_system;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.Label lbl_subscription;
        private System.Windows.Forms.Label lbl_caution;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_register;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.DateTimePicker dt_caution;
        private System.Windows.Forms.DateTimePicker dt_subscription;
        private System.Windows.Forms.TextBox txt_dealer;
        private System.Windows.Forms.Label lbl_dealer;
        private System.Windows.Forms.Button btn_uninstall;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private System.Windows.Forms.Button btn_update;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.CheckBox chk_active;
    }
}