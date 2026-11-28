namespace Manishee
{
    partial class frm_currencymaster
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
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_currencymaster = new System.Windows.Forms.Label();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_master = new System.Windows.Forms.TabControl();
            this.tab_main = new System.Windows.Forms.TabPage();
            this.pic_photo = new System.Windows.Forms.PictureBox();
            this.lbl_photo = new System.Windows.Forms.Label();
            this.btn_remove = new System.Windows.Forms.Button();
            this.lbl_currchange = new System.Windows.Forms.Label();
            this.lbl_AccDecimal = new System.Windows.Forms.Label();
            this.lbl_convrate = new System.Windows.Forms.Label();
            this.txt_currchange = new System.Windows.Forms.TextBox();
            this.txt_currAccDecimal = new System.Windows.Forms.TextBox();
            this.txt_convrate = new System.Windows.Forms.TextBox();
            this.lbl_currsymbol = new System.Windows.Forms.Label();
            this.txt_currsymbol = new System.Windows.Forms.TextBox();
            this.dgv_currency = new System.Windows.Forms.DataGridView();
            this.grp_currency = new System.Windows.Forms.GroupBox();
            this.txt_name_search = new System.Windows.Forms.TextBox();
            this.lbl_name_search = new System.Windows.Forms.Label();
            this.txt_code_search = new System.Windows.Forms.TextBox();
            this.lbl_code_search = new System.Windows.Forms.Label();
            this.txt_currcode = new System.Windows.Forms.TextBox();
            this.lbl_currcode = new System.Windows.Forms.Label();
            this.txt_currname = new System.Windows.Forms.TextBox();
            this.lbl_currname = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse6 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse7 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_head.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_master.SuspendLayout();
            this.tab_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_photo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currency)).BeginInit();
            this.grp_currency.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.Controls.Add(this.txt_mid);
            this.pnl_head.Controls.Add(this.lbl_currencymaster);
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_delete);
            this.pnl_head.Controls.Add(this.btn_clear);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(1115, 53);
            this.pnl_head.TabIndex = 0;
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(177, 20);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 91;
            this.txt_mid.Visible = false;
            this.txt_mid.TextChanged += new System.EventHandler(this.txt_mid_TextChanged);
            // 
            // lbl_currencymaster
            // 
            this.lbl_currencymaster.AutoSize = true;
            this.lbl_currencymaster.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currencymaster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currencymaster.Location = new System.Drawing.Point(21, 20);
            this.lbl_currencymaster.Name = "lbl_currencymaster";
            this.lbl_currencymaster.Size = new System.Drawing.Size(134, 21);
            this.lbl_currencymaster.TabIndex = 90;
            this.lbl_currencymaster.Text = "Currency Master";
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
            this.btn_close.Location = new System.Drawing.Point(976, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 89;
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
            this.btn_delete.Location = new System.Drawing.Point(885, 12);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_delete.Size = new System.Drawing.Size(85, 29);
            this.btn_delete.TabIndex = 88;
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
            this.btn_clear.Location = new System.Drawing.Point(794, 12);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_clear.Size = new System.Drawing.Size(85, 29);
            this.btn_clear.TabIndex = 87;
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
            this.btn_save.Location = new System.Drawing.Point(703, 12);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 86;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 530);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1115, 120);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.tab_master);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1115, 477);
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
            this.tab_master.Size = new System.Drawing.Size(1115, 477);
            this.tab_master.TabIndex = 0;
            // 
            // tab_main
            // 
            this.tab_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_main.Controls.Add(this.pic_photo);
            this.tab_main.Controls.Add(this.lbl_photo);
            this.tab_main.Controls.Add(this.btn_remove);
            this.tab_main.Controls.Add(this.lbl_currchange);
            this.tab_main.Controls.Add(this.lbl_AccDecimal);
            this.tab_main.Controls.Add(this.lbl_convrate);
            this.tab_main.Controls.Add(this.txt_currchange);
            this.tab_main.Controls.Add(this.txt_currAccDecimal);
            this.tab_main.Controls.Add(this.txt_convrate);
            this.tab_main.Controls.Add(this.lbl_currsymbol);
            this.tab_main.Controls.Add(this.txt_currsymbol);
            this.tab_main.Controls.Add(this.dgv_currency);
            this.tab_main.Controls.Add(this.grp_currency);
            this.tab_main.Controls.Add(this.txt_currcode);
            this.tab_main.Controls.Add(this.lbl_currcode);
            this.tab_main.Controls.Add(this.txt_currname);
            this.tab_main.Controls.Add(this.lbl_currname);
            this.tab_main.Location = new System.Drawing.Point(4, 4);
            this.tab_main.Name = "tab_main";
            this.tab_main.Padding = new System.Windows.Forms.Padding(3);
            this.tab_main.Size = new System.Drawing.Size(1107, 449);
            this.tab_main.TabIndex = 0;
            this.tab_main.Text = "Master";
            this.tab_main.Click += new System.EventHandler(this.tab_main_Click);
            // 
            // pic_photo
            // 
            this.pic_photo.BackColor = System.Drawing.Color.White;
            this.pic_photo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pic_photo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pic_photo.Image = global::Manishee.Properties.Resources.pictures;
            this.pic_photo.InitialImage = null;
            this.pic_photo.Location = new System.Drawing.Point(872, 47);
            this.pic_photo.Name = "pic_photo";
            this.pic_photo.Size = new System.Drawing.Size(151, 132);
            this.pic_photo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_photo.TabIndex = 161;
            this.pic_photo.TabStop = false;
            this.pic_photo.Click += new System.EventHandler(this.pic_photo_Click);
            // 
            // lbl_photo
            // 
            this.lbl_photo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_photo.AutoSize = true;
            this.lbl_photo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_photo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_photo.Location = new System.Drawing.Point(895, 17);
            this.lbl_photo.Name = "lbl_photo";
            this.lbl_photo.Size = new System.Drawing.Size(93, 15);
            this.lbl_photo.TabIndex = 160;
            this.lbl_photo.Text = "Currency Photo";
            // 
            // btn_remove
            // 
            this.btn_remove.BackColor = System.Drawing.Color.White;
            this.btn_remove.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_remove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_remove.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_remove.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_remove.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_remove.Location = new System.Drawing.Point(898, 211);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_remove.Size = new System.Drawing.Size(106, 27);
            this.btn_remove.TabIndex = 159;
            this.btn_remove.TabStop = false;
            this.btn_remove.Text = "&Remove Logo";
            this.btn_remove.UseVisualStyleBackColor = false;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // lbl_currchange
            // 
            this.lbl_currchange.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currchange.AutoSize = true;
            this.lbl_currchange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currchange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currchange.Location = new System.Drawing.Point(415, 33);
            this.lbl_currchange.Name = "lbl_currchange";
            this.lbl_currchange.Size = new System.Drawing.Size(48, 15);
            this.lbl_currchange.TabIndex = 157;
            this.lbl_currchange.Text = "Change";
            // 
            // lbl_AccDecimal
            // 
            this.lbl_AccDecimal.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_AccDecimal.AutoSize = true;
            this.lbl_AccDecimal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_AccDecimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_AccDecimal.Location = new System.Drawing.Point(415, 88);
            this.lbl_AccDecimal.Name = "lbl_AccDecimal";
            this.lbl_AccDecimal.Size = new System.Drawing.Size(72, 15);
            this.lbl_AccDecimal.TabIndex = 156;
            this.lbl_AccDecimal.Text = "AccDecimal";
            // 
            // lbl_convrate
            // 
            this.lbl_convrate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_convrate.AutoSize = true;
            this.lbl_convrate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_convrate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_convrate.Location = new System.Drawing.Point(415, 142);
            this.lbl_convrate.Name = "lbl_convrate";
            this.lbl_convrate.Size = new System.Drawing.Size(98, 15);
            this.lbl_convrate.TabIndex = 155;
            this.lbl_convrate.Text = "Conversion Rate";
            // 
            // txt_currchange
            // 
            this.txt_currchange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_currchange.Location = new System.Drawing.Point(530, 30);
            this.txt_currchange.MaxLength = 100;
            this.txt_currchange.Name = "txt_currchange";
            this.txt_currchange.Size = new System.Drawing.Size(275, 23);
            this.txt_currchange.TabIndex = 154;
            // 
            // txt_currAccDecimal
            // 
            this.txt_currAccDecimal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_currAccDecimal.Location = new System.Drawing.Point(530, 85);
            this.txt_currAccDecimal.MaxLength = 100;
            this.txt_currAccDecimal.Name = "txt_currAccDecimal";
            this.txt_currAccDecimal.Size = new System.Drawing.Size(275, 23);
            this.txt_currAccDecimal.TabIndex = 153;
            this.txt_currAccDecimal.TextChanged += new System.EventHandler(this.txt_currAccDecimal_TextChanged);
            // 
            // txt_convrate
            // 
            this.txt_convrate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_convrate.Location = new System.Drawing.Point(530, 139);
            this.txt_convrate.MaxLength = 100;
            this.txt_convrate.Name = "txt_convrate";
            this.txt_convrate.Size = new System.Drawing.Size(275, 23);
            this.txt_convrate.TabIndex = 152;
            // 
            // lbl_currsymbol
            // 
            this.lbl_currsymbol.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currsymbol.AutoSize = true;
            this.lbl_currsymbol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currsymbol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currsymbol.Location = new System.Drawing.Point(18, 142);
            this.lbl_currsymbol.Name = "lbl_currsymbol";
            this.lbl_currsymbol.Size = new System.Drawing.Size(48, 15);
            this.lbl_currsymbol.TabIndex = 151;
            this.lbl_currsymbol.Text = "Symbol";
            // 
            // txt_currsymbol
            // 
            this.txt_currsymbol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_currsymbol.Location = new System.Drawing.Point(104, 139);
            this.txt_currsymbol.MaxLength = 100;
            this.txt_currsymbol.Name = "txt_currsymbol";
            this.txt_currsymbol.Size = new System.Drawing.Size(275, 23);
            this.txt_currsymbol.TabIndex = 150;
            // 
            // dgv_currency
            // 
            this.dgv_currency.AllowUserToAddRows = false;
            this.dgv_currency.AllowUserToResizeColumns = false;
            this.dgv_currency.AllowUserToResizeRows = false;
            this.dgv_currency.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_currency.BackgroundColor = System.Drawing.Color.White;
            this.dgv_currency.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_currency.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_currency.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_currency.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_currency.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_currency.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_currency.EnableHeadersVisualStyles = false;
            this.dgv_currency.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_currency.Location = new System.Drawing.Point(-1, 283);
            this.dgv_currency.MultiSelect = false;
            this.dgv_currency.Name = "dgv_currency";
            this.dgv_currency.ReadOnly = true;
            this.dgv_currency.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_currency.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_currency.RowHeadersVisible = false;
            this.dgv_currency.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_currency.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_currency.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_currency.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_currency.Size = new System.Drawing.Size(1108, 163);
            this.dgv_currency.TabIndex = 149;
            this.dgv_currency.TabStop = false;
            this.dgv_currency.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_units_CellClick);
            this.dgv_currency.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_currency_CellContentClick);
            // 
            // grp_currency
            // 
            this.grp_currency.Controls.Add(this.txt_name_search);
            this.grp_currency.Controls.Add(this.lbl_name_search);
            this.grp_currency.Controls.Add(this.txt_code_search);
            this.grp_currency.Controls.Add(this.lbl_code_search);
            this.grp_currency.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_currency.Location = new System.Drawing.Point(21, 185);
            this.grp_currency.Name = "grp_currency";
            this.grp_currency.Size = new System.Drawing.Size(457, 92);
            this.grp_currency.TabIndex = 4;
            this.grp_currency.TabStop = false;
            this.grp_currency.Text = "Search";
            this.grp_currency.Enter += new System.EventHandler(this.grp_currency_Enter);
            // 
            // txt_name_search
            // 
            this.txt_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name_search.Location = new System.Drawing.Point(20, 50);
            this.txt_name_search.Name = "txt_name_search";
            this.txt_name_search.Size = new System.Drawing.Size(234, 23);
            this.txt_name_search.TabIndex = 4;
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
            this.lbl_name_search.Location = new System.Drawing.Point(100, 26);
            this.lbl_name_search.Name = "lbl_name_search";
            this.lbl_name_search.Size = new System.Drawing.Size(40, 15);
            this.lbl_name_search.TabIndex = 45;
            this.lbl_name_search.Text = "Name";
            // 
            // txt_code_search
            // 
            this.txt_code_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_code_search.Location = new System.Drawing.Point(276, 50);
            this.txt_code_search.Name = "txt_code_search";
            this.txt_code_search.Size = new System.Drawing.Size(156, 23);
            this.txt_code_search.TabIndex = 5;
            this.txt_code_search.TextChanged += new System.EventHandler(this.txt_code_search_TextChanged);
            this.txt_code_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_code_search_KeyPress);
            this.txt_code_search.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_code_search_KeyUp);
            // 
            // lbl_code_search
            // 
            this.lbl_code_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code_search.AutoSize = true;
            this.lbl_code_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code_search.Location = new System.Drawing.Point(341, 26);
            this.lbl_code_search.Name = "lbl_code_search";
            this.lbl_code_search.Size = new System.Drawing.Size(35, 15);
            this.lbl_code_search.TabIndex = 46;
            this.lbl_code_search.Text = "Code";
            // 
            // txt_currcode
            // 
            this.txt_currcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_currcode.Location = new System.Drawing.Point(104, 85);
            this.txt_currcode.MaxLength = 50;
            this.txt_currcode.Name = "txt_currcode";
            this.txt_currcode.Size = new System.Drawing.Size(275, 23);
            this.txt_currcode.TabIndex = 2;
            // 
            // lbl_currcode
            // 
            this.lbl_currcode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currcode.AutoSize = true;
            this.lbl_currcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currcode.Location = new System.Drawing.Point(18, 88);
            this.lbl_currcode.Name = "lbl_currcode";
            this.lbl_currcode.Size = new System.Drawing.Size(35, 15);
            this.lbl_currcode.TabIndex = 35;
            this.lbl_currcode.Text = "Code";
            // 
            // txt_currname
            // 
            this.txt_currname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_currname.Location = new System.Drawing.Point(104, 30);
            this.txt_currname.MaxLength = 100;
            this.txt_currname.Name = "txt_currname";
            this.txt_currname.Size = new System.Drawing.Size(275, 23);
            this.txt_currname.TabIndex = 1;
            // 
            // lbl_currname
            // 
            this.lbl_currname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_currname.AutoSize = true;
            this.lbl_currname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_currname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_currname.Location = new System.Drawing.Point(18, 33);
            this.lbl_currname.Name = "lbl_currname";
            this.lbl_currname.Size = new System.Drawing.Size(40, 15);
            this.lbl_currname.TabIndex = 33;
            this.lbl_currname.Text = "Name";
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
            // bunifuElipse6
            // 
            this.bunifuElipse6.ElipseRadius = 25;
            this.bunifuElipse6.TargetControl = this.btn_remove;
            // 
            // bunifuElipse7
            // 
            this.bunifuElipse7.ElipseRadius = 25;
            this.bunifuElipse7.TargetControl = this.pic_photo;
            // 
            // frm_currencymaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_currencymaster";
            this.Text = "frm_unitsmaster";
            this.Load += new System.EventHandler(this.frm_unitsmaster_Load);
            this.Shown += new System.EventHandler(this.frm_unitsmaster_Shown);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_master.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            this.tab_main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_photo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currency)).EndInit();
            this.grp_currency.ResumeLayout(false);
            this.grp_currency.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.TabControl tab_master;
        private System.Windows.Forms.TabPage tab_main;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Label lbl_currencymaster;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_currname;
        public System.Windows.Forms.TextBox txt_currname;
        private System.Windows.Forms.Label lbl_currcode;
        private System.Windows.Forms.TextBox txt_currcode;
        private System.Windows.Forms.GroupBox grp_currency;
        private System.Windows.Forms.TextBox txt_name_search;
        private System.Windows.Forms.Label lbl_name_search;
        private System.Windows.Forms.TextBox txt_code_search;
        private System.Windows.Forms.Label lbl_code_search;
        private System.Windows.Forms.DataGridView dgv_currency;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.Label lbl_currchange;
        private System.Windows.Forms.Label lbl_AccDecimal;
        private System.Windows.Forms.Label lbl_convrate;
        public System.Windows.Forms.TextBox txt_currchange;
        public System.Windows.Forms.TextBox txt_currAccDecimal;
        public System.Windows.Forms.TextBox txt_convrate;
        private System.Windows.Forms.Label lbl_currsymbol;
        public System.Windows.Forms.TextBox txt_currsymbol;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.Label lbl_photo;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse6;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse7;
        private System.Windows.Forms.PictureBox pic_photo;
    }
}