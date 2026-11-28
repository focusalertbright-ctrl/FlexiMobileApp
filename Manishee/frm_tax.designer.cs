namespace Manishee
{
    partial class frm_tax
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
            this.button1 = new System.Windows.Forms.Button();
            this.chk_update = new System.Windows.Forms.CheckBox();
            this.pic_logo = new System.Windows.Forms.PictureBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_select = new System.Windows.Forms.Button();
            this.Master = new System.Windows.Forms.Label();
            this.cmb_product = new System.Windows.Forms.ComboBox();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_select_file = new System.Windows.Forms.Panel();
            this.btn_cancelfile = new System.Windows.Forms.Button();
            this.btn_ok = new System.Windows.Forms.Button();
            this.cmb_fileoption = new System.Windows.Forms.ComboBox();
            this.dgv_tax = new System.Windows.Forms.DataGridView();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.fName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Grpid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Printname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tamilname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Taxtype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IGST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CESS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tax10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.taxvoucher = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.user = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.creationdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.creationtime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lasteditdt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastedittime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnl_head.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.pnl_body.SuspendLayout();
            this.pnl_select_file.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tax)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_head.Controls.Add(this.button1);
            this.pnl_head.Controls.Add(this.chk_update);
            this.pnl_head.Controls.Add(this.pic_logo);
            this.pnl_head.Controls.Add(this.progressBar1);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_select);
            this.pnl_head.Controls.Add(this.Master);
            this.pnl_head.Controls.Add(this.cmb_product);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(1111, 57);
            this.pnl_head.TabIndex = 0;
            this.pnl_head.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_head_Paint);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(346, 15);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(179, 23);
            this.button1.TabIndex = 86;
            this.button1.Text = "Sample Excel File Download";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // chk_update
            // 
            this.chk_update.AutoSize = true;
            this.chk_update.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_update.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_update.FlatAppearance.BorderSize = 2;
            this.chk_update.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_update.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_update.ForeColor = System.Drawing.Color.White;
            this.chk_update.Location = new System.Drawing.Point(733, 18);
            this.chk_update.Name = "chk_update";
            this.chk_update.Size = new System.Drawing.Size(161, 17);
            this.chk_update.TabIndex = 85;
            this.chk_update.TabStop = false;
            this.chk_update.Text = "Update Data If Name Exists";
            this.chk_update.UseVisualStyleBackColor = false;
            this.chk_update.CheckedChanged += new System.EventHandler(this.chk_update_CheckedChanged);
            // 
            // pic_logo
            // 
            this.pic_logo.BackColor = System.Drawing.Color.LightGray;
            this.pic_logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic_logo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pic_logo.Image = global::Manishee.Properties.Resources.pictures;
            this.pic_logo.InitialImage = null;
            this.pic_logo.Location = new System.Drawing.Point(22, 38);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(108, 31);
            this.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_logo.TabIndex = 75;
            this.pic_logo.TabStop = false;
            this.pic_logo.Visible = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(541, 15);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(174, 23);
            this.progressBar1.TabIndex = 61;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_save.Location = new System.Drawing.Point(914, 12);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 60;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "&Import";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click_1);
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
            this.btn_close.Location = new System.Drawing.Point(1014, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 59;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_select
            // 
            this.btn_select.BackColor = System.Drawing.Color.White;
            this.btn_select.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_select.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_select.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_select.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_select.Location = new System.Drawing.Point(245, 12);
            this.btn_select.Name = "btn_select";
            this.btn_select.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_select.Size = new System.Drawing.Size(85, 29);
            this.btn_select.TabIndex = 58;
            this.btn_select.TabStop = false;
            this.btn_select.Text = "&Select File";
            this.btn_select.UseVisualStyleBackColor = false;
            this.btn_select.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // Master
            // 
            this.Master.AutoSize = true;
            this.Master.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Master.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.Master.Location = new System.Drawing.Point(18, 9);
            this.Master.Name = "Master";
            this.Master.Size = new System.Drawing.Size(36, 21);
            this.Master.TabIndex = 19;
            this.Master.Text = "Tax";
            // 
            // cmb_product
            // 
            this.cmb_product.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_product.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_product.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_product.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_product.FormattingEnabled = true;
            this.cmb_product.Items.AddRange(new object[] {
            "Tax Master"});
            this.cmb_product.Location = new System.Drawing.Point(78, 12);
            this.cmb_product.Name = "cmb_product";
            this.cmb_product.Size = new System.Drawing.Size(152, 23);
            this.cmb_product.TabIndex = 38;
            this.cmb_product.SelectedIndexChanged += new System.EventHandler(this.cmb_product_SelectedIndexChanged);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.pnl_select_file);
            this.pnl_body.Controls.Add(this.dgv_tax);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 57);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1111, 593);
            this.pnl_body.TabIndex = 1;
            // 
            // pnl_select_file
            // 
            this.pnl_select_file.Controls.Add(this.btn_cancelfile);
            this.pnl_select_file.Controls.Add(this.btn_ok);
            this.pnl_select_file.Controls.Add(this.cmb_fileoption);
            this.pnl_select_file.Location = new System.Drawing.Point(431, 184);
            this.pnl_select_file.Name = "pnl_select_file";
            this.pnl_select_file.Size = new System.Drawing.Size(260, 73);
            this.pnl_select_file.TabIndex = 7;
            this.pnl_select_file.Visible = false;
            // 
            // btn_cancelfile
            // 
            this.btn_cancelfile.BackColor = System.Drawing.Color.White;
            this.btn_cancelfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_cancelfile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_cancelfile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancelfile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancelfile.Location = new System.Drawing.Point(170, 38);
            this.btn_cancelfile.Name = "btn_cancelfile";
            this.btn_cancelfile.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_cancelfile.Size = new System.Drawing.Size(81, 29);
            this.btn_cancelfile.TabIndex = 60;
            this.btn_cancelfile.TabStop = false;
            this.btn_cancelfile.Text = "&Cancel";
            this.btn_cancelfile.UseVisualStyleBackColor = false;
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.White;
            this.btn_ok.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_ok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_ok.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.Location = new System.Drawing.Point(170, 3);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_ok.Size = new System.Drawing.Size(81, 29);
            this.btn_ok.TabIndex = 59;
            this.btn_ok.TabStop = false;
            this.btn_ok.Text = "&Ok";
            this.btn_ok.UseVisualStyleBackColor = false;
            // 
            // cmb_fileoption
            // 
            this.cmb_fileoption.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_fileoption.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_fileoption.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_fileoption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_fileoption.FormattingEnabled = true;
            this.cmb_fileoption.Location = new System.Drawing.Point(24, 27);
            this.cmb_fileoption.Name = "cmb_fileoption";
            this.cmb_fileoption.Size = new System.Drawing.Size(140, 23);
            this.cmb_fileoption.TabIndex = 39;
            // 
            // dgv_tax
            // 
            this.dgv_tax.AllowUserToResizeRows = false;
            this.dgv_tax.BackgroundColor = System.Drawing.Color.White;
            this.dgv_tax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_tax.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_tax.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_tax.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tax.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fName,
            this.Code,
            this.Grpid,
            this.Printname,
            this.Tamilname,
            this.Taxtype,
            this.CGST,
            this.SGST,
            this.IGST,
            this.CESS,
            this.tax1,
            this.tax2,
            this.tax3,
            this.tax4,
            this.tax5,
            this.tax6,
            this.tax7,
            this.tax8,
            this.tax9,
            this.tax10,
            this.taxvoucher,
            this.user,
            this.status,
            this.creationdt,
            this.creationtime,
            this.lasteditdt,
            this.lastedittime});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_tax.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_tax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_tax.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_tax.EnableHeadersVisualStyles = false;
            this.dgv_tax.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_tax.Location = new System.Drawing.Point(0, 0);
            this.dgv_tax.MultiSelect = false;
            this.dgv_tax.Name = "dgv_tax";
            this.dgv_tax.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_tax.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_tax.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_tax.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_tax.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_tax.Size = new System.Drawing.Size(1111, 593);
            this.dgv_tax.TabIndex = 5;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this.btn_save;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_close;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_select;
            // 
            // fName
            // 
            this.fName.HeaderText = "Name";
            this.fName.Name = "fName";
            this.fName.ReadOnly = true;
            this.fName.Width = 180;
            // 
            // Code
            // 
            this.Code.HeaderText = "Code";
            this.Code.Name = "Code";
            this.Code.ReadOnly = true;
            this.Code.Width = 70;
            // 
            // Grpid
            // 
            this.Grpid.HeaderText = "Grpid";
            this.Grpid.Name = "Grpid";
            this.Grpid.ReadOnly = true;
            // 
            // Printname
            // 
            this.Printname.HeaderText = "Printname";
            this.Printname.Name = "Printname";
            this.Printname.ReadOnly = true;
            // 
            // Tamilname
            // 
            this.Tamilname.HeaderText = "Tamilname";
            this.Tamilname.Name = "Tamilname";
            this.Tamilname.ReadOnly = true;
            // 
            // Taxtype
            // 
            this.Taxtype.HeaderText = "Taxtype";
            this.Taxtype.Name = "Taxtype";
            this.Taxtype.ReadOnly = true;
            // 
            // CGST
            // 
            this.CGST.HeaderText = "CGST";
            this.CGST.Name = "CGST";
            this.CGST.ReadOnly = true;
            // 
            // SGST
            // 
            this.SGST.HeaderText = "SGST";
            this.SGST.Name = "SGST";
            this.SGST.ReadOnly = true;
            // 
            // IGST
            // 
            this.IGST.HeaderText = "IGST";
            this.IGST.Name = "IGST";
            this.IGST.ReadOnly = true;
            // 
            // CESS
            // 
            this.CESS.HeaderText = "CESS";
            this.CESS.Name = "CESS";
            this.CESS.ReadOnly = true;
            // 
            // tax1
            // 
            this.tax1.HeaderText = "tax1";
            this.tax1.Name = "tax1";
            this.tax1.ReadOnly = true;
            // 
            // tax2
            // 
            this.tax2.HeaderText = "tax2";
            this.tax2.Name = "tax2";
            this.tax2.ReadOnly = true;
            // 
            // tax3
            // 
            this.tax3.HeaderText = "tax3";
            this.tax3.Name = "tax3";
            this.tax3.ReadOnly = true;
            // 
            // tax4
            // 
            this.tax4.HeaderText = "tax4";
            this.tax4.Name = "tax4";
            this.tax4.ReadOnly = true;
            // 
            // tax5
            // 
            this.tax5.HeaderText = "tax5";
            this.tax5.Name = "tax5";
            this.tax5.ReadOnly = true;
            // 
            // tax6
            // 
            this.tax6.HeaderText = "tax6";
            this.tax6.Name = "tax6";
            this.tax6.ReadOnly = true;
            // 
            // tax7
            // 
            this.tax7.HeaderText = "tax7";
            this.tax7.Name = "tax7";
            this.tax7.ReadOnly = true;
            // 
            // tax8
            // 
            this.tax8.HeaderText = "tax8";
            this.tax8.Name = "tax8";
            this.tax8.ReadOnly = true;
            // 
            // tax9
            // 
            this.tax9.HeaderText = "tax9";
            this.tax9.Name = "tax9";
            this.tax9.ReadOnly = true;
            // 
            // tax10
            // 
            this.tax10.HeaderText = "tax10";
            this.tax10.Name = "tax10";
            this.tax10.ReadOnly = true;
            // 
            // taxvoucher
            // 
            this.taxvoucher.HeaderText = "taxvoucher";
            this.taxvoucher.Name = "taxvoucher";
            this.taxvoucher.ReadOnly = true;
            // 
            // user
            // 
            this.user.HeaderText = "user";
            this.user.Name = "user";
            this.user.ReadOnly = true;
            // 
            // status
            // 
            this.status.HeaderText = "status";
            this.status.Name = "status";
            this.status.ReadOnly = true;
            // 
            // creationdt
            // 
            this.creationdt.HeaderText = "creationdt";
            this.creationdt.Name = "creationdt";
            this.creationdt.ReadOnly = true;
            // 
            // creationtime
            // 
            this.creationtime.HeaderText = "creationtime";
            this.creationtime.Name = "creationtime";
            this.creationtime.ReadOnly = true;
            // 
            // lasteditdt
            // 
            this.lasteditdt.HeaderText = "lasteditdt";
            this.lasteditdt.Name = "lasteditdt";
            this.lasteditdt.ReadOnly = true;
            // 
            // lastedittime
            // 
            this.lastedittime.HeaderText = "lastedittime";
            this.lastedittime.Name = "lastedittime";
            this.lastedittime.ReadOnly = true;
            // 
            // frm_tax
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 650);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_tax";
            this.Text = "Master Import";
            this.Shown += new System.EventHandler(this.frm_masterimp_Shown);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.pnl_body.ResumeLayout(false);
            this.pnl_select_file.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tax)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label Master;
        private System.Windows.Forms.ComboBox cmb_product;
        private System.Windows.Forms.Button btn_select;
        private System.Windows.Forms.DataGridView dgv_tax;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.ProgressBar progressBar1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.PictureBox pic_logo;
        private System.Windows.Forms.CheckBox chk_update;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel pnl_select_file;
        private System.Windows.Forms.Button btn_cancelfile;
        private System.Windows.Forms.Button btn_ok;
        private System.Windows.Forms.ComboBox cmb_fileoption;
        private System.Windows.Forms.DataGridViewTextBoxColumn fName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn Grpid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Printname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tamilname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Taxtype;
        private System.Windows.Forms.DataGridViewTextBoxColumn CGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn SGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn IGST;
        private System.Windows.Forms.DataGridViewTextBoxColumn CESS;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax1;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax2;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax3;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax4;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax5;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax6;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax7;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax8;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax9;
        private System.Windows.Forms.DataGridViewTextBoxColumn tax10;
        private System.Windows.Forms.DataGridViewTextBoxColumn taxvoucher;
        private System.Windows.Forms.DataGridViewTextBoxColumn user;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn creationdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn creationtime;
        private System.Windows.Forms.DataGridViewTextBoxColumn lasteditdt;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastedittime;
    }
}