namespace Manishee
{
    partial class frm_city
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_City = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_city_control = new System.Windows.Forms.TabControl();
            this.tab_city_main = new System.Windows.Forms.TabPage();
            this.grp_srch = new System.Windows.Forms.GroupBox();
            this.txt_cityname_search = new System.Windows.Forms.TextBox();
            this.lbl_name_search = new System.Windows.Forms.Label();
            this.txt_citycode_search = new System.Windows.Forms.TextBox();
            this.lbl_code_search = new System.Windows.Forms.Label();
            this.dgv_city = new System.Windows.Forms.DataGridView();
            this.chk_active = new System.Windows.Forms.CheckBox();
            this.cmb_country = new System.Windows.Forms.ComboBox();
            this.lbl_country = new System.Windows.Forms.Label();
            this.cmb_state = new System.Windows.Forms.ComboBox();
            this.lbl_state = new System.Windows.Forms.Label();
            this.txt_city_code = new System.Windows.Forms.TextBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.txt_city_name = new System.Windows.Forms.TextBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_city_control.SuspendLayout();
            this.tab_city_main.SuspendLayout();
            this.grp_srch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_city)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_delete);
            this.pnl_top.Controls.Add(this.btn_clear);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.txt_mid);
            this.pnl_top.Controls.Add(this.lbl_City);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 53);
            this.pnl_top.TabIndex = 0;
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
            this.btn_close.Location = new System.Drawing.Point(999, 14);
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
            this.btn_delete.Location = new System.Drawing.Point(889, 14);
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
            this.btn_clear.Location = new System.Drawing.Point(766, 14);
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
            this.btn_save.Location = new System.Drawing.Point(647, 14);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 79;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(79, 18);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 63;
            this.txt_mid.Visible = false;
            // 
            // lbl_City
            // 
            this.lbl_City.AutoSize = true;
            this.lbl_City.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_City.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_City.Location = new System.Drawing.Point(29, 20);
            this.lbl_City.Name = "lbl_City";
            this.lbl_City.Size = new System.Drawing.Size(40, 21);
            this.lbl_City.TabIndex = 20;
            this.lbl_City.Text = "City";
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
            this.pnl_center.Controls.Add(this.tab_city_control);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1115, 477);
            this.pnl_center.TabIndex = 2;
            // 
            // tab_city_control
            // 
            this.tab_city_control.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_city_control.Controls.Add(this.tab_city_main);
            this.tab_city_control.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_city_control.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tab_city_control.Location = new System.Drawing.Point(0, 0);
            this.tab_city_control.Name = "tab_city_control";
            this.tab_city_control.SelectedIndex = 0;
            this.tab_city_control.Size = new System.Drawing.Size(1115, 477);
            this.tab_city_control.TabIndex = 0;
            // 
            // tab_city_main
            // 
            this.tab_city_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_city_main.Controls.Add(this.grp_srch);
            this.tab_city_main.Controls.Add(this.dgv_city);
            this.tab_city_main.Controls.Add(this.chk_active);
            this.tab_city_main.Controls.Add(this.cmb_country);
            this.tab_city_main.Controls.Add(this.lbl_country);
            this.tab_city_main.Controls.Add(this.cmb_state);
            this.tab_city_main.Controls.Add(this.lbl_state);
            this.tab_city_main.Controls.Add(this.txt_city_code);
            this.tab_city_main.Controls.Add(this.lbl_code);
            this.tab_city_main.Controls.Add(this.txt_city_name);
            this.tab_city_main.Controls.Add(this.lbl_name);
            this.tab_city_main.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tab_city_main.Location = new System.Drawing.Point(4, 4);
            this.tab_city_main.Name = "tab_city_main";
            this.tab_city_main.Padding = new System.Windows.Forms.Padding(3);
            this.tab_city_main.Size = new System.Drawing.Size(1107, 449);
            this.tab_city_main.TabIndex = 0;
            this.tab_city_main.Text = "Master";
            // 
            // grp_srch
            // 
            this.grp_srch.Controls.Add(this.txt_cityname_search);
            this.grp_srch.Controls.Add(this.lbl_name_search);
            this.grp_srch.Controls.Add(this.txt_citycode_search);
            this.grp_srch.Controls.Add(this.lbl_code_search);
            this.grp_srch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_srch.Location = new System.Drawing.Point(29, 113);
            this.grp_srch.Name = "grp_srch";
            this.grp_srch.Size = new System.Drawing.Size(478, 85);
            this.grp_srch.TabIndex = 6;
            this.grp_srch.TabStop = false;
            this.grp_srch.Text = "Search";
            // 
            // txt_cityname_search
            // 
            this.txt_cityname_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cityname_search.Location = new System.Drawing.Point(20, 50);
            this.txt_cityname_search.Name = "txt_cityname_search";
            this.txt_cityname_search.Size = new System.Drawing.Size(234, 23);
            this.txt_cityname_search.TabIndex = 6;
            this.txt_cityname_search.TextChanged += new System.EventHandler(this.txt_cityname_search_TextChanged);
            this.txt_cityname_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_cityname_search_KeyPress);
            this.txt_cityname_search.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_cityname_search_KeyUp);
            // 
            // lbl_name_search
            // 
            this.lbl_name_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name_search.AutoSize = true;
            this.lbl_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name_search.Location = new System.Drawing.Point(111, 19);
            this.lbl_name_search.Name = "lbl_name_search";
            this.lbl_name_search.Size = new System.Drawing.Size(40, 15);
            this.lbl_name_search.TabIndex = 45;
            this.lbl_name_search.Text = "Name";
            // 
            // txt_citycode_search
            // 
            this.txt_citycode_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_citycode_search.Location = new System.Drawing.Point(276, 50);
            this.txt_citycode_search.Name = "txt_citycode_search";
            this.txt_citycode_search.Size = new System.Drawing.Size(156, 23);
            this.txt_citycode_search.TabIndex = 7;
            this.txt_citycode_search.TextChanged += new System.EventHandler(this.txt_citycode_search_TextChanged);
            this.txt_citycode_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_citycode_search_KeyPress);
            this.txt_citycode_search.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_citycode_search_KeyUp);
            // 
            // lbl_code_search
            // 
            this.lbl_code_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code_search.AutoSize = true;
            this.lbl_code_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code_search.Location = new System.Drawing.Point(333, 19);
            this.lbl_code_search.Name = "lbl_code_search";
            this.lbl_code_search.Size = new System.Drawing.Size(35, 15);
            this.lbl_code_search.TabIndex = 46;
            this.lbl_code_search.Text = "Code";
            // 
            // dgv_city
            // 
            this.dgv_city.AllowUserToAddRows = false;
            this.dgv_city.AllowUserToResizeColumns = false;
            this.dgv_city.AllowUserToResizeRows = false;
            this.dgv_city.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_city.BackgroundColor = System.Drawing.Color.White;
            this.dgv_city.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_city.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_city.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgv_city.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_city.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgv_city.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_city.EnableHeadersVisualStyles = false;
            this.dgv_city.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_city.Location = new System.Drawing.Point(0, 224);
            this.dgv_city.MultiSelect = false;
            this.dgv_city.Name = "dgv_city";
            this.dgv_city.ReadOnly = true;
            this.dgv_city.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_city.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgv_city.RowHeadersVisible = false;
            this.dgv_city.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_city.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_city.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_city.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_city.Size = new System.Drawing.Size(1107, 219);
            this.dgv_city.TabIndex = 147;
            this.dgv_city.TabStop = false;
            this.dgv_city.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_city_CellClick);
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
            this.chk_active.Location = new System.Drawing.Point(764, 25);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(56, 19);
            this.chk_active.TabIndex = 5;
            this.chk_active.Text = "Active";
            this.chk_active.UseVisualStyleBackColor = false;
            // 
            // cmb_country
            // 
            this.cmb_country.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_country.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_country.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_country.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_country.FormattingEnabled = true;
            this.cmb_country.Location = new System.Drawing.Point(493, 70);
            this.cmb_country.Name = "cmb_country";
            this.cmb_country.Size = new System.Drawing.Size(237, 23);
            this.cmb_country.TabIndex = 4;
            // 
            // lbl_country
            // 
            this.lbl_country.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_country.AutoSize = true;
            this.lbl_country.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_country.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_country.Location = new System.Drawing.Point(427, 73);
            this.lbl_country.Name = "lbl_country";
            this.lbl_country.Size = new System.Drawing.Size(51, 15);
            this.lbl_country.TabIndex = 100;
            this.lbl_country.Text = "Country";
            // 
            // cmb_state
            // 
            this.cmb_state.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_state.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_state.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_state.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_state.FormattingEnabled = true;
            this.cmb_state.Location = new System.Drawing.Point(493, 24);
            this.cmb_state.Name = "cmb_state";
            this.cmb_state.Size = new System.Drawing.Size(237, 23);
            this.cmb_state.TabIndex = 3;
            // 
            // lbl_state
            // 
            this.lbl_state.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_state.AutoSize = true;
            this.lbl_state.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_state.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_state.Location = new System.Drawing.Point(427, 27);
            this.lbl_state.Name = "lbl_state";
            this.lbl_state.Size = new System.Drawing.Size(37, 15);
            this.lbl_state.TabIndex = 98;
            this.lbl_state.Text = "State";
            // 
            // txt_city_code
            // 
            this.txt_city_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_city_code.Location = new System.Drawing.Point(90, 70);
            this.txt_city_code.MaxLength = 50;
            this.txt_city_code.Name = "txt_city_code";
            this.txt_city_code.Size = new System.Drawing.Size(275, 23);
            this.txt_city_code.TabIndex = 2;
            // 
            // lbl_code
            // 
            this.lbl_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code.AutoSize = true;
            this.lbl_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code.Location = new System.Drawing.Point(26, 75);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(35, 15);
            this.lbl_code.TabIndex = 34;
            this.lbl_code.Text = "Code";
            // 
            // txt_city_name
            // 
            this.txt_city_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_city_name.Location = new System.Drawing.Point(90, 24);
            this.txt_city_name.MaxLength = 100;
            this.txt_city_name.Name = "txt_city_name";
            this.txt_city_name.Size = new System.Drawing.Size(275, 23);
            this.txt_city_name.TabIndex = 1;
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(26, 27);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(40, 15);
            this.lbl_name.TabIndex = 32;
            this.lbl_name.Text = "Name";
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
            // frm_city
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_city";
            this.Text = "frm_city";
            this.Load += new System.EventHandler(this.frm_city_Load);
            this.Shown += new System.EventHandler(this.frm_city_Shown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_city_control.ResumeLayout(false);
            this.tab_city_main.ResumeLayout(false);
            this.tab_city_main.PerformLayout();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_city)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.TabControl tab_city_control;
        private System.Windows.Forms.TabPage tab_city_main;
        private System.Windows.Forms.Label lbl_name;
        public System.Windows.Forms.TextBox txt_city_name;
        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.TextBox txt_city_code;
        private System.Windows.Forms.Label lbl_state;
        private System.Windows.Forms.ComboBox cmb_state;
        private System.Windows.Forms.Label lbl_country;
        private System.Windows.Forms.ComboBox cmb_country;
        private System.Windows.Forms.CheckBox chk_active;
        private System.Windows.Forms.Label lbl_City;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.DataGridView dgv_city;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.TextBox txt_cityname_search;
        private System.Windows.Forms.Label lbl_name_search;
        private System.Windows.Forms.TextBox txt_citycode_search;
        private System.Windows.Forms.Label lbl_code_search;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
    }
}