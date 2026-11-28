namespace Manishee
{
    partial class frm_salespricebook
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
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_salespricebook = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_master = new System.Windows.Forms.TabControl();
            this.tab_main = new System.Windows.Forms.TabPage();
            this.cmb_costcenter = new System.Windows.Forms.ComboBox();
            this.lbl_costcenter = new System.Windows.Forms.Label();
            this.cmb_warehouse = new System.Windows.Forms.ComboBox();
            this.lbl_warehouse = new System.Windows.Forms.Label();
            this.cmb_customer = new System.Windows.Forms.ComboBox();
            this.lbl_customer = new System.Windows.Forms.Label();
            this.txt_datefrom = new System.Windows.Forms.MaskedTextBox();
            this.lbl_datefrom = new System.Windows.Forms.Label();
            this.btn_get = new System.Windows.Forms.Button();
            this.cmb_price_book = new System.Windows.Forms.ComboBox();
            this.cmb_product = new System.Windows.Forms.ComboBox();
            this.lbl_product = new System.Windows.Forms.Label();
            this.lbl_pricebookid = new System.Windows.Forms.Label();
            this.txt_selling_rate5 = new System.Windows.Forms.TextBox();
            this.lbl_sellingrate5 = new System.Windows.Forms.Label();
            this.txt_selling_rate4 = new System.Windows.Forms.TextBox();
            this.lbl_sellingrate4 = new System.Windows.Forms.Label();
            this.txt_selling_rate3 = new System.Windows.Forms.TextBox();
            this.lbl_sellingrate3 = new System.Windows.Forms.Label();
            this.txt_selling_rate2 = new System.Windows.Forms.TextBox();
            this.lbl_sellingrate2 = new System.Windows.Forms.Label();
            this.txt_selling_rate1 = new System.Windows.Forms.TextBox();
            this.lbl_sellingrate1 = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_head.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_master.SuspendLayout();
            this.tab_main.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.txt_mid);
            this.pnl_head.Controls.Add(this.lbl_salespricebook);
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
            this.btn_close.Location = new System.Drawing.Point(1010, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 92;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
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
            this.btn_save.Location = new System.Drawing.Point(907, 12);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 89;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(181, 22);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 64;
            this.txt_mid.Visible = false;
            // 
            // lbl_salespricebook
            // 
            this.lbl_salespricebook.AutoSize = true;
            this.lbl_salespricebook.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_salespricebook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_salespricebook.Location = new System.Drawing.Point(30, 20);
            this.lbl_salespricebook.Name = "lbl_salespricebook";
            this.lbl_salespricebook.Size = new System.Drawing.Size(134, 21);
            this.lbl_salespricebook.TabIndex = 21;
            this.lbl_salespricebook.Text = "Sales Price Book";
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
            this.tab_main.Controls.Add(this.cmb_costcenter);
            this.tab_main.Controls.Add(this.lbl_costcenter);
            this.tab_main.Controls.Add(this.cmb_warehouse);
            this.tab_main.Controls.Add(this.lbl_warehouse);
            this.tab_main.Controls.Add(this.cmb_customer);
            this.tab_main.Controls.Add(this.lbl_customer);
            this.tab_main.Controls.Add(this.txt_datefrom);
            this.tab_main.Controls.Add(this.lbl_datefrom);
            this.tab_main.Controls.Add(this.btn_get);
            this.tab_main.Controls.Add(this.cmb_price_book);
            this.tab_main.Controls.Add(this.cmb_product);
            this.tab_main.Controls.Add(this.lbl_product);
            this.tab_main.Controls.Add(this.lbl_pricebookid);
            this.tab_main.Controls.Add(this.txt_selling_rate5);
            this.tab_main.Controls.Add(this.lbl_sellingrate5);
            this.tab_main.Controls.Add(this.txt_selling_rate4);
            this.tab_main.Controls.Add(this.lbl_sellingrate4);
            this.tab_main.Controls.Add(this.txt_selling_rate3);
            this.tab_main.Controls.Add(this.lbl_sellingrate3);
            this.tab_main.Controls.Add(this.txt_selling_rate2);
            this.tab_main.Controls.Add(this.lbl_sellingrate2);
            this.tab_main.Controls.Add(this.txt_selling_rate1);
            this.tab_main.Controls.Add(this.lbl_sellingrate1);
            this.tab_main.Location = new System.Drawing.Point(4, 4);
            this.tab_main.Name = "tab_main";
            this.tab_main.Padding = new System.Windows.Forms.Padding(3);
            this.tab_main.Size = new System.Drawing.Size(1107, 449);
            this.tab_main.TabIndex = 0;
            this.tab_main.Text = "Master";
            // 
            // cmb_costcenter
            // 
            this.cmb_costcenter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_costcenter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_costcenter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_costcenter.FormattingEnabled = true;
            this.cmb_costcenter.Location = new System.Drawing.Point(139, 59);
            this.cmb_costcenter.Name = "cmb_costcenter";
            this.cmb_costcenter.Size = new System.Drawing.Size(275, 23);
            this.cmb_costcenter.TabIndex = 2;
            // 
            // lbl_costcenter
            // 
            this.lbl_costcenter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_costcenter.AutoSize = true;
            this.lbl_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_costcenter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_costcenter.Location = new System.Drawing.Point(30, 62);
            this.lbl_costcenter.Name = "lbl_costcenter";
            this.lbl_costcenter.Size = new System.Drawing.Size(72, 15);
            this.lbl_costcenter.TabIndex = 111;
            this.lbl_costcenter.Text = "Cost Center";
            // 
            // cmb_warehouse
            // 
            this.cmb_warehouse.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_warehouse.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_warehouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_warehouse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_warehouse.FormattingEnabled = true;
            this.cmb_warehouse.Location = new System.Drawing.Point(545, 59);
            this.cmb_warehouse.Name = "cmb_warehouse";
            this.cmb_warehouse.Size = new System.Drawing.Size(275, 23);
            this.cmb_warehouse.TabIndex = 10;
            // 
            // lbl_warehouse
            // 
            this.lbl_warehouse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_warehouse.AutoSize = true;
            this.lbl_warehouse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_warehouse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_warehouse.Location = new System.Drawing.Point(442, 62);
            this.lbl_warehouse.Name = "lbl_warehouse";
            this.lbl_warehouse.Size = new System.Drawing.Size(70, 15);
            this.lbl_warehouse.TabIndex = 109;
            this.lbl_warehouse.Text = "Warehouse";
            // 
            // cmb_customer
            // 
            this.cmb_customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_customer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_customer.FormattingEnabled = true;
            this.cmb_customer.Location = new System.Drawing.Point(545, 17);
            this.cmb_customer.Name = "cmb_customer";
            this.cmb_customer.Size = new System.Drawing.Size(275, 23);
            this.cmb_customer.TabIndex = 9;
            // 
            // lbl_customer
            // 
            this.lbl_customer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_customer.AutoSize = true;
            this.lbl_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_customer.Location = new System.Drawing.Point(441, 20);
            this.lbl_customer.Name = "lbl_customer";
            this.lbl_customer.Size = new System.Drawing.Size(61, 15);
            this.lbl_customer.TabIndex = 107;
            this.lbl_customer.Text = "Customer";
            // 
            // txt_datefrom
            // 
            this.txt_datefrom.Location = new System.Drawing.Point(139, 17);
            this.txt_datefrom.Mask = "00/00/0000";
            this.txt_datefrom.Name = "txt_datefrom";
            this.txt_datefrom.Size = new System.Drawing.Size(275, 23);
            this.txt_datefrom.TabIndex = 1;
            this.txt_datefrom.Leave += new System.EventHandler(this.txt_datefrom_Leave);
            // 
            // lbl_datefrom
            // 
            this.lbl_datefrom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_datefrom.AutoSize = true;
            this.lbl_datefrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_datefrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_datefrom.Location = new System.Drawing.Point(29, 20);
            this.lbl_datefrom.Name = "lbl_datefrom";
            this.lbl_datefrom.Size = new System.Drawing.Size(66, 15);
            this.lbl_datefrom.TabIndex = 105;
            this.lbl_datefrom.Text = "Date From";
            // 
            // btn_get
            // 
            this.btn_get.BackColor = System.Drawing.Color.White;
            this.btn_get.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_get.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_get.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_get.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_get.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_get.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_get.Location = new System.Drawing.Point(854, 97);
            this.btn_get.Name = "btn_get";
            this.btn_get.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_get.Size = new System.Drawing.Size(81, 24);
            this.btn_get.TabIndex = 103;
            this.btn_get.TabStop = false;
            this.btn_get.Text = "      &Get";
            this.btn_get.UseVisualStyleBackColor = false;
            this.btn_get.Click += new System.EventHandler(this.btn_get_Click);
            // 
            // cmb_price_book
            // 
            this.cmb_price_book.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_price_book.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_price_book.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_price_book.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_price_book.FormattingEnabled = true;
            this.cmb_price_book.Location = new System.Drawing.Point(139, 97);
            this.cmb_price_book.Name = "cmb_price_book";
            this.cmb_price_book.Size = new System.Drawing.Size(275, 23);
            this.cmb_price_book.TabIndex = 3;
            this.cmb_price_book.SelectedIndexChanged += new System.EventHandler(this.cmb_price_book_SelectedIndexChanged);
            // 
            // cmb_product
            // 
            this.cmb_product.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_product.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_product.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_product.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_product.FormattingEnabled = true;
            this.cmb_product.Location = new System.Drawing.Point(545, 99);
            this.cmb_product.Name = "cmb_product";
            this.cmb_product.Size = new System.Drawing.Size(275, 23);
            this.cmb_product.TabIndex = 11;
            // 
            // lbl_product
            // 
            this.lbl_product.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_product.AutoSize = true;
            this.lbl_product.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_product.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_product.Location = new System.Drawing.Point(441, 102);
            this.lbl_product.Name = "lbl_product";
            this.lbl_product.Size = new System.Drawing.Size(51, 15);
            this.lbl_product.TabIndex = 102;
            this.lbl_product.Text = "Product";
            // 
            // lbl_pricebookid
            // 
            this.lbl_pricebookid.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_pricebookid.AutoSize = true;
            this.lbl_pricebookid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pricebookid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_pricebookid.Location = new System.Drawing.Point(30, 101);
            this.lbl_pricebookid.Name = "lbl_pricebookid";
            this.lbl_pricebookid.Size = new System.Drawing.Size(67, 15);
            this.lbl_pricebookid.TabIndex = 101;
            this.lbl_pricebookid.Text = "Price Book";
            // 
            // txt_selling_rate5
            // 
            this.txt_selling_rate5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_selling_rate5.Location = new System.Drawing.Point(139, 301);
            this.txt_selling_rate5.MaxLength = 100;
            this.txt_selling_rate5.Name = "txt_selling_rate5";
            this.txt_selling_rate5.Size = new System.Drawing.Size(275, 23);
            this.txt_selling_rate5.TabIndex = 8;
            this.txt_selling_rate5.Leave += new System.EventHandler(this.txt_selling_rate5_Leave);
            // 
            // lbl_sellingrate5
            // 
            this.lbl_sellingrate5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_sellingrate5.AutoSize = true;
            this.lbl_sellingrate5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sellingrate5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_sellingrate5.Location = new System.Drawing.Point(30, 304);
            this.lbl_sellingrate5.Name = "lbl_sellingrate5";
            this.lbl_sellingrate5.Size = new System.Drawing.Size(80, 15);
            this.lbl_sellingrate5.TabIndex = 61;
            this.lbl_sellingrate5.Text = "Selling Rate5";
            // 
            // txt_selling_rate4
            // 
            this.txt_selling_rate4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_selling_rate4.Location = new System.Drawing.Point(139, 260);
            this.txt_selling_rate4.MaxLength = 100;
            this.txt_selling_rate4.Name = "txt_selling_rate4";
            this.txt_selling_rate4.Size = new System.Drawing.Size(275, 23);
            this.txt_selling_rate4.TabIndex = 7;
            this.txt_selling_rate4.Leave += new System.EventHandler(this.txt_selling_rate4_Leave);
            // 
            // lbl_sellingrate4
            // 
            this.lbl_sellingrate4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_sellingrate4.AutoSize = true;
            this.lbl_sellingrate4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sellingrate4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_sellingrate4.Location = new System.Drawing.Point(30, 263);
            this.lbl_sellingrate4.Name = "lbl_sellingrate4";
            this.lbl_sellingrate4.Size = new System.Drawing.Size(80, 15);
            this.lbl_sellingrate4.TabIndex = 60;
            this.lbl_sellingrate4.Text = "Selling Rate4";
            // 
            // txt_selling_rate3
            // 
            this.txt_selling_rate3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_selling_rate3.Location = new System.Drawing.Point(139, 220);
            this.txt_selling_rate3.MaxLength = 100;
            this.txt_selling_rate3.Name = "txt_selling_rate3";
            this.txt_selling_rate3.Size = new System.Drawing.Size(275, 23);
            this.txt_selling_rate3.TabIndex = 6;
            this.txt_selling_rate3.Leave += new System.EventHandler(this.txt_selling_rate3_Leave);
            // 
            // lbl_sellingrate3
            // 
            this.lbl_sellingrate3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_sellingrate3.AutoSize = true;
            this.lbl_sellingrate3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sellingrate3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_sellingrate3.Location = new System.Drawing.Point(30, 223);
            this.lbl_sellingrate3.Name = "lbl_sellingrate3";
            this.lbl_sellingrate3.Size = new System.Drawing.Size(80, 15);
            this.lbl_sellingrate3.TabIndex = 59;
            this.lbl_sellingrate3.Text = "Selling Rate3";
            // 
            // txt_selling_rate2
            // 
            this.txt_selling_rate2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_selling_rate2.Location = new System.Drawing.Point(139, 181);
            this.txt_selling_rate2.MaxLength = 100;
            this.txt_selling_rate2.Name = "txt_selling_rate2";
            this.txt_selling_rate2.Size = new System.Drawing.Size(275, 23);
            this.txt_selling_rate2.TabIndex = 5;
            this.txt_selling_rate2.Leave += new System.EventHandler(this.txt_selling_rate2_Leave);
            // 
            // lbl_sellingrate2
            // 
            this.lbl_sellingrate2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_sellingrate2.AutoSize = true;
            this.lbl_sellingrate2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sellingrate2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_sellingrate2.Location = new System.Drawing.Point(30, 184);
            this.lbl_sellingrate2.Name = "lbl_sellingrate2";
            this.lbl_sellingrate2.Size = new System.Drawing.Size(80, 15);
            this.lbl_sellingrate2.TabIndex = 58;
            this.lbl_sellingrate2.Text = "Selling Rate2";
            // 
            // txt_selling_rate1
            // 
            this.txt_selling_rate1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_selling_rate1.Location = new System.Drawing.Point(139, 140);
            this.txt_selling_rate1.MaxLength = 100;
            this.txt_selling_rate1.Name = "txt_selling_rate1";
            this.txt_selling_rate1.Size = new System.Drawing.Size(275, 23);
            this.txt_selling_rate1.TabIndex = 4;
            this.txt_selling_rate1.Leave += new System.EventHandler(this.txt_selling_rate1_Leave);
            // 
            // lbl_sellingrate1
            // 
            this.lbl_sellingrate1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_sellingrate1.AutoSize = true;
            this.lbl_sellingrate1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sellingrate1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_sellingrate1.Location = new System.Drawing.Point(30, 143);
            this.lbl_sellingrate1.Name = "lbl_sellingrate1";
            this.lbl_sellingrate1.Size = new System.Drawing.Size(80, 15);
            this.lbl_sellingrate1.TabIndex = 47;
            this.lbl_sellingrate1.Text = "Selling Rate1";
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
            this.bunifuElipse3.TargetControl = this;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_get;
            // 
            // frm_salespricebook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_salespricebook";
            this.Text = "frm_pricebookrate";
            this.Load += new System.EventHandler(this.frm_pricebookrate_Load);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_master.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            this.tab_main.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.TabControl tab_master;
        private System.Windows.Forms.TabPage tab_main;
        private System.Windows.Forms.Label lbl_salespricebook;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        public System.Windows.Forms.TextBox txt_selling_rate1;
        private System.Windows.Forms.Label lbl_sellingrate1;
        public System.Windows.Forms.TextBox txt_selling_rate5;
        private System.Windows.Forms.Label lbl_sellingrate5;
        public System.Windows.Forms.TextBox txt_selling_rate4;
        private System.Windows.Forms.Label lbl_sellingrate4;
        public System.Windows.Forms.TextBox txt_selling_rate3;
        private System.Windows.Forms.Label lbl_sellingrate3;
        public System.Windows.Forms.TextBox txt_selling_rate2;
        private System.Windows.Forms.Label lbl_sellingrate2;
        private System.Windows.Forms.ComboBox cmb_price_book;
        private System.Windows.Forms.ComboBox cmb_product;
        private System.Windows.Forms.Label lbl_product;
        private System.Windows.Forms.Label lbl_pricebookid;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.Button btn_get;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private System.Windows.Forms.ComboBox cmb_customer;
        private System.Windows.Forms.Label lbl_customer;
        private System.Windows.Forms.MaskedTextBox txt_datefrom;
        private System.Windows.Forms.Label lbl_datefrom;
        private System.Windows.Forms.ComboBox cmb_warehouse;
        private System.Windows.Forms.Label lbl_warehouse;
        private System.Windows.Forms.ComboBox cmb_costcenter;
        private System.Windows.Forms.Label lbl_costcenter;
    }
}