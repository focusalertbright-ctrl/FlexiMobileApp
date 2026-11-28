namespace Manishee
{
    partial class frm_Mprintsetting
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_head = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_pnt = new System.Windows.Forms.Label();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.cmb_vouchertype = new System.Windows.Forms.ComboBox();
            this.lbl_vouchertype = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grp_srch = new System.Windows.Forms.GroupBox();
            this.txt_name_search = new System.Windows.Forms.TextBox();
            this.lbl_name_search = new System.Windows.Forms.Label();
            this.lbl_mulf = new System.Windows.Forms.Label();
            this.lbl_fullpath = new System.Windows.Forms.Label();
            this.btn_choosefiles = new System.Windows.Forms.Button();
            this.lbl_selectfile = new System.Windows.Forms.Label();
            this.chk_setactive = new System.Windows.Forms.CheckBox();
            this.chk_active = new System.Windows.Forms.CheckBox();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.dgv_printsetting = new System.Windows.Forms.DataGridView();
            this.txt_flg = new System.Windows.Forms.TextBox();
            this.pnl_head.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.grp_srch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_printsetting)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_head.Controls.Add(this.txt_flg);
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_clear);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.txt_mid);
            this.pnl_head.Controls.Add(this.lbl_pnt);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(1040, 53);
            this.pnl_head.TabIndex = 1;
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
            this.btn_close.Location = new System.Drawing.Point(943, 14);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 84;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click_1);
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
            this.btn_clear.Location = new System.Drawing.Point(840, 14);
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
            this.btn_save.Location = new System.Drawing.Point(728, 14);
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
            this.txt_mid.Location = new System.Drawing.Point(134, 18);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 62;
            this.txt_mid.Visible = false;
            // 
            // lbl_pnt
            // 
            this.lbl_pnt.AutoSize = true;
            this.lbl_pnt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pnt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_pnt.Location = new System.Drawing.Point(23, 19);
            this.lbl_pnt.Name = "lbl_pnt";
            this.lbl_pnt.Size = new System.Drawing.Size(113, 21);
            this.lbl_pnt.TabIndex = 19;
            this.lbl_pnt.Text = "Print Settings";
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 587);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1040, 53);
            this.pnl_buttom.TabIndex = 2;
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.cmb_vouchertype);
            this.pnl_center.Controls.Add(this.lbl_vouchertype);
            this.pnl_center.Controls.Add(this.label1);
            this.pnl_center.Controls.Add(this.grp_srch);
            this.pnl_center.Controls.Add(this.lbl_mulf);
            this.pnl_center.Controls.Add(this.lbl_fullpath);
            this.pnl_center.Controls.Add(this.btn_choosefiles);
            this.pnl_center.Controls.Add(this.lbl_selectfile);
            this.pnl_center.Controls.Add(this.chk_setactive);
            this.pnl_center.Controls.Add(this.chk_active);
            this.pnl_center.Controls.Add(this.txt_name);
            this.pnl_center.Controls.Add(this.dgv_printsetting);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1040, 534);
            this.pnl_center.TabIndex = 3;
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
            this.cmb_vouchertype.Location = new System.Drawing.Point(571, 16);
            this.cmb_vouchertype.Name = "cmb_vouchertype";
            this.cmb_vouchertype.Size = new System.Drawing.Size(275, 23);
            this.cmb_vouchertype.TabIndex = 184;
            // 
            // lbl_vouchertype
            // 
            this.lbl_vouchertype.AutoSize = true;
            this.lbl_vouchertype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_vouchertype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_vouchertype.Location = new System.Drawing.Point(436, 19);
            this.lbl_vouchertype.Name = "lbl_vouchertype";
            this.lbl_vouchertype.Size = new System.Drawing.Size(82, 15);
            this.lbl_vouchertype.TabIndex = 183;
            this.lbl_vouchertype.Text = "VoucherType ";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label1.Location = new System.Drawing.Point(24, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 15);
            this.label1.TabIndex = 182;
            this.label1.Text = "Name";
            // 
            // grp_srch
            // 
            this.grp_srch.Controls.Add(this.txt_name_search);
            this.grp_srch.Controls.Add(this.lbl_name_search);
            this.grp_srch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_srch.Location = new System.Drawing.Point(26, 189);
            this.grp_srch.Name = "grp_srch";
            this.grp_srch.Size = new System.Drawing.Size(292, 76);
            this.grp_srch.TabIndex = 180;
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
            // 
            // lbl_name_search
            // 
            this.lbl_name_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name_search.AutoSize = true;
            this.lbl_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name_search.Location = new System.Drawing.Point(16, 20);
            this.lbl_name_search.Name = "lbl_name_search";
            this.lbl_name_search.Size = new System.Drawing.Size(40, 15);
            this.lbl_name_search.TabIndex = 45;
            this.lbl_name_search.Text = "Name";
            // 
            // lbl_mulf
            // 
            this.lbl_mulf.AutoSize = true;
            this.lbl_mulf.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mulf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_mulf.Location = new System.Drawing.Point(255, 147);
            this.lbl_mulf.Name = "lbl_mulf";
            this.lbl_mulf.Size = new System.Drawing.Size(0, 21);
            this.lbl_mulf.TabIndex = 179;
            // 
            // lbl_fullpath
            // 
            this.lbl_fullpath.AutoSize = true;
            this.lbl_fullpath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fullpath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_fullpath.Location = new System.Drawing.Point(411, 153);
            this.lbl_fullpath.Name = "lbl_fullpath";
            this.lbl_fullpath.Size = new System.Drawing.Size(0, 21);
            this.lbl_fullpath.TabIndex = 178;
            this.lbl_fullpath.Visible = false;
            // 
            // btn_choosefiles
            // 
            this.btn_choosefiles.BackColor = System.Drawing.Color.White;
            this.btn_choosefiles.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_choosefiles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_choosefiles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_choosefiles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_choosefiles.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_choosefiles.Location = new System.Drawing.Point(134, 147);
            this.btn_choosefiles.Name = "btn_choosefiles";
            this.btn_choosefiles.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_choosefiles.Size = new System.Drawing.Size(102, 22);
            this.btn_choosefiles.TabIndex = 177;
            this.btn_choosefiles.TabStop = false;
            this.btn_choosefiles.Text = "Choose Files";
            this.btn_choosefiles.UseVisualStyleBackColor = false;
            this.btn_choosefiles.Click += new System.EventHandler(this.btn_choosefiles_Click);
            // 
            // lbl_selectfile
            // 
            this.lbl_selectfile.AutoSize = true;
            this.lbl_selectfile.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_selectfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_selectfile.Location = new System.Drawing.Point(22, 146);
            this.lbl_selectfile.Name = "lbl_selectfile";
            this.lbl_selectfile.Size = new System.Drawing.Size(87, 21);
            this.lbl_selectfile.TabIndex = 176;
            this.lbl_selectfile.Text = "Select FIle";
            // 
            // chk_setactive
            // 
            this.chk_setactive.AutoSize = true;
            this.chk_setactive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_setactive.Checked = true;
            this.chk_setactive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_setactive.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_setactive.FlatAppearance.BorderSize = 2;
            this.chk_setactive.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_setactive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_setactive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_setactive.ForeColor = System.Drawing.Color.White;
            this.chk_setactive.Location = new System.Drawing.Point(134, 98);
            this.chk_setactive.Name = "chk_setactive";
            this.chk_setactive.Size = new System.Drawing.Size(80, 19);
            this.chk_setactive.TabIndex = 175;
            this.chk_setactive.Text = "Set Default";
            this.chk_setactive.UseVisualStyleBackColor = false;
            // 
            // chk_active
            // 
            this.chk_active.AutoSize = true;
            this.chk_active.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_active.Checked = true;
            this.chk_active.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_active.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_active.FlatAppearance.BorderSize = 2;
            this.chk_active.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_active.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_active.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_active.ForeColor = System.Drawing.Color.White;
            this.chk_active.Location = new System.Drawing.Point(134, 60);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(56, 19);
            this.chk_active.TabIndex = 174;
            this.chk_active.Text = "Active";
            this.chk_active.UseVisualStyleBackColor = false;
            // 
            // txt_name
            // 
            this.txt_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name.Location = new System.Drawing.Point(134, 16);
            this.txt_name.MaxLength = 100;
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(275, 23);
            this.txt_name.TabIndex = 173;
            this.txt_name.TextChanged += new System.EventHandler(this.txt_name_TextChanged);
            // 
            // dgv_printsetting
            // 
            this.dgv_printsetting.AllowUserToAddRows = false;
            this.dgv_printsetting.AllowUserToResizeColumns = false;
            this.dgv_printsetting.AllowUserToResizeRows = false;
            this.dgv_printsetting.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_printsetting.BackgroundColor = System.Drawing.Color.White;
            this.dgv_printsetting.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_printsetting.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_printsetting.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_printsetting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_printsetting.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_printsetting.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_printsetting.EnableHeadersVisualStyles = false;
            this.dgv_printsetting.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_printsetting.Location = new System.Drawing.Point(2, 378);
            this.dgv_printsetting.MultiSelect = false;
            this.dgv_printsetting.Name = "dgv_printsetting";
            this.dgv_printsetting.ReadOnly = true;
            this.dgv_printsetting.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_printsetting.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_printsetting.RowHeadersVisible = false;
            this.dgv_printsetting.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_printsetting.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_printsetting.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_printsetting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_printsetting.Size = new System.Drawing.Size(1117, 146);
            this.dgv_printsetting.TabIndex = 172;
            this.dgv_printsetting.TabStop = false;
            this.dgv_printsetting.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_printsetting_CellClick);
            // 
            // txt_flg
            // 
            this.txt_flg.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_flg.Location = new System.Drawing.Point(220, 18);
            this.txt_flg.MaxLength = 100;
            this.txt_flg.Name = "txt_flg";
            this.txt_flg.Size = new System.Drawing.Size(79, 23);
            this.txt_flg.TabIndex = 174;
            this.txt_flg.Visible = false;
            // 
            // frm_Mprintsetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 640);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frm_Mprintsetting";
            this.Text = "frm_Mprintsetting";
            this.Load += new System.EventHandler(this.frm_Mprintsetting_Load);
            this.Shown += new System.EventHandler(this.frm_Mprintsetting_Shown);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_printsetting)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_save;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_pnt;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.TextBox txt_name_search;
        private System.Windows.Forms.Label lbl_name_search;
        private System.Windows.Forms.Label lbl_mulf;
        private System.Windows.Forms.Label lbl_fullpath;
        private System.Windows.Forms.Button btn_choosefiles;
        private System.Windows.Forms.Label lbl_selectfile;
        private System.Windows.Forms.CheckBox chk_setactive;
        private System.Windows.Forms.CheckBox chk_active;
        public System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.DataGridView dgv_printsetting;
        private System.Windows.Forms.ComboBox cmb_vouchertype;
        private System.Windows.Forms.Label lbl_vouchertype;
        public System.Windows.Forms.TextBox txt_flg;


    }
}