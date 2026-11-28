namespace Manishee
{
    partial class frm_login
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
            this.login = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.chk_remember = new System.Windows.Forms.CheckBox();
            this.pic_logo = new System.Windows.Forms.PictureBox();
            this.lbl_compcode = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.lbl_copyright = new System.Windows.Forms.Label();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_login = new System.Windows.Forms.Button();
            this.cmb_compcode = new System.Windows.Forms.ComboBox();
            this.lbl_company = new System.Windows.Forms.Label();
            this.cmb_comp = new System.Windows.Forms.ComboBox();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.lbl_password = new System.Windows.Forms.Label();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.lbl_login = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.pnl_bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.login);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(899, 46);
            this.pnl_top.TabIndex = 0;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // login
            // 
            this.login.AutoSize = true;
            this.login.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.login.Location = new System.Drawing.Point(19, 11);
            this.login.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(64, 28);
            this.login.TabIndex = 20;
            this.login.Text = "Login";
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.chk_remember);
            this.pnl_body.Controls.Add(this.pic_logo);
            this.pnl_body.Controls.Add(this.lbl_compcode);
            this.pnl_body.Controls.Add(this.pnl_bottom);
            this.pnl_body.Controls.Add(this.btn_cancel);
            this.pnl_body.Controls.Add(this.btn_login);
            this.pnl_body.Controls.Add(this.cmb_compcode);
            this.pnl_body.Controls.Add(this.lbl_company);
            this.pnl_body.Controls.Add(this.cmb_comp);
            this.pnl_body.Controls.Add(this.txt_password);
            this.pnl_body.Controls.Add(this.lbl_password);
            this.pnl_body.Controls.Add(this.txt_username);
            this.pnl_body.Controls.Add(this.lbl_login);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 46);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(899, 366);
            this.pnl_body.TabIndex = 1;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_body_Paint);
            // 
            // chk_remember
            // 
            this.chk_remember.AutoSize = true;
            this.chk_remember.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_remember.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_remember.FlatAppearance.BorderSize = 2;
            this.chk_remember.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_remember.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_remember.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_remember.ForeColor = System.Drawing.Color.White;
            this.chk_remember.Location = new System.Drawing.Point(676, 183);
            this.chk_remember.Margin = new System.Windows.Forms.Padding(4);
            this.chk_remember.Name = "chk_remember";
            this.chk_remember.Size = new System.Drawing.Size(125, 24);
            this.chk_remember.TabIndex = 46;
            this.chk_remember.Text = "Remember Me";
            this.chk_remember.UseVisualStyleBackColor = false;
            // 
            // pic_logo
            // 
            this.pic_logo.BackgroundImage = global::Manishee.Properties.Resources.Manishee_for_Billing_logo_2;
            this.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_logo.Location = new System.Drawing.Point(151, 41);
            this.pic_logo.Margin = new System.Windows.Forms.Padding(4);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(133, 124);
            this.pic_logo.TabIndex = 45;
            this.pic_logo.TabStop = false;
            // 
            // lbl_compcode
            // 
            this.lbl_compcode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_compcode.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_compcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_compcode.Location = new System.Drawing.Point(503, 185);
            this.lbl_compcode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_compcode.Name = "lbl_compcode";
            this.lbl_compcode.Size = new System.Drawing.Size(231, 16);
            this.lbl_compcode.TabIndex = 44;
            this.lbl_compcode.Text = "Manishee0001";
            this.lbl_compcode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Controls.Add(this.lbl_copyright);
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 332);
            this.pnl_bottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(899, 34);
            this.pnl_bottom.TabIndex = 43;
            // 
            // lbl_copyright
            // 
            this.lbl_copyright.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_copyright.AutoSize = true;
            this.lbl_copyright.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_copyright.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_copyright.Location = new System.Drawing.Point(571, 9);
            this.lbl_copyright.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_copyright.Name = "lbl_copyright";
            this.lbl_copyright.Size = new System.Drawing.Size(302, 19);
            this.lbl_copyright.TabIndex = 36;
            this.lbl_copyright.Text = "Copyright@2026 to Tera ERP Solutions V.1.1";
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_cancel.Location = new System.Drawing.Point(608, 242);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(4);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_cancel.Size = new System.Drawing.Size(137, 36);
            this.btn_cancel.TabIndex = 42;
            this.btn_cancel.Text = "&Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.White;
            this.btn_login.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_login.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_login.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_login.Location = new System.Drawing.Point(459, 242);
            this.btn_login.Margin = new System.Windows.Forms.Padding(4);
            this.btn_login.Name = "btn_login";
            this.btn_login.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_login.Size = new System.Drawing.Size(137, 36);
            this.btn_login.TabIndex = 41;
            this.btn_login.Text = "&Login";
            this.btn_login.UseVisualStyleBackColor = false;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // cmb_compcode
            // 
            this.cmb_compcode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cmb_compcode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_compcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_compcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_compcode.FormattingEnabled = true;
            this.cmb_compcode.Location = new System.Drawing.Point(457, 185);
            this.cmb_compcode.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_compcode.Name = "cmb_compcode";
            this.cmb_compcode.Size = new System.Drawing.Size(72, 28);
            this.cmb_compcode.TabIndex = 40;
            this.cmb_compcode.Visible = false;
            this.cmb_compcode.SelectedIndexChanged += new System.EventHandler(this.cmb_compcode_SelectedIndexChanged);
            // 
            // lbl_company
            // 
            this.lbl_company.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_company.AutoSize = true;
            this.lbl_company.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_company.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_company.Location = new System.Drawing.Point(327, 153);
            this.lbl_company.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_company.Name = "lbl_company";
            this.lbl_company.Size = new System.Drawing.Size(75, 20);
            this.lbl_company.TabIndex = 39;
            this.lbl_company.Text = "Company";
            // 
            // cmb_comp
            // 
            this.cmb_comp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_comp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_comp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_comp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_comp.FormattingEnabled = true;
            this.cmb_comp.Location = new System.Drawing.Point(457, 149);
            this.cmb_comp.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_comp.Name = "cmb_comp";
            this.cmb_comp.Size = new System.Drawing.Size(339, 28);
            this.cmb_comp.TabIndex = 38;
            this.cmb_comp.TabStop = false;
            this.cmb_comp.SelectedIndexChanged += new System.EventHandler(this.cmb_comp_SelectedIndexChanged);
            this.cmb_comp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmb_comp_KeyPress);
            // 
            // txt_password
            // 
            this.txt_password.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_password.Location = new System.Drawing.Point(459, 89);
            this.txt_password.Margin = new System.Windows.Forms.Padding(4);
            this.txt_password.Name = "txt_password";
            this.txt_password.Size = new System.Drawing.Size(337, 27);
            this.txt_password.TabIndex = 37;
            this.txt_password.UseSystemPasswordChar = true;
            this.txt_password.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_password_KeyPress);
            // 
            // lbl_password
            // 
            this.lbl_password.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_password.AutoSize = true;
            this.lbl_password.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_password.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_password.Location = new System.Drawing.Point(327, 92);
            this.lbl_password.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_password.Name = "lbl_password";
            this.lbl_password.Size = new System.Drawing.Size(76, 20);
            this.lbl_password.TabIndex = 36;
            this.lbl_password.Text = "Password";
            // 
            // txt_username
            // 
            this.txt_username.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_username.Location = new System.Drawing.Point(459, 33);
            this.txt_username.Margin = new System.Windows.Forms.Padding(4);
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(337, 27);
            this.txt_username.TabIndex = 34;
            this.txt_username.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_username_KeyPress);
            // 
            // lbl_login
            // 
            this.lbl_login.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_login.AutoSize = true;
            this.lbl_login.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_login.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_login.Location = new System.Drawing.Point(327, 37);
            this.lbl_login.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_login.Name = "lbl_login";
            this.lbl_login.Size = new System.Drawing.Size(80, 20);
            this.lbl_login.TabIndex = 35;
            this.lbl_login.Text = "Username";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_login;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_cancel;
            // 
            // frm_login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(899, 412);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_login";
            this.Load += new System.EventHandler(this.frm_login_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.pnl_bottom.ResumeLayout(false);
            this.pnl_bottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label lbl_password;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.Label lbl_login;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.ComboBox cmb_comp;
        private System.Windows.Forms.Label lbl_company;
        private System.Windows.Forms.ComboBox cmb_compcode;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Label login;
        private System.Windows.Forms.Button btn_cancel;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Label lbl_copyright;
        private System.Windows.Forms.Label lbl_compcode;
        private System.Windows.Forms.PictureBox pic_logo;
        private System.Windows.Forms.CheckBox chk_remember;
    }
}