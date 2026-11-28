namespace Manishee
{
    partial class frm_role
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_rid = new System.Windows.Forms.TextBox();
            this.lbl_role = new System.Windows.Forms.Label();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.dgv_role = new System.Windows.Forms.DataGridView();
            this.lst_ristrict = new System.Windows.Forms.ListBox();
            this.lst_sve = new System.Windows.Forms.ListBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.pnl_rights = new System.Windows.Forms.Panel();
            this.chk_allowusercontrol = new System.Windows.Forms.CheckBox();
            this.chk_suspend = new System.Windows.Forms.CheckBox();
            this.chk_print = new System.Windows.Forms.CheckBox();
            this.chk_alownegativestock = new System.Windows.Forms.CheckBox();
            this.chk_customize = new System.Windows.Forms.CheckBox();
            this.chk_dsearch = new System.Windows.Forms.CheckBox();
            this.chk_move = new System.Windows.Forms.CheckBox();
            this.chk_delgrp = new System.Windows.Forms.CheckBox();
            this.chk_addgrp = new System.Windows.Forms.CheckBox();
            this.chk_delete = new System.Windows.Forms.CheckBox();
            this.chk_edit = new System.Windows.Forms.CheckBox();
            this.chk_add = new System.Windows.Forms.CheckBox();
            this.chk_view = new System.Windows.Forms.CheckBox();
            this.tree_role = new System.Windows.Forms.TreeView();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse7 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.btn_selectall = new System.Windows.Forms.Button();
            this.btn_deselect = new System.Windows.Forms.Button();
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_role)).BeginInit();
            this.pnl_rights.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_delete);
            this.pnl_top.Controls.Add(this.btn_clear);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.txt_rid);
            this.pnl_top.Controls.Add(this.lbl_role);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1040, 72);
            this.pnl_top.TabIndex = 1;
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
            this.btn_close.Location = new System.Drawing.Point(898, 26);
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
            this.btn_delete.Location = new System.Drawing.Point(808, 26);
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
            this.btn_clear.Location = new System.Drawing.Point(717, 25);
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
            this.btn_save.Location = new System.Drawing.Point(626, 26);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 79;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_rid
            // 
            this.txt_rid.AcceptsReturn = true;
            this.txt_rid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_rid.Location = new System.Drawing.Point(86, 26);
            this.txt_rid.MaxLength = 70;
            this.txt_rid.Name = "txt_rid";
            this.txt_rid.ReadOnly = true;
            this.txt_rid.Size = new System.Drawing.Size(40, 23);
            this.txt_rid.TabIndex = 63;
            this.txt_rid.Visible = false;
            // 
            // lbl_role
            // 
            this.lbl_role.AutoSize = true;
            this.lbl_role.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_role.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_role.Location = new System.Drawing.Point(25, 26);
            this.lbl_role.Name = "lbl_role";
            this.lbl_role.Size = new System.Drawing.Size(44, 21);
            this.lbl_role.TabIndex = 20;
            this.lbl_role.Text = "Role";
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.dgv_role);
            this.pnl_center.Controls.Add(this.lst_ristrict);
            this.pnl_center.Controls.Add(this.lst_sve);
            this.pnl_center.Controls.Add(this.txt_Name);
            this.pnl_center.Controls.Add(this.lbl_name);
            this.pnl_center.Controls.Add(this.pnl_rights);
            this.pnl_center.Controls.Add(this.tree_role);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 72);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1040, 568);
            this.pnl_center.TabIndex = 2;
            // 
            // dgv_role
            // 
            this.dgv_role.AllowUserToAddRows = false;
            this.dgv_role.AllowUserToResizeColumns = false;
            this.dgv_role.AllowUserToResizeRows = false;
            this.dgv_role.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_role.BackgroundColor = System.Drawing.Color.White;
            this.dgv_role.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_role.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_role.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgv_role.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_role.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgv_role.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_role.EnableHeadersVisualStyles = false;
            this.dgv_role.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_role.Location = new System.Drawing.Point(0, 373);
            this.dgv_role.MultiSelect = false;
            this.dgv_role.Name = "dgv_role";
            this.dgv_role.ReadOnly = true;
            this.dgv_role.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_role.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgv_role.RowHeadersVisible = false;
            this.dgv_role.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_role.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_role.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_role.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_role.Size = new System.Drawing.Size(1070, 164);
            this.dgv_role.TabIndex = 147;
            this.dgv_role.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_role_CellClick);
            this.dgv_role.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_role_CellContentClick);
            this.dgv_role.Click += new System.EventHandler(this.dgv_role_Click);
            // 
            // lst_ristrict
            // 
            this.lst_ristrict.FormattingEnabled = true;
            this.lst_ristrict.Location = new System.Drawing.Point(86, 172);
            this.lst_ristrict.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lst_ristrict.Name = "lst_ristrict";
            this.lst_ristrict.Size = new System.Drawing.Size(137, 69);
            this.lst_ristrict.TabIndex = 45;
            this.lst_ristrict.Visible = false;
            // 
            // lst_sve
            // 
            this.lst_sve.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lst_sve.FormattingEnabled = true;
            this.lst_sve.Location = new System.Drawing.Point(86, 65);
            this.lst_sve.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lst_sve.Name = "lst_sve";
            this.lst_sve.Size = new System.Drawing.Size(137, 69);
            this.lst_sve.TabIndex = 44;
            this.lst_sve.Visible = false;
            this.lst_sve.SelectedIndexChanged += new System.EventHandler(this.lst_sve_SelectedIndexChanged_1);
            // 
            // txt_Name
            // 
            this.txt_Name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Name.Location = new System.Drawing.Point(86, 15);
            this.txt_Name.MaxLength = 70;
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(275, 23);
            this.txt_Name.TabIndex = 43;
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(11, 21);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(40, 15);
            this.lbl_name.TabIndex = 42;
            this.lbl_name.Text = "Name";
            // 
            // pnl_rights
            // 
            this.pnl_rights.Controls.Add(this.btn_deselect);
            this.pnl_rights.Controls.Add(this.btn_selectall);
            this.pnl_rights.Controls.Add(this.chk_allowusercontrol);
            this.pnl_rights.Controls.Add(this.chk_suspend);
            this.pnl_rights.Controls.Add(this.chk_print);
            this.pnl_rights.Controls.Add(this.chk_alownegativestock);
            this.pnl_rights.Controls.Add(this.chk_customize);
            this.pnl_rights.Controls.Add(this.chk_dsearch);
            this.pnl_rights.Controls.Add(this.chk_move);
            this.pnl_rights.Controls.Add(this.chk_delgrp);
            this.pnl_rights.Controls.Add(this.chk_addgrp);
            this.pnl_rights.Controls.Add(this.chk_delete);
            this.pnl_rights.Controls.Add(this.chk_edit);
            this.pnl_rights.Controls.Add(this.chk_add);
            this.pnl_rights.Controls.Add(this.chk_view);
            this.pnl_rights.Location = new System.Drawing.Point(666, 13);
            this.pnl_rights.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_rights.Name = "pnl_rights";
            this.pnl_rights.Size = new System.Drawing.Size(363, 354);
            this.pnl_rights.TabIndex = 2;
            this.pnl_rights.Click += new System.EventHandler(this.pnl_rights_Click);
            this.pnl_rights.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_rights_Paint);
            // 
            // chk_allowusercontrol
            // 
            this.chk_allowusercontrol.AutoSize = true;
            this.chk_allowusercontrol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_allowusercontrol.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_allowusercontrol.FlatAppearance.BorderSize = 2;
            this.chk_allowusercontrol.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_allowusercontrol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_allowusercontrol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_allowusercontrol.ForeColor = System.Drawing.Color.White;
            this.chk_allowusercontrol.Location = new System.Drawing.Point(38, 323);
            this.chk_allowusercontrol.Name = "chk_allowusercontrol";
            this.chk_allowusercontrol.Size = new System.Drawing.Size(122, 19);
            this.chk_allowusercontrol.TabIndex = 26;
            this.chk_allowusercontrol.Text = "Allow User Control";
            this.chk_allowusercontrol.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_allowusercontrol.UseVisualStyleBackColor = false;
            // 
            // chk_suspend
            // 
            this.chk_suspend.AutoSize = true;
            this.chk_suspend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_suspend.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_suspend.FlatAppearance.BorderSize = 2;
            this.chk_suspend.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_suspend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_suspend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_suspend.ForeColor = System.Drawing.Color.White;
            this.chk_suspend.Location = new System.Drawing.Point(38, 297);
            this.chk_suspend.Name = "chk_suspend";
            this.chk_suspend.Size = new System.Drawing.Size(68, 19);
            this.chk_suspend.TabIndex = 25;
            this.chk_suspend.Text = "Suspend";
            this.chk_suspend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_suspend.UseVisualStyleBackColor = false;
            // 
            // chk_print
            // 
            this.chk_print.AutoSize = true;
            this.chk_print.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_print.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_print.FlatAppearance.BorderSize = 2;
            this.chk_print.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_print.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_print.ForeColor = System.Drawing.Color.White;
            this.chk_print.Location = new System.Drawing.Point(38, 271);
            this.chk_print.Name = "chk_print";
            this.chk_print.Size = new System.Drawing.Size(48, 19);
            this.chk_print.TabIndex = 24;
            this.chk_print.Text = "Print";
            this.chk_print.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_print.UseVisualStyleBackColor = false;
            // 
            // chk_alownegativestock
            // 
            this.chk_alownegativestock.AutoSize = true;
            this.chk_alownegativestock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_alownegativestock.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_alownegativestock.FlatAppearance.BorderSize = 2;
            this.chk_alownegativestock.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_alownegativestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_alownegativestock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_alownegativestock.ForeColor = System.Drawing.Color.White;
            this.chk_alownegativestock.Location = new System.Drawing.Point(38, 245);
            this.chk_alownegativestock.Name = "chk_alownegativestock";
            this.chk_alownegativestock.Size = new System.Drawing.Size(135, 19);
            this.chk_alownegativestock.TabIndex = 23;
            this.chk_alownegativestock.Text = "Allow Negative Stock";
            this.chk_alownegativestock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_alownegativestock.UseVisualStyleBackColor = false;
            // 
            // chk_customize
            // 
            this.chk_customize.AutoSize = true;
            this.chk_customize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_customize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_customize.FlatAppearance.BorderSize = 2;
            this.chk_customize.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_customize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_customize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_customize.ForeColor = System.Drawing.Color.White;
            this.chk_customize.Location = new System.Drawing.Point(38, 219);
            this.chk_customize.Name = "chk_customize";
            this.chk_customize.Size = new System.Drawing.Size(78, 19);
            this.chk_customize.TabIndex = 22;
            this.chk_customize.Text = "Add Fields";
            this.chk_customize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_customize.UseVisualStyleBackColor = false;
            // 
            // chk_dsearch
            // 
            this.chk_dsearch.AutoSize = true;
            this.chk_dsearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_dsearch.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_dsearch.FlatAppearance.BorderSize = 2;
            this.chk_dsearch.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_dsearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_dsearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_dsearch.ForeColor = System.Drawing.Color.White;
            this.chk_dsearch.Location = new System.Drawing.Point(38, 189);
            this.chk_dsearch.Name = "chk_dsearch";
            this.chk_dsearch.Size = new System.Drawing.Size(104, 19);
            this.chk_dsearch.TabIndex = 21;
            this.chk_dsearch.Text = "Detailed &Search";
            this.chk_dsearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_dsearch.UseVisualStyleBackColor = false;
            // 
            // chk_move
            // 
            this.chk_move.AutoSize = true;
            this.chk_move.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_move.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_move.FlatAppearance.BorderSize = 2;
            this.chk_move.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_move.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_move.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_move.ForeColor = System.Drawing.Color.White;
            this.chk_move.Location = new System.Drawing.Point(38, 163);
            this.chk_move.Name = "chk_move";
            this.chk_move.Size = new System.Drawing.Size(53, 19);
            this.chk_move.TabIndex = 20;
            this.chk_move.Text = "Move";
            this.chk_move.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chk_move.UseVisualStyleBackColor = false;
            // 
            // chk_delgrp
            // 
            this.chk_delgrp.AutoSize = true;
            this.chk_delgrp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_delgrp.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_delgrp.FlatAppearance.BorderSize = 2;
            this.chk_delgrp.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_delgrp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_delgrp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_delgrp.ForeColor = System.Drawing.Color.White;
            this.chk_delgrp.Location = new System.Drawing.Point(38, 137);
            this.chk_delgrp.Name = "chk_delgrp";
            this.chk_delgrp.Size = new System.Drawing.Size(92, 19);
            this.chk_delgrp.TabIndex = 19;
            this.chk_delgrp.Text = "Delete Group";
            this.chk_delgrp.UseVisualStyleBackColor = false;
            this.chk_delgrp.CheckedChanged += new System.EventHandler(this.chk_deletegrp_CheckedChanged);
            // 
            // chk_addgrp
            // 
            this.chk_addgrp.AutoSize = true;
            this.chk_addgrp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_addgrp.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_addgrp.FlatAppearance.BorderSize = 2;
            this.chk_addgrp.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_addgrp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_addgrp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_addgrp.ForeColor = System.Drawing.Color.White;
            this.chk_addgrp.Location = new System.Drawing.Point(38, 111);
            this.chk_addgrp.Name = "chk_addgrp";
            this.chk_addgrp.Size = new System.Drawing.Size(81, 19);
            this.chk_addgrp.TabIndex = 16;
            this.chk_addgrp.Text = "Add Group";
            this.chk_addgrp.UseVisualStyleBackColor = false;
            // 
            // chk_delete
            // 
            this.chk_delete.AutoSize = true;
            this.chk_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_delete.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_delete.FlatAppearance.BorderSize = 2;
            this.chk_delete.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_delete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_delete.ForeColor = System.Drawing.Color.White;
            this.chk_delete.Location = new System.Drawing.Point(38, 85);
            this.chk_delete.Name = "chk_delete";
            this.chk_delete.Size = new System.Drawing.Size(56, 19);
            this.chk_delete.TabIndex = 15;
            this.chk_delete.Text = "Delete";
            this.chk_delete.UseVisualStyleBackColor = false;
            // 
            // chk_edit
            // 
            this.chk_edit.AutoSize = true;
            this.chk_edit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_edit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_edit.FlatAppearance.BorderSize = 2;
            this.chk_edit.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_edit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_edit.ForeColor = System.Drawing.Color.White;
            this.chk_edit.Location = new System.Drawing.Point(38, 59);
            this.chk_edit.Name = "chk_edit";
            this.chk_edit.Size = new System.Drawing.Size(43, 19);
            this.chk_edit.TabIndex = 14;
            this.chk_edit.Text = "edit";
            this.chk_edit.UseVisualStyleBackColor = false;
            // 
            // chk_add
            // 
            this.chk_add.AutoSize = true;
            this.chk_add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_add.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_add.FlatAppearance.BorderSize = 2;
            this.chk_add.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_add.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_add.ForeColor = System.Drawing.Color.White;
            this.chk_add.Location = new System.Drawing.Point(38, 33);
            this.chk_add.Name = "chk_add";
            this.chk_add.Size = new System.Drawing.Size(45, 19);
            this.chk_add.TabIndex = 13;
            this.chk_add.Text = "Add";
            this.chk_add.UseVisualStyleBackColor = false;
            // 
            // chk_view
            // 
            this.chk_view.AutoSize = true;
            this.chk_view.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_view.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_view.FlatAppearance.BorderSize = 2;
            this.chk_view.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_view.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_view.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_view.ForeColor = System.Drawing.Color.White;
            this.chk_view.Location = new System.Drawing.Point(38, 7);
            this.chk_view.Name = "chk_view";
            this.chk_view.Size = new System.Drawing.Size(48, 19);
            this.chk_view.TabIndex = 12;
            this.chk_view.Text = "View";
            this.chk_view.UseVisualStyleBackColor = false;
            this.chk_view.Click += new System.EventHandler(this.chk_view_Click);
            // 
            // tree_role
            // 
            this.tree_role.Location = new System.Drawing.Point(383, 13);
            this.tree_role.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tree_role.Name = "tree_role";
            this.tree_role.Size = new System.Drawing.Size(248, 307);
            this.tree_role.TabIndex = 1;
            this.tree_role.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tree_role_AfterSelect);
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 609);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1040, 31);
            this.pnl_buttom.TabIndex = 3;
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
            // bunifuElipse7
            // 
            this.bunifuElipse7.ElipseRadius = 25;
            this.bunifuElipse7.TargetControl = this;
            // 
            // btn_selectall
            // 
            this.btn_selectall.BackColor = System.Drawing.Color.White;
            this.btn_selectall.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_selectall.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_selectall.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_selectall.Location = new System.Drawing.Point(255, 7);
            this.btn_selectall.Name = "btn_selectall";
            this.btn_selectall.Size = new System.Drawing.Size(85, 29);
            this.btn_selectall.TabIndex = 27;
            this.btn_selectall.Text = "SelectAll";
            this.btn_selectall.UseVisualStyleBackColor = false;
            this.btn_selectall.Click += new System.EventHandler(this.btn_selectall_Click);
            // 
            // btn_deselect
            // 
            this.btn_deselect.BackColor = System.Drawing.Color.White;
            this.btn_deselect.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_deselect.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_deselect.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_deselect.Location = new System.Drawing.Point(255, 42);
            this.btn_deselect.Name = "btn_deselect";
            this.btn_deselect.Size = new System.Drawing.Size(85, 29);
            this.btn_deselect.TabIndex = 28;
            this.btn_deselect.Text = "Deselect";
            this.btn_deselect.UseVisualStyleBackColor = false;
            this.btn_deselect.Click += new System.EventHandler(this.btn_deselect_Click);
            // 
            // frm_role
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 640);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frm_role";
            this.Text = "Frm_role";
            this.Load += new System.EventHandler(this.Frm_role_Load);
            this.Shown += new System.EventHandler(this.Frm_role_Shown);
            this.Click += new System.EventHandler(this.Frm_role_Click);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_role)).EndInit();
            this.pnl_rights.ResumeLayout(false);
            this.pnl_rights.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Label lbl_role;
        private System.Windows.Forms.TreeView tree_role;
        private System.Windows.Forms.Panel pnl_rights;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.CheckBox chk_addgrp;
        private System.Windows.Forms.CheckBox chk_delete;
        private System.Windows.Forms.CheckBox chk_edit;
        private System.Windows.Forms.CheckBox chk_add;
        private System.Windows.Forms.CheckBox chk_view;
        private System.Windows.Forms.Label lbl_name;
        public System.Windows.Forms.TextBox txt_Name;
        public System.Windows.Forms.TextBox txt_rid;
        private System.Windows.Forms.ListBox lst_sve;
        private System.Windows.Forms.ListBox lst_ristrict;
        private System.Windows.Forms.DataGridView dgv_role;
        private System.Windows.Forms.CheckBox chk_delgrp;
        private System.Windows.Forms.CheckBox chk_move;
        private System.Windows.Forms.CheckBox chk_customize;
        private System.Windows.Forms.CheckBox chk_dsearch;
        private System.Windows.Forms.CheckBox chk_print;
        private System.Windows.Forms.CheckBox chk_alownegativestock;
        private System.Windows.Forms.CheckBox chk_allowusercontrol;
        private System.Windows.Forms.CheckBox chk_suspend;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse7;
        private System.Windows.Forms.Button btn_deselect;
        private System.Windows.Forms.Button btn_selectall;

    }
}