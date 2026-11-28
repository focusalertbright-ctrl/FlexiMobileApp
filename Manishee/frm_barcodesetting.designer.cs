namespace Manishee
{
    partial class frm_barcodesetting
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_barcodesetting));
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.tab_barcodesetting = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgv_bar = new System.Windows.Forms.DataGridView();
            this.fid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fvouchertype = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.fbarlname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fwidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fheight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fleftmargin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fgap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fhorizontal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fvertical = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.fcol1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.fcol2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.pnl_head = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.pnl_center2 = new System.Windows.Forms.Panel();
            this.lbl_name = new System.Windows.Forms.Label();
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
            this.txt_name = new System.Windows.Forms.TextBox();
            this.dgv_barcodefile = new System.Windows.Forms.DataGridView();
            this.pnl_head2 = new System.Windows.Forms.Panel();
            this.btn_fileclose = new System.Windows.Forms.Button();
            this.btn_flieclear = new System.Windows.Forms.Button();
            this.btn_filesve = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_pnt = new System.Windows.Forms.Label();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_barcodesetting.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bar)).BeginInit();
            this.pnl_head.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.pnl_center2.SuspendLayout();
            this.grp_srch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_barcodefile)).BeginInit();
            this.pnl_head2.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 574);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1025, 59);
            this.pnl_buttom.TabIndex = 3;
            // 
            // tab_barcodesetting
            // 
            this.tab_barcodesetting.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_barcodesetting.Controls.Add(this.tabPage1);
            this.tab_barcodesetting.Controls.Add(this.tabPage2);
            this.tab_barcodesetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_barcodesetting.Location = new System.Drawing.Point(0, 0);
            this.tab_barcodesetting.Name = "tab_barcodesetting";
            this.tab_barcodesetting.SelectedIndex = 0;
            this.tab_barcodesetting.Size = new System.Drawing.Size(1025, 574);
            this.tab_barcodesetting.TabIndex = 70;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.tabPage1.Controls.Add(this.dgv_bar);
            this.tabPage1.Controls.Add(this.pnl_head);
            this.tabPage1.Location = new System.Drawing.Point(4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1017, 548);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Setting1";
            // 
            // dgv_bar
            // 
            this.dgv_bar.BackgroundColor = System.Drawing.Color.White;
            this.dgv_bar.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_bar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_bar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_bar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_bar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fid,
            this.fvouchertype,
            this.fbarlname,
            this.fwidth,
            this.fheight,
            this.fleftmargin,
            this.fgap,
            this.fhorizontal,
            this.fvertical,
            this.fcol1,
            this.fcol2});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_bar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_bar.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_bar.EnableHeadersVisualStyles = false;
            this.dgv_bar.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_bar.Location = new System.Drawing.Point(3, 81);
            this.dgv_bar.MultiSelect = false;
            this.dgv_bar.Name = "dgv_bar";
            this.dgv_bar.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_bar.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_bar.RowHeadersVisible = false;
            this.dgv_bar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_bar.Size = new System.Drawing.Size(1011, 464);
            this.dgv_bar.TabIndex = 79;
            this.dgv_bar.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_bar_CellEndEdit);
            this.dgv_bar.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_bar_CellLeave);
            this.dgv_bar.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_bar_CellMouseClick_1);
            this.dgv_bar.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgv_bar_CellValidating);
            this.dgv_bar.ColumnAdded += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dgv_bar_ColumnAdded);
            this.dgv_bar.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_bar_EditingControlShowing);
            this.dgv_bar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_bar_KeyDown);
            // 
            // fid
            // 
            this.fid.HeaderText = "Id";
            this.fid.Name = "fid";
            // 
            // fvouchertype
            // 
            this.fvouchertype.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.fvouchertype.HeaderText = "VoucherType";
            this.fvouchertype.Name = "fvouchertype";
            this.fvouchertype.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fvouchertype.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.fvouchertype.Width = 150;
            // 
            // fbarlname
            // 
            this.fbarlname.HeaderText = "LayoutName";
            this.fbarlname.Name = "fbarlname";
            this.fbarlname.Width = 150;
            // 
            // fwidth
            // 
            this.fwidth.HeaderText = "Width";
            this.fwidth.Name = "fwidth";
            this.fwidth.Width = 200;
            // 
            // fheight
            // 
            this.fheight.HeaderText = "Height";
            this.fheight.Name = "fheight";
            this.fheight.Width = 200;
            // 
            // fleftmargin
            // 
            this.fleftmargin.HeaderText = "Leftmargin";
            this.fleftmargin.Name = "fleftmargin";
            // 
            // fgap
            // 
            this.fgap.HeaderText = "Gap";
            this.fgap.Name = "fgap";
            // 
            // fhorizontal
            // 
            this.fhorizontal.HeaderText = "Horizontal";
            this.fhorizontal.Name = "fhorizontal";
            // 
            // fvertical
            // 
            this.fvertical.HeaderText = "Vertical";
            this.fvertical.Name = "fvertical";
            this.fvertical.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fvertical.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // fcol1
            // 
            this.fcol1.HeaderText = "Col1";
            this.fcol1.Name = "fcol1";
            this.fcol1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fcol1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // fcol2
            // 
            this.fcol2.HeaderText = "Col2";
            this.fcol2.Name = "fcol2";
            this.fcol2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fcol2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(3, 3);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(1011, 78);
            this.pnl_head.TabIndex = 3;
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(890, 24);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(102, 28);
            this.btn_close.TabIndex = 69;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click_2);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(766, 24);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(102, 28);
            this.btn_save.TabIndex = 68;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "&Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.tabPage2.Controls.Add(this.pnl_center2);
            this.tabPage2.Controls.Add(this.pnl_head2);
            this.tabPage2.Location = new System.Drawing.Point(4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1017, 548);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Setting2";
            // 
            // pnl_center2
            // 
            this.pnl_center2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center2.Controls.Add(this.lbl_name);
            this.pnl_center2.Controls.Add(this.cmb_vouchertype);
            this.pnl_center2.Controls.Add(this.lbl_vouchertype);
            this.pnl_center2.Controls.Add(this.label1);
            this.pnl_center2.Controls.Add(this.grp_srch);
            this.pnl_center2.Controls.Add(this.lbl_mulf);
            this.pnl_center2.Controls.Add(this.lbl_fullpath);
            this.pnl_center2.Controls.Add(this.btn_choosefiles);
            this.pnl_center2.Controls.Add(this.lbl_selectfile);
            this.pnl_center2.Controls.Add(this.txt_name);
            this.pnl_center2.Controls.Add(this.dgv_barcodefile);
            this.pnl_center2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center2.Location = new System.Drawing.Point(3, 56);
            this.pnl_center2.Name = "pnl_center2";
            this.pnl_center2.Size = new System.Drawing.Size(1011, 489);
            this.pnl_center2.TabIndex = 5;
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(22, 21);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(56, 21);
            this.lbl_name.TabIndex = 185;
            this.lbl_name.Text = "Name";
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
            this.lbl_vouchertype.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_vouchertype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_vouchertype.Location = new System.Drawing.Point(452, 14);
            this.lbl_vouchertype.Name = "lbl_vouchertype";
            this.lbl_vouchertype.Size = new System.Drawing.Size(113, 21);
            this.lbl_vouchertype.TabIndex = 183;
            this.lbl_vouchertype.Text = "VoucherType ";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label1.Location = new System.Drawing.Point(12, -23);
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
            this.grp_srch.Location = new System.Drawing.Point(26, 133);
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
            this.txt_name_search.Click += new System.EventHandler(this.txt_name_search_Click);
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
            this.lbl_mulf.Location = new System.Drawing.Point(257, 97);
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
            this.btn_choosefiles.Location = new System.Drawing.Point(134, 91);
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
            this.lbl_selectfile.Location = new System.Drawing.Point(22, 90);
            this.lbl_selectfile.Name = "lbl_selectfile";
            this.lbl_selectfile.Size = new System.Drawing.Size(87, 21);
            this.lbl_selectfile.TabIndex = 176;
            this.lbl_selectfile.Text = "Select FIle";
            // 
            // txt_name
            // 
            this.txt_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name.Location = new System.Drawing.Point(134, 19);
            this.txt_name.MaxLength = 100;
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(275, 23);
            this.txt_name.TabIndex = 173;
            // 
            // dgv_barcodefile
            // 
            this.dgv_barcodefile.AllowUserToAddRows = false;
            this.dgv_barcodefile.AllowUserToResizeColumns = false;
            this.dgv_barcodefile.AllowUserToResizeRows = false;
            this.dgv_barcodefile.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_barcodefile.BackgroundColor = System.Drawing.Color.White;
            this.dgv_barcodefile.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_barcodefile.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_barcodefile.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_barcodefile.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_barcodefile.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_barcodefile.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_barcodefile.EnableHeadersVisualStyles = false;
            this.dgv_barcodefile.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_barcodefile.Location = new System.Drawing.Point(0, 231);
            this.dgv_barcodefile.MultiSelect = false;
            this.dgv_barcodefile.Name = "dgv_barcodefile";
            this.dgv_barcodefile.ReadOnly = true;
            this.dgv_barcodefile.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_barcodefile.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_barcodefile.RowHeadersVisible = false;
            this.dgv_barcodefile.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_barcodefile.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_barcodefile.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_barcodefile.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_barcodefile.Size = new System.Drawing.Size(1011, 247);
            this.dgv_barcodefile.TabIndex = 172;
            this.dgv_barcodefile.TabStop = false;
            this.dgv_barcodefile.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_barcodefile_CellClick);
            // 
            // pnl_head2
            // 
            this.pnl_head2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_head2.Controls.Add(this.btn_fileclose);
            this.pnl_head2.Controls.Add(this.btn_flieclear);
            this.pnl_head2.Controls.Add(this.btn_filesve);
            this.pnl_head2.Controls.Add(this.txt_mid);
            this.pnl_head2.Controls.Add(this.lbl_pnt);
            this.pnl_head2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head2.Location = new System.Drawing.Point(3, 3);
            this.pnl_head2.Name = "pnl_head2";
            this.pnl_head2.Size = new System.Drawing.Size(1011, 53);
            this.pnl_head2.TabIndex = 3;
            // 
            // btn_fileclose
            // 
            this.btn_fileclose.BackColor = System.Drawing.Color.White;
            this.btn_fileclose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_fileclose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_fileclose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_fileclose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_fileclose.Image = global::Manishee.Properties.Resources.CloseManishee;
            this.btn_fileclose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_fileclose.Location = new System.Drawing.Point(919, 14);
            this.btn_fileclose.Name = "btn_fileclose";
            this.btn_fileclose.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_fileclose.Size = new System.Drawing.Size(85, 29);
            this.btn_fileclose.TabIndex = 84;
            this.btn_fileclose.TabStop = false;
            this.btn_fileclose.Text = "      &Close";
            this.btn_fileclose.UseVisualStyleBackColor = false;
            this.btn_fileclose.Click += new System.EventHandler(this.btn_fileclose_Click);
            // 
            // btn_flieclear
            // 
            this.btn_flieclear.BackColor = System.Drawing.Color.White;
            this.btn_flieclear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_flieclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_flieclear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_flieclear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_flieclear.Image = global::Manishee.Properties.Resources.ManisheeNew1;
            this.btn_flieclear.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_flieclear.Location = new System.Drawing.Point(828, 14);
            this.btn_flieclear.Name = "btn_flieclear";
            this.btn_flieclear.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_flieclear.Size = new System.Drawing.Size(85, 29);
            this.btn_flieclear.TabIndex = 81;
            this.btn_flieclear.TabStop = false;
            this.btn_flieclear.Text = "      &New";
            this.btn_flieclear.UseVisualStyleBackColor = false;
            this.btn_flieclear.Click += new System.EventHandler(this.btn_flieclear_Click);
            // 
            // btn_filesve
            // 
            this.btn_filesve.BackColor = System.Drawing.Color.White;
            this.btn_filesve.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_filesve.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_filesve.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_filesve.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_filesve.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_filesve.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_filesve.Location = new System.Drawing.Point(737, 14);
            this.btn_filesve.Name = "btn_filesve";
            this.btn_filesve.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_filesve.Size = new System.Drawing.Size(85, 29);
            this.btn_filesve.TabIndex = 63;
            this.btn_filesve.TabStop = false;
            this.btn_filesve.Text = "      &Save";
            this.btn_filesve.UseVisualStyleBackColor = false;
            this.btn_filesve.Click += new System.EventHandler(this.btn_filesve_Click);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(148, 17);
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
            this.lbl_pnt.Size = new System.Drawing.Size(138, 21);
            this.lbl_pnt.TabIndex = 19;
            this.lbl_pnt.Text = "Barcode Settings";
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.tab_barcodesetting);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 0);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1025, 574);
            this.pnl_center.TabIndex = 5;
            // 
            // frm_barcodesetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1025, 633);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_buttom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_barcodesetting";
            this.Text = "Barcode Setting";
            this.Load += new System.EventHandler(this.frm_barcodesetting_Load);
            this.Shown += new System.EventHandler(this.frm_barcodesetting_Shown);
            this.tab_barcodesetting.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bar)).EndInit();
            this.pnl_head.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.pnl_center2.ResumeLayout(false);
            this.pnl_center2.PerformLayout();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_barcodefile)).EndInit();
            this.pnl_head2.ResumeLayout(false);
            this.pnl_head2.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.TabControl tab_barcodesetting;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel pnl_head2;
        private System.Windows.Forms.Button btn_fileclose;
        private System.Windows.Forms.Button btn_flieclear;
        private System.Windows.Forms.Button btn_filesve;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_pnt;
        private System.Windows.Forms.Panel pnl_center2;
        private System.Windows.Forms.ComboBox cmb_vouchertype;
        private System.Windows.Forms.Label lbl_vouchertype;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.TextBox txt_name_search;
        private System.Windows.Forms.Label lbl_name_search;
        private System.Windows.Forms.Label lbl_mulf;
        private System.Windows.Forms.Label lbl_fullpath;
        private System.Windows.Forms.Button btn_choosefiles;
        private System.Windows.Forms.Label lbl_selectfile;
        public System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.DataGridView dgv_barcodefile;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.DataGridView dgv_bar;
        private System.Windows.Forms.DataGridViewTextBoxColumn fid;
        private System.Windows.Forms.DataGridViewComboBoxColumn fvouchertype;
        private System.Windows.Forms.DataGridViewTextBoxColumn fbarlname;
        private System.Windows.Forms.DataGridViewTextBoxColumn fwidth;
        private System.Windows.Forms.DataGridViewTextBoxColumn fheight;
        private System.Windows.Forms.DataGridViewTextBoxColumn fleftmargin;
        private System.Windows.Forms.DataGridViewTextBoxColumn fgap;
        private System.Windows.Forms.DataGridViewTextBoxColumn fhorizontal;
        private System.Windows.Forms.DataGridViewComboBoxColumn fvertical;
        private System.Windows.Forms.DataGridViewComboBoxColumn fcol1;
        private System.Windows.Forms.DataGridViewComboBoxColumn fcol2;



    }
}