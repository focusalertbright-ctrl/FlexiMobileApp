namespace Manishee
{
    partial class frm_unit_conversion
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
            this.txt_productname = new System.Windows.Forms.TextBox();
            this.lbl_product = new System.Windows.Forms.Label();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.cmb_base_unit = new System.Windows.Forms.ComboBox();
            this.lbl_baseunit = new System.Windows.Forms.Label();
            this.lbl_saleunit = new System.Windows.Forms.Label();
            this.cmb_purchase_unit = new System.Windows.Forms.ComboBox();
            this.cmb_sale_unit = new System.Windows.Forms.ComboBox();
            this.lbl_purchaseunit = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.cmb_conversion_unit3 = new System.Windows.Forms.ComboBox();
            this.lbl_conversionunit3 = new System.Windows.Forms.Label();
            this.cmb_conversion_unit2 = new System.Windows.Forms.ComboBox();
            this.lbl_conversionunit2 = new System.Windows.Forms.Label();
            this.txt_cu_value3 = new System.Windows.Forms.TextBox();
            this.txt_cu_value2 = new System.Windows.Forms.TextBox();
            this.txt_cu_value1 = new System.Windows.Forms.TextBox();
            this.lbl_conversionu_value3 = new System.Windows.Forms.Label();
            this.lbl_conversionu_value2 = new System.Windows.Forms.Label();
            this.lbl_conversionu_value1 = new System.Windows.Forms.Label();
            this.cmb_conversion_unit1 = new System.Windows.Forms.ComboBox();
            this.lbl_conversionunits = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.lbl_user = new System.Windows.Forms.Label();
            this.lbl_lastediton = new System.Windows.Forms.Label();
            this.lbl_createdon = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.pnl_bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_top.Controls.Add(this.txt_productname);
            this.pnl_top.Controls.Add(this.lbl_product);
            this.pnl_top.Controls.Add(this.btn_clear);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.cmb_base_unit);
            this.pnl_top.Controls.Add(this.lbl_baseunit);
            this.pnl_top.Controls.Add(this.lbl_saleunit);
            this.pnl_top.Controls.Add(this.cmb_purchase_unit);
            this.pnl_top.Controls.Add(this.cmb_sale_unit);
            this.pnl_top.Controls.Add(this.lbl_purchaseunit);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 53);
            this.pnl_top.TabIndex = 2;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // txt_productname
            // 
            this.txt_productname.Enabled = false;
            this.txt_productname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_productname.Location = new System.Drawing.Point(579, 24);
            this.txt_productname.MaxLength = 50;
            this.txt_productname.Name = "txt_productname";
            this.txt_productname.Size = new System.Drawing.Size(180, 23);
            this.txt_productname.TabIndex = 160;
            // 
            // lbl_product
            // 
            this.lbl_product.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_product.AutoSize = true;
            this.lbl_product.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_product.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_product.Location = new System.Drawing.Point(576, 6);
            this.lbl_product.Name = "lbl_product";
            this.lbl_product.Size = new System.Drawing.Size(51, 15);
            this.lbl_product.TabIndex = 64;
            this.lbl_product.Text = "Product";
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
            this.btn_clear.Location = new System.Drawing.Point(910, 12);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_clear.Size = new System.Drawing.Size(85, 29);
            this.btn_clear.TabIndex = 60;
            this.btn_clear.TabStop = false;
            this.btn_clear.Text = "      &New";
            this.btn_clear.UseVisualStyleBackColor = false;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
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
            this.btn_close.Location = new System.Drawing.Point(1018, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 58;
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
            this.btn_save.Location = new System.Drawing.Point(798, 12);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 57;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Ok";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // cmb_base_unit
            // 
            this.cmb_base_unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_base_unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_base_unit.Enabled = false;
            this.cmb_base_unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_base_unit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_base_unit.FormattingEnabled = true;
            this.cmb_base_unit.Location = new System.Drawing.Point(21, 24);
            this.cmb_base_unit.Name = "cmb_base_unit";
            this.cmb_base_unit.Size = new System.Drawing.Size(180, 23);
            this.cmb_base_unit.TabIndex = 146;
            // 
            // lbl_baseunit
            // 
            this.lbl_baseunit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_baseunit.AutoSize = true;
            this.lbl_baseunit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_baseunit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_baseunit.Location = new System.Drawing.Point(18, 7);
            this.lbl_baseunit.Name = "lbl_baseunit";
            this.lbl_baseunit.Size = new System.Drawing.Size(60, 15);
            this.lbl_baseunit.TabIndex = 149;
            this.lbl_baseunit.Text = "Base Unit";
            // 
            // lbl_saleunit
            // 
            this.lbl_saleunit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_saleunit.AutoSize = true;
            this.lbl_saleunit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_saleunit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_saleunit.Location = new System.Drawing.Point(204, 7);
            this.lbl_saleunit.Name = "lbl_saleunit";
            this.lbl_saleunit.Size = new System.Drawing.Size(57, 15);
            this.lbl_saleunit.TabIndex = 151;
            this.lbl_saleunit.Text = "Sale Unit";
            // 
            // cmb_purchase_unit
            // 
            this.cmb_purchase_unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_purchase_unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_purchase_unit.Enabled = false;
            this.cmb_purchase_unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_purchase_unit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_purchase_unit.FormattingEnabled = true;
            this.cmb_purchase_unit.Location = new System.Drawing.Point(393, 24);
            this.cmb_purchase_unit.Name = "cmb_purchase_unit";
            this.cmb_purchase_unit.Size = new System.Drawing.Size(180, 23);
            this.cmb_purchase_unit.TabIndex = 147;
            // 
            // cmb_sale_unit
            // 
            this.cmb_sale_unit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_sale_unit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_sale_unit.Enabled = false;
            this.cmb_sale_unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_sale_unit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_sale_unit.FormattingEnabled = true;
            this.cmb_sale_unit.Location = new System.Drawing.Point(207, 24);
            this.cmb_sale_unit.Name = "cmb_sale_unit";
            this.cmb_sale_unit.Size = new System.Drawing.Size(180, 23);
            this.cmb_sale_unit.TabIndex = 148;
            // 
            // lbl_purchaseunit
            // 
            this.lbl_purchaseunit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_purchaseunit.AutoSize = true;
            this.lbl_purchaseunit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_purchaseunit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_purchaseunit.Location = new System.Drawing.Point(390, 6);
            this.lbl_purchaseunit.Name = "lbl_purchaseunit";
            this.lbl_purchaseunit.Size = new System.Drawing.Size(84, 15);
            this.lbl_purchaseunit.TabIndex = 150;
            this.lbl_purchaseunit.Text = "Purchase Unit";
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_body.Controls.Add(this.cmb_conversion_unit3);
            this.pnl_body.Controls.Add(this.lbl_conversionunit3);
            this.pnl_body.Controls.Add(this.cmb_conversion_unit2);
            this.pnl_body.Controls.Add(this.lbl_conversionunit2);
            this.pnl_body.Controls.Add(this.txt_cu_value3);
            this.pnl_body.Controls.Add(this.txt_cu_value2);
            this.pnl_body.Controls.Add(this.txt_cu_value1);
            this.pnl_body.Controls.Add(this.lbl_conversionu_value3);
            this.pnl_body.Controls.Add(this.lbl_conversionu_value2);
            this.pnl_body.Controls.Add(this.lbl_conversionu_value1);
            this.pnl_body.Controls.Add(this.cmb_conversion_unit1);
            this.pnl_body.Controls.Add(this.lbl_conversionunits);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_body.Location = new System.Drawing.Point(0, 53);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1115, 483);
            this.pnl_body.TabIndex = 4;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // cmb_conversion_unit3
            // 
            this.cmb_conversion_unit3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_conversion_unit3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_conversion_unit3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_conversion_unit3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_conversion_unit3.FormattingEnabled = true;
            this.cmb_conversion_unit3.Location = new System.Drawing.Point(239, 194);
            this.cmb_conversion_unit3.Name = "cmb_conversion_unit3";
            this.cmb_conversion_unit3.Size = new System.Drawing.Size(275, 23);
            this.cmb_conversion_unit3.TabIndex = 162;
            // 
            // lbl_conversionunit3
            // 
            this.lbl_conversionunit3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_conversionunit3.AutoSize = true;
            this.lbl_conversionunit3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_conversionunit3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_conversionunit3.Location = new System.Drawing.Point(93, 197);
            this.lbl_conversionunit3.Name = "lbl_conversionunit3";
            this.lbl_conversionunit3.Size = new System.Drawing.Size(103, 15);
            this.lbl_conversionunit3.TabIndex = 163;
            this.lbl_conversionunit3.Text = "Conversion Unit3";
            // 
            // cmb_conversion_unit2
            // 
            this.cmb_conversion_unit2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_conversion_unit2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_conversion_unit2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_conversion_unit2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_conversion_unit2.FormattingEnabled = true;
            this.cmb_conversion_unit2.Location = new System.Drawing.Point(239, 106);
            this.cmb_conversion_unit2.Name = "cmb_conversion_unit2";
            this.cmb_conversion_unit2.Size = new System.Drawing.Size(275, 23);
            this.cmb_conversion_unit2.TabIndex = 160;
            // 
            // lbl_conversionunit2
            // 
            this.lbl_conversionunit2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_conversionunit2.AutoSize = true;
            this.lbl_conversionunit2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_conversionunit2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_conversionunit2.Location = new System.Drawing.Point(93, 109);
            this.lbl_conversionunit2.Name = "lbl_conversionunit2";
            this.lbl_conversionunit2.Size = new System.Drawing.Size(103, 15);
            this.lbl_conversionunit2.TabIndex = 161;
            this.lbl_conversionunit2.Text = "Conversion Unit2";
            // 
            // txt_cu_value3
            // 
            this.txt_cu_value3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cu_value3.Location = new System.Drawing.Point(239, 237);
            this.txt_cu_value3.MaxLength = 50;
            this.txt_cu_value3.Name = "txt_cu_value3";
            this.txt_cu_value3.Size = new System.Drawing.Size(275, 23);
            this.txt_cu_value3.TabIndex = 159;
            this.txt_cu_value3.Leave += new System.EventHandler(this.txt_cu_value3_Leave);
            // 
            // txt_cu_value2
            // 
            this.txt_cu_value2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cu_value2.Location = new System.Drawing.Point(239, 151);
            this.txt_cu_value2.MaxLength = 50;
            this.txt_cu_value2.Name = "txt_cu_value2";
            this.txt_cu_value2.Size = new System.Drawing.Size(275, 23);
            this.txt_cu_value2.TabIndex = 158;
            this.txt_cu_value2.Leave += new System.EventHandler(this.txt_cu_value2_Leave);
            // 
            // txt_cu_value1
            // 
            this.txt_cu_value1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cu_value1.Location = new System.Drawing.Point(239, 64);
            this.txt_cu_value1.MaxLength = 50;
            this.txt_cu_value1.Name = "txt_cu_value1";
            this.txt_cu_value1.Size = new System.Drawing.Size(275, 23);
            this.txt_cu_value1.TabIndex = 157;
            this.txt_cu_value1.Leave += new System.EventHandler(this.txt_cu_value1_Leave);
            // 
            // lbl_conversionu_value3
            // 
            this.lbl_conversionu_value3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_conversionu_value3.AutoSize = true;
            this.lbl_conversionu_value3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_conversionu_value3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_conversionu_value3.Location = new System.Drawing.Point(93, 240);
            this.lbl_conversionu_value3.Name = "lbl_conversionu_value3";
            this.lbl_conversionu_value3.Size = new System.Drawing.Size(137, 15);
            this.lbl_conversionu_value3.TabIndex = 156;
            this.lbl_conversionu_value3.Text = "Conversion Unit Value3";
            // 
            // lbl_conversionu_value2
            // 
            this.lbl_conversionu_value2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_conversionu_value2.AutoSize = true;
            this.lbl_conversionu_value2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_conversionu_value2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_conversionu_value2.Location = new System.Drawing.Point(93, 154);
            this.lbl_conversionu_value2.Name = "lbl_conversionu_value2";
            this.lbl_conversionu_value2.Size = new System.Drawing.Size(137, 15);
            this.lbl_conversionu_value2.TabIndex = 155;
            this.lbl_conversionu_value2.Text = "Conversion Unit Value2";
            // 
            // lbl_conversionu_value1
            // 
            this.lbl_conversionu_value1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_conversionu_value1.AutoSize = true;
            this.lbl_conversionu_value1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_conversionu_value1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_conversionu_value1.Location = new System.Drawing.Point(93, 67);
            this.lbl_conversionu_value1.Name = "lbl_conversionu_value1";
            this.lbl_conversionu_value1.Size = new System.Drawing.Size(137, 15);
            this.lbl_conversionu_value1.TabIndex = 154;
            this.lbl_conversionu_value1.Text = "Conversion Unit Value1";
            // 
            // cmb_conversion_unit1
            // 
            this.cmb_conversion_unit1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_conversion_unit1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_conversion_unit1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_conversion_unit1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_conversion_unit1.FormattingEnabled = true;
            this.cmb_conversion_unit1.Location = new System.Drawing.Point(239, 24);
            this.cmb_conversion_unit1.Name = "cmb_conversion_unit1";
            this.cmb_conversion_unit1.Size = new System.Drawing.Size(275, 23);
            this.cmb_conversion_unit1.TabIndex = 152;
            // 
            // lbl_conversionunits
            // 
            this.lbl_conversionunits.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_conversionunits.AutoSize = true;
            this.lbl_conversionunits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_conversionunits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_conversionunits.Location = new System.Drawing.Point(93, 27);
            this.lbl_conversionunits.Name = "lbl_conversionunits";
            this.lbl_conversionunits.Size = new System.Drawing.Size(103, 15);
            this.lbl_conversionunits.TabIndex = 153;
            this.lbl_conversionunits.Text = "Conversion Unit1";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_bottom.Controls.Add(this.lbl_user);
            this.pnl_bottom.Controls.Add(this.lbl_lastediton);
            this.pnl_bottom.Controls.Add(this.lbl_createdon);
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 530);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1115, 120);
            this.pnl_bottom.TabIndex = 5;
            this.pnl_bottom.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lbl_user
            // 
            this.lbl_user.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_user.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_user.Location = new System.Drawing.Point(824, 18);
            this.lbl_user.Name = "lbl_user";
            this.lbl_user.Size = new System.Drawing.Size(264, 21);
            this.lbl_user.TabIndex = 48;
            this.lbl_user.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_lastediton
            // 
            this.lbl_lastediton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_lastediton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_lastediton.Location = new System.Drawing.Point(826, 63);
            this.lbl_lastediton.Name = "lbl_lastediton";
            this.lbl_lastediton.Size = new System.Drawing.Size(264, 21);
            this.lbl_lastediton.TabIndex = 47;
            this.lbl_lastediton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_createdon
            // 
            this.lbl_createdon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_createdon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_createdon.Location = new System.Drawing.Point(826, 42);
            this.lbl_createdon.Name = "lbl_createdon";
            this.lbl_createdon.Size = new System.Drawing.Size(264, 21);
            this.lbl_createdon.TabIndex = 46;
            this.lbl_createdon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.bunifuElipse3.TargetControl = this;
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
            // frm_unit_conversion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_top);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_unit_conversion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account Master";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_account_master_FormClosing);
            this.Load += new System.EventHandler(this.FormTest_Load);
            this.Shown += new System.EventHandler(this.frm_account_master_Shown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.pnl_bottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_clear;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.Label lbl_createdon;
        private System.Windows.Forms.Label lbl_lastediton;
        private System.Windows.Forms.Label lbl_user;
        private System.Windows.Forms.Label lbl_product;
        private System.Windows.Forms.TextBox txt_cu_value3;
        private System.Windows.Forms.TextBox txt_cu_value2;
        private System.Windows.Forms.TextBox txt_cu_value1;
        private System.Windows.Forms.Label lbl_conversionu_value3;
        private System.Windows.Forms.Label lbl_conversionu_value2;
        private System.Windows.Forms.Label lbl_conversionu_value1;
        private System.Windows.Forms.ComboBox cmb_conversion_unit1;
        private System.Windows.Forms.Label lbl_conversionunits;
        private System.Windows.Forms.ComboBox cmb_sale_unit;
        private System.Windows.Forms.ComboBox cmb_purchase_unit;
        private System.Windows.Forms.ComboBox cmb_base_unit;
        private System.Windows.Forms.Label lbl_saleunit;
        private System.Windows.Forms.Label lbl_baseunit;
        private System.Windows.Forms.Label lbl_purchaseunit;
        private System.Windows.Forms.TextBox txt_productname;
        private System.Windows.Forms.ComboBox cmb_conversion_unit2;
        private System.Windows.Forms.Label lbl_conversionunit2;
        private System.Windows.Forms.ComboBox cmb_conversion_unit3;
        private System.Windows.Forms.Label lbl_conversionunit3;
    }
}