namespace Manishee
{
    partial class frm_fsetting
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_Get = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.btn_close = new System.Windows.Forms.Button();
            this.lbl_currencyheader = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.dgv_costcenter = new System.Windows.Forms.DataGridView();
            this.chk_costcenter = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.com_ffinid = new System.Windows.Forms.ComboBox();
            this.com_vind = new System.Windows.Forms.ComboBox();
            this.com_billadtmt = new System.Windows.Forms.ComboBox();
            this.lbl_vono = new System.Windows.Forms.Label();
            this.txt_fvno = new System.Windows.Forms.TextBox();
            this.lbl_currchange = new System.Windows.Forms.Label();
            this.lbl_currsymbol = new System.Windows.Forms.Label();
            this.lbl_currcode = new System.Windows.Forms.Label();
            this.lbl_currname = new System.Windows.Forms.Label();
            this.txt_fsuffix = new System.Windows.Forms.TextBox();
            this.txt_fprefix = new System.Windows.Forms.TextBox();
            this.SNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fcostcenter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fvoucherno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fvprefix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fvsuffix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fbilladjust = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.fcostcenterid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_costcenter)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.btn_Get);
            this.pnl_top.Controls.Add(this.txt_mid);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.lbl_currencyheader);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 53);
            this.pnl_top.TabIndex = 0;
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
            this.btn_save.Location = new System.Drawing.Point(834, 6);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 98;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click_1);
            // 
            // btn_Get
            // 
            this.btn_Get.BackColor = System.Drawing.Color.White;
            this.btn_Get.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_Get.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_Get.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Get.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Get.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_Get.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Get.Location = new System.Drawing.Point(925, 6);
            this.btn_Get.Name = "btn_Get";
            this.btn_Get.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_Get.Size = new System.Drawing.Size(85, 29);
            this.btn_Get.TabIndex = 97;
            this.btn_Get.TabStop = false;
            this.btn_Get.Text = "      &Get";
            this.btn_Get.UseVisualStyleBackColor = false;
            this.btn_Get.Click += new System.EventHandler(this.btn_Get_Click_1);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(201, 16);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 94;
            this.txt_mid.Visible = false;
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
            this.btn_close.Location = new System.Drawing.Point(1016, 6);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 28;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // lbl_currencyheader
            // 
            this.lbl_currencyheader.AutoSize = true;
            this.lbl_currencyheader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currencyheader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currencyheader.Location = new System.Drawing.Point(28, 14);
            this.lbl_currencyheader.Name = "lbl_currencyheader";
            this.lbl_currencyheader.Size = new System.Drawing.Size(167, 21);
            this.lbl_currencyheader.TabIndex = 27;
            this.lbl_currencyheader.Text = "FinancialyearSetting";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 609);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1115, 53);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.dgv_costcenter);
            this.pnl_body.Controls.Add(this.chk_costcenter);
            this.pnl_body.Controls.Add(this.label1);
            this.pnl_body.Controls.Add(this.com_ffinid);
            this.pnl_body.Controls.Add(this.com_vind);
            this.pnl_body.Controls.Add(this.com_billadtmt);
            this.pnl_body.Controls.Add(this.lbl_vono);
            this.pnl_body.Controls.Add(this.txt_fvno);
            this.pnl_body.Controls.Add(this.lbl_currchange);
            this.pnl_body.Controls.Add(this.lbl_currsymbol);
            this.pnl_body.Controls.Add(this.lbl_currcode);
            this.pnl_body.Controls.Add(this.lbl_currname);
            this.pnl_body.Controls.Add(this.txt_fsuffix);
            this.pnl_body.Controls.Add(this.txt_fprefix);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 53);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1115, 556);
            this.pnl_body.TabIndex = 2;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_body_Paint);
            // 
            // dgv_costcenter
            // 
            this.dgv_costcenter.AllowUserToAddRows = false;
            this.dgv_costcenter.AllowUserToDeleteRows = false;
            this.dgv_costcenter.AllowUserToResizeColumns = false;
            this.dgv_costcenter.AllowUserToResizeRows = false;
            this.dgv_costcenter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgv_costcenter.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.dgv_costcenter.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_costcenter.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_costcenter.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_costcenter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_costcenter.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNo,
            this.fcostcenter,
            this.fvoucherno,
            this.fvprefix,
            this.fvsuffix,
            this.fbilladjust,
            this.fcostcenterid});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_costcenter.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_costcenter.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_costcenter.EnableHeadersVisualStyles = false;
            this.dgv_costcenter.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_costcenter.Location = new System.Drawing.Point(34, 316);
            this.dgv_costcenter.MultiSelect = false;
            this.dgv_costcenter.Name = "dgv_costcenter";
            this.dgv_costcenter.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_costcenter.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_costcenter.RowHeadersVisible = false;
            this.dgv_costcenter.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_costcenter.Size = new System.Drawing.Size(465, 212);
            this.dgv_costcenter.TabIndex = 82;
            this.dgv_costcenter.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_costcenter_DataError);
            // 
            // chk_costcenter
            // 
            this.chk_costcenter.AutoSize = true;
            this.chk_costcenter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.chk_costcenter.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_costcenter.FlatAppearance.BorderSize = 2;
            this.chk_costcenter.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_costcenter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_costcenter.ForeColor = System.Drawing.Color.White;
            this.chk_costcenter.Location = new System.Drawing.Point(457, 282);
            this.chk_costcenter.Name = "chk_costcenter";
            this.chk_costcenter.Size = new System.Drawing.Size(85, 19);
            this.chk_costcenter.TabIndex = 81;
            this.chk_costcenter.Text = "Cost Center";
            this.chk_costcenter.UseVisualStyleBackColor = false;
            this.chk_costcenter.CheckedChanged += new System.EventHandler(this.chk_costcenter_CheckedChanged);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label1.Location = new System.Drawing.Point(31, 284);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 15);
            this.label1.TabIndex = 80;
            this.label1.Text = "Billwise Adjustment";
            // 
            // com_ffinid
            // 
            this.com_ffinid.FormattingEnabled = true;
            this.com_ffinid.Location = new System.Drawing.Point(157, 78);
            this.com_ffinid.Name = "com_ffinid";
            this.com_ffinid.Size = new System.Drawing.Size(277, 21);
            this.com_ffinid.TabIndex = 79;
            this.com_ffinid.SelectedIndexChanged += new System.EventHandler(this.com_ffinid_SelectedIndexChanged);
            this.com_ffinid.Leave += new System.EventHandler(this.com_ffinid_Leave);
            // 
            // com_vind
            // 
            this.com_vind.FormattingEnabled = true;
            this.com_vind.Location = new System.Drawing.Point(157, 28);
            this.com_vind.Name = "com_vind";
            this.com_vind.Size = new System.Drawing.Size(277, 21);
            this.com_vind.TabIndex = 78;
            this.com_vind.Leave += new System.EventHandler(this.com_vind_Leave);
            // 
            // com_billadtmt
            // 
            this.com_billadtmt.FormattingEnabled = true;
            this.com_billadtmt.Items.AddRange(new object[] {
            "Manual",
            "selection"});
            this.com_billadtmt.Location = new System.Drawing.Point(157, 278);
            this.com_billadtmt.Name = "com_billadtmt";
            this.com_billadtmt.Size = new System.Drawing.Size(277, 21);
            this.com_billadtmt.TabIndex = 77;
            // 
            // lbl_vono
            // 
            this.lbl_vono.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_vono.AutoSize = true;
            this.lbl_vono.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_vono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_vono.Location = new System.Drawing.Point(31, 133);
            this.lbl_vono.Name = "lbl_vono";
            this.lbl_vono.Size = new System.Drawing.Size(72, 15);
            this.lbl_vono.TabIndex = 76;
            this.lbl_vono.Text = "Voucher No";
            // 
            // txt_fvno
            // 
            this.txt_fvno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fvno.Location = new System.Drawing.Point(157, 130);
            this.txt_fvno.MaxLength = 100;
            this.txt_fvno.Name = "txt_fvno";
            this.txt_fvno.Size = new System.Drawing.Size(277, 23);
            this.txt_fvno.TabIndex = 75;
            this.txt_fvno.TextChanged += new System.EventHandler(this.txt_fvno_TextChanged);
            // 
            // lbl_currchange
            // 
            this.lbl_currchange.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currchange.AutoSize = true;
            this.lbl_currchange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currchange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currchange.Location = new System.Drawing.Point(31, 238);
            this.lbl_currchange.Name = "lbl_currchange";
            this.lbl_currchange.Size = new System.Drawing.Size(41, 15);
            this.lbl_currchange.TabIndex = 39;
            this.lbl_currchange.Text = "Suffix";
            // 
            // lbl_currsymbol
            // 
            this.lbl_currsymbol.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currsymbol.AutoSize = true;
            this.lbl_currsymbol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currsymbol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currsymbol.Location = new System.Drawing.Point(31, 80);
            this.lbl_currsymbol.Name = "lbl_currsymbol";
            this.lbl_currsymbol.Size = new System.Drawing.Size(68, 15);
            this.lbl_currsymbol.TabIndex = 38;
            this.lbl_currsymbol.Text = "Fincial Year";
            // 
            // lbl_currcode
            // 
            this.lbl_currcode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currcode.AutoSize = true;
            this.lbl_currcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currcode.Location = new System.Drawing.Point(31, 185);
            this.lbl_currcode.Name = "lbl_currcode";
            this.lbl_currcode.Size = new System.Drawing.Size(41, 15);
            this.lbl_currcode.TabIndex = 37;
            this.lbl_currcode.Text = "Prefix";
            // 
            // lbl_currname
            // 
            this.lbl_currname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currname.AutoSize = true;
            this.lbl_currname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currname.Location = new System.Drawing.Point(31, 30);
            this.lbl_currname.Name = "lbl_currname";
            this.lbl_currname.Size = new System.Drawing.Size(89, 15);
            this.lbl_currname.TabIndex = 36;
            this.lbl_currname.Text = "Voucher Name";
            // 
            // txt_fsuffix
            // 
            this.txt_fsuffix.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fsuffix.Location = new System.Drawing.Point(157, 230);
            this.txt_fsuffix.MaxLength = 10;
            this.txt_fsuffix.Name = "txt_fsuffix";
            this.txt_fsuffix.Size = new System.Drawing.Size(277, 23);
            this.txt_fsuffix.TabIndex = 6;
            // 
            // txt_fprefix
            // 
            this.txt_fprefix.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fprefix.Location = new System.Drawing.Point(157, 177);
            this.txt_fprefix.MaxLength = 10;
            this.txt_fprefix.Name = "txt_fprefix";
            this.txt_fprefix.Size = new System.Drawing.Size(277, 23);
            this.txt_fprefix.TabIndex = 5;
            this.txt_fprefix.TextChanged += new System.EventHandler(this.txt_fprefix_TextChanged);
            // 
            // SNo
            // 
            this.SNo.HeaderText = "SNo";
            this.SNo.Name = "SNo";
            this.SNo.ReadOnly = true;
            this.SNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.SNo.Width = 40;
            // 
            // fcostcenter
            // 
            this.fcostcenter.HeaderText = "CostCenter";
            this.fcostcenter.Name = "fcostcenter";
            this.fcostcenter.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // fvoucherno
            // 
            this.fvoucherno.HeaderText = "VoucherNo";
            this.fvoucherno.Name = "fvoucherno";
            this.fvoucherno.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // fvprefix
            // 
            this.fvprefix.HeaderText = "Prefix";
            this.fvprefix.Name = "fvprefix";
            this.fvprefix.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // fvsuffix
            // 
            this.fvsuffix.HeaderText = "Suffix";
            this.fvsuffix.Name = "fvsuffix";
            this.fvsuffix.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // fbilladjust
            // 
            this.fbilladjust.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.fbilladjust.HeaderText = "BillWise_Adjustment";
            this.fbilladjust.Items.AddRange(new object[] {
            "Manual",
            "selection"});
            this.fbilladjust.Name = "fbilladjust";
            this.fbilladjust.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fbilladjust.Width = 150;
            // 
            // fcostcenterid
            // 
            this.fcostcenterid.HeaderText = "CostCenterId";
            this.fcostcenterid.Name = "fcostcenterid";
            this.fcostcenterid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.fcostcenterid.Visible = false;
            // 
            // frm_fsetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 662);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_fsetting";
            this.Text = "frm_currency";
            this.Load += new System.EventHandler(this.frm_fsetting_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_costcenter)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label lbl_currencyheader;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.TextBox txt_fsuffix;
        private System.Windows.Forms.TextBox txt_fprefix;
        private System.Windows.Forms.Label lbl_currchange;
        private System.Windows.Forms.Label lbl_currsymbol;
        private System.Windows.Forms.Label lbl_currcode;
        private System.Windows.Forms.Label lbl_currname;
        private System.Windows.Forms.Label lbl_vono;
        private System.Windows.Forms.TextBox txt_fvno;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.ComboBox com_vind;
        private System.Windows.Forms.ComboBox com_billadtmt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox com_ffinid;
        private System.Windows.Forms.Button btn_Get;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.CheckBox chk_costcenter;
        private System.Windows.Forms.DataGridView dgv_costcenter;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn fcostcenter;
        private System.Windows.Forms.DataGridViewTextBoxColumn fvoucherno;
        private System.Windows.Forms.DataGridViewTextBoxColumn fvprefix;
        private System.Windows.Forms.DataGridViewTextBoxColumn fvsuffix;
        private System.Windows.Forms.DataGridViewComboBoxColumn fbilladjust;
        private System.Windows.Forms.DataGridViewTextBoxColumn fcostcenterid;
    }
}