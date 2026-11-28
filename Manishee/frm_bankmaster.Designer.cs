namespace Manishee
{
    partial class frm_bankmaster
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_head = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_taxmaster = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_master = new System.Windows.Forms.TabControl();
            this.tab_main = new System.Windows.Forms.TabPage();
            this.txt_bnkaddress = new System.Windows.Forms.TextBox();
            this.txt_bnkbranch = new System.Windows.Forms.TextBox();
            this.txt_bnkname = new System.Windows.Forms.TextBox();
            this.txt_comp_name = new System.Windows.Forms.TextBox();
            this.txt_ifscc = new System.Windows.Forms.TextBox();
            this.txt_accno = new System.Windows.Forms.TextBox();
            this.grp_srch = new System.Windows.Forms.GroupBox();
            this.txt_name_search = new System.Windows.Forms.TextBox();
            this.lbl_name_search = new System.Windows.Forms.Label();
            this.lbl_CGST = new System.Windows.Forms.Label();
            this.lbl_bankname = new System.Windows.Forms.Label();
            this.lbl_bankbranch = new System.Windows.Forms.Label();
            this.lbl_ifsccode = new System.Windows.Forms.Label();
            this.lbl_accno = new System.Windows.Forms.Label();
            this.lbl_name = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.dgv_bankmaster = new System.Windows.Forms.DataGridView();
            this.pnl_head.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_master.SuspendLayout();
            this.tab_main.SuspendLayout();
            this.grp_srch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bankmaster)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_delete);
            this.pnl_head.Controls.Add(this.btn_clear);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.txt_mid);
            this.pnl_head.Controls.Add(this.lbl_taxmaster);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(1115, 53);
            this.pnl_head.TabIndex = 0;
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
            this.btn_close.Location = new System.Drawing.Point(993, 14);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 84;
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
            this.btn_delete.Location = new System.Drawing.Point(902, 13);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_delete.Size = new System.Drawing.Size(85, 29);
            this.btn_delete.TabIndex = 83;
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
            this.btn_clear.Location = new System.Drawing.Point(811, 13);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_clear.Size = new System.Drawing.Size(85, 29);
            this.btn_clear.TabIndex = 81;
            this.btn_clear.TabStop = false;
            this.btn_clear.Text = "      &New";
            this.btn_clear.UseVisualStyleBackColor = false;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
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
            this.btn_save.Location = new System.Drawing.Point(720, 14);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 63;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(133, 20);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 62;
            this.txt_mid.Visible = false;
            // 
            // lbl_taxmaster
            // 
            this.lbl_taxmaster.AutoSize = true;
            this.lbl_taxmaster.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_taxmaster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_taxmaster.Location = new System.Drawing.Point(23, 19);
            this.lbl_taxmaster.Name = "lbl_taxmaster";
            this.lbl_taxmaster.Size = new System.Drawing.Size(104, 21);
            this.lbl_taxmaster.TabIndex = 19;
            this.lbl_taxmaster.Text = "Bank Master";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 600);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1115, 50);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.tab_master);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1115, 547);
            this.pnl_center.TabIndex = 2;
            // 
            // tab_master
            // 
            this.tab_master.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_master.Controls.Add(this.tab_main);
            this.tab_master.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_master.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tab_master.Location = new System.Drawing.Point(0, 0);
            this.tab_master.Name = "tab_master";
            this.tab_master.SelectedIndex = 0;
            this.tab_master.Size = new System.Drawing.Size(1115, 547);
            this.tab_master.TabIndex = 0;
            // 
            // tab_main
            // 
            this.tab_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_main.Controls.Add(this.dgv_bankmaster);
            this.tab_main.Controls.Add(this.txt_bnkaddress);
            this.tab_main.Controls.Add(this.txt_bnkbranch);
            this.tab_main.Controls.Add(this.txt_bnkname);
            this.tab_main.Controls.Add(this.txt_comp_name);
            this.tab_main.Controls.Add(this.txt_ifscc);
            this.tab_main.Controls.Add(this.txt_accno);
            this.tab_main.Controls.Add(this.grp_srch);
            this.tab_main.Controls.Add(this.lbl_CGST);
            this.tab_main.Controls.Add(this.lbl_bankname);
            this.tab_main.Controls.Add(this.lbl_bankbranch);
            this.tab_main.Controls.Add(this.lbl_ifsccode);
            this.tab_main.Controls.Add(this.lbl_accno);
            this.tab_main.Controls.Add(this.lbl_name);
            this.tab_main.Location = new System.Drawing.Point(4, 4);
            this.tab_main.Name = "tab_main";
            this.tab_main.Padding = new System.Windows.Forms.Padding(3);
            this.tab_main.Size = new System.Drawing.Size(1107, 519);
            this.tab_main.TabIndex = 0;
            this.tab_main.Text = "Master";
            // 
            // txt_bnkaddress
            // 
            this.txt_bnkaddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bnkaddress.Location = new System.Drawing.Point(524, 18);
            this.txt_bnkaddress.MaxLength = 1000;
            this.txt_bnkaddress.Multiline = true;
            this.txt_bnkaddress.Name = "txt_bnkaddress";
            this.txt_bnkaddress.Size = new System.Drawing.Size(277, 72);
            this.txt_bnkaddress.TabIndex = 164;
            // 
            // txt_bnkbranch
            // 
            this.txt_bnkbranch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bnkbranch.Location = new System.Drawing.Point(127, 178);
            this.txt_bnkbranch.MaxLength = 100;
            this.txt_bnkbranch.Name = "txt_bnkbranch";
            this.txt_bnkbranch.Size = new System.Drawing.Size(275, 23);
            this.txt_bnkbranch.TabIndex = 163;
            // 
            // txt_bnkname
            // 
            this.txt_bnkname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bnkname.Location = new System.Drawing.Point(127, 138);
            this.txt_bnkname.MaxLength = 100;
            this.txt_bnkname.Name = "txt_bnkname";
            this.txt_bnkname.Size = new System.Drawing.Size(275, 23);
            this.txt_bnkname.TabIndex = 162;
            // 
            // txt_comp_name
            // 
            this.txt_comp_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_comp_name.Location = new System.Drawing.Point(127, 18);
            this.txt_comp_name.MaxLength = 100;
            this.txt_comp_name.Name = "txt_comp_name";
            this.txt_comp_name.Size = new System.Drawing.Size(275, 23);
            this.txt_comp_name.TabIndex = 161;
            // 
            // txt_ifscc
            // 
            this.txt_ifscc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ifscc.Location = new System.Drawing.Point(127, 100);
            this.txt_ifscc.MaxLength = 100;
            this.txt_ifscc.Name = "txt_ifscc";
            this.txt_ifscc.Size = new System.Drawing.Size(275, 23);
            this.txt_ifscc.TabIndex = 160;
            // 
            // txt_accno
            // 
            this.txt_accno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_accno.Location = new System.Drawing.Point(127, 60);
            this.txt_accno.MaxLength = 100;
            this.txt_accno.Name = "txt_accno";
            this.txt_accno.Size = new System.Drawing.Size(275, 23);
            this.txt_accno.TabIndex = 159;
            // 
            // grp_srch
            // 
            this.grp_srch.Controls.Add(this.txt_name_search);
            this.grp_srch.Controls.Add(this.lbl_name_search);
            this.grp_srch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_srch.Location = new System.Drawing.Point(23, 218);
            this.grp_srch.Name = "grp_srch";
            this.grp_srch.Size = new System.Drawing.Size(266, 76);
            this.grp_srch.TabIndex = 12;
            this.grp_srch.TabStop = false;
            this.grp_srch.Text = "Search";
            // 
            // txt_name_search
            // 
            this.txt_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name_search.Location = new System.Drawing.Point(18, 44);
            this.txt_name_search.Name = "txt_name_search";
            this.txt_name_search.Size = new System.Drawing.Size(234, 23);
            this.txt_name_search.TabIndex = 12;
            this.txt_name_search.TextChanged += new System.EventHandler(this.txt_name_search_TextChanged);
            this.txt_name_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_name_search_KeyPress);
            this.txt_name_search.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_name_search_KeyUp);
            // 
            // lbl_name_search
            // 
            this.lbl_name_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name_search.AutoSize = true;
            this.lbl_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name_search.Location = new System.Drawing.Point(15, 19);
            this.lbl_name_search.Name = "lbl_name_search";
            this.lbl_name_search.Size = new System.Drawing.Size(40, 15);
            this.lbl_name_search.TabIndex = 45;
            this.lbl_name_search.Text = "Name";
            // 
            // lbl_CGST
            // 
            this.lbl_CGST.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_CGST.AutoSize = true;
            this.lbl_CGST.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_CGST.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_CGST.Location = new System.Drawing.Point(422, 24);
            this.lbl_CGST.Name = "lbl_CGST";
            this.lbl_CGST.Size = new System.Drawing.Size(82, 15);
            this.lbl_CGST.TabIndex = 128;
            this.lbl_CGST.Text = "Bank Address";
            // 
            // lbl_bankname
            // 
            this.lbl_bankname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_bankname.AutoSize = true;
            this.lbl_bankname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bankname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_bankname.Location = new System.Drawing.Point(20, 141);
            this.lbl_bankname.Name = "lbl_bankname";
            this.lbl_bankname.Size = new System.Drawing.Size(71, 15);
            this.lbl_bankname.TabIndex = 126;
            this.lbl_bankname.Text = "Bank Name";
            // 
            // lbl_bankbranch
            // 
            this.lbl_bankbranch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_bankbranch.AutoSize = true;
            this.lbl_bankbranch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bankbranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_bankbranch.Location = new System.Drawing.Point(20, 181);
            this.lbl_bankbranch.Name = "lbl_bankbranch";
            this.lbl_bankbranch.Size = new System.Drawing.Size(77, 15);
            this.lbl_bankbranch.TabIndex = 124;
            this.lbl_bankbranch.Text = "Bank Branch";
            // 
            // lbl_ifsccode
            // 
            this.lbl_ifsccode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_ifsccode.AutoSize = true;
            this.lbl_ifsccode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ifsccode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_ifsccode.Location = new System.Drawing.Point(20, 105);
            this.lbl_ifsccode.Name = "lbl_ifsccode";
            this.lbl_ifsccode.Size = new System.Drawing.Size(62, 15);
            this.lbl_ifsccode.TabIndex = 36;
            this.lbl_ifsccode.Text = "IFSC Code";
            // 
            // lbl_accno
            // 
            this.lbl_accno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_accno.AutoSize = true;
            this.lbl_accno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_accno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_accno.Location = new System.Drawing.Point(20, 63);
            this.lbl_accno.Name = "lbl_accno";
            this.lbl_accno.Size = new System.Drawing.Size(72, 15);
            this.lbl_accno.TabIndex = 34;
            this.lbl_accno.Text = "Account No";
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(20, 21);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(94, 15);
            this.lbl_name.TabIndex = 32;
            this.lbl_name.Text = "Company Name";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this.btn_save;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_clear;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_delete;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_close;
            // 
            // bunifuElipse5
            // 
            this.bunifuElipse5.ElipseRadius = 25;
            this.bunifuElipse5.TargetControl = this;
            // 
            // dgv_bankmaster
            // 
            this.dgv_bankmaster.AllowUserToAddRows = false;
            this.dgv_bankmaster.AllowUserToResizeColumns = false;
            this.dgv_bankmaster.AllowUserToResizeRows = false;
            this.dgv_bankmaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_bankmaster.BackgroundColor = System.Drawing.Color.White;
            this.dgv_bankmaster.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_bankmaster.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_bankmaster.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_bankmaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_bankmaster.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_bankmaster.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_bankmaster.EnableHeadersVisualStyles = false;
            this.dgv_bankmaster.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_bankmaster.Location = new System.Drawing.Point(0, 300);
            this.dgv_bankmaster.MultiSelect = false;
            this.dgv_bankmaster.Name = "dgv_bankmaster";
            this.dgv_bankmaster.ReadOnly = true;
            this.dgv_bankmaster.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_bankmaster.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_bankmaster.RowHeadersVisible = false;
            this.dgv_bankmaster.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_bankmaster.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_bankmaster.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_bankmaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_bankmaster.Size = new System.Drawing.Size(1107, 212);
            this.dgv_bankmaster.TabIndex = 165;
            this.dgv_bankmaster.TabStop = false;
            this.dgv_bankmaster.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_bankmaster_CellClick);
            // 
            // frm_bankmaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_bankmaster";
            this.Text = "frm_taxmaster";
            this.Load += new System.EventHandler(this.frm_taxmaster_Load);
            this.Shown += new System.EventHandler(this.frm_taxmaster_Shown);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_master.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            this.tab_main.PerformLayout();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bankmaster)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.TabControl tab_master;
        private System.Windows.Forms.TabPage tab_main;
        private System.Windows.Forms.Label lbl_taxmaster;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Label lbl_accno;
        private System.Windows.Forms.Label lbl_ifsccode;
        private System.Windows.Forms.Label lbl_bankbranch;
        private System.Windows.Forms.Label lbl_bankname;
        private System.Windows.Forms.Label lbl_CGST;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.TextBox txt_name_search;
        private System.Windows.Forms.Label lbl_name_search;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        public System.Windows.Forms.TextBox txt_ifscc;
        public System.Windows.Forms.TextBox txt_accno;
        public System.Windows.Forms.TextBox txt_comp_name;
        public System.Windows.Forms.TextBox txt_bnkbranch;
        public System.Windows.Forms.TextBox txt_bnkname;
        private System.Windows.Forms.TextBox txt_bnkaddress;
        private System.Windows.Forms.DataGridView dgv_bankmaster;

    }
}