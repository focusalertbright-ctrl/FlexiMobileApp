namespace Manishee
{
    partial class frm_unitsmaster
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
            this.lbl_UnitsMaster = new System.Windows.Forms.Label();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_master = new System.Windows.Forms.TabControl();
            this.tab_main = new System.Windows.Forms.TabPage();
            this.chk_active = new System.Windows.Forms.CheckBox();
            this.dgv_units = new System.Windows.Forms.DataGridView();
            this.grp_srch = new System.Windows.Forms.GroupBox();
            this.txt_name_search = new System.Windows.Forms.TextBox();
            this.lbl_name_search = new System.Windows.Forms.Label();
            this.txt_code_search = new System.Windows.Forms.TextBox();
            this.lbl_code_search = new System.Windows.Forms.Label();
            this.txt_decimal_points = new System.Windows.Forms.TextBox();
            this.lbl_decimalpoints = new System.Windows.Forms.Label();
            this.txt_code = new System.Windows.Forms.TextBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_head.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_master.SuspendLayout();
            this.tab_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_units)).BeginInit();
            this.grp_srch.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.Controls.Add(this.txt_mid);
            this.pnl_head.Controls.Add(this.lbl_UnitsMaster);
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
            this.txt_mid.Location = new System.Drawing.Point(133, 18);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(40, 23);
            this.txt_mid.TabIndex = 91;
            this.txt_mid.Visible = false;
            // 
            // lbl_UnitsMaster
            // 
            this.lbl_UnitsMaster.AutoSize = true;
            this.lbl_UnitsMaster.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_UnitsMaster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_UnitsMaster.Location = new System.Drawing.Point(21, 20);
            this.lbl_UnitsMaster.Name = "lbl_UnitsMaster";
            this.lbl_UnitsMaster.Size = new System.Drawing.Size(106, 21);
            this.lbl_UnitsMaster.TabIndex = 90;
            this.lbl_UnitsMaster.Text = "Units Master";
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
            this.tab_main.Controls.Add(this.chk_active);
            this.tab_main.Controls.Add(this.dgv_units);
            this.tab_main.Controls.Add(this.grp_srch);
            this.tab_main.Controls.Add(this.txt_decimal_points);
            this.tab_main.Controls.Add(this.lbl_decimalpoints);
            this.tab_main.Controls.Add(this.txt_code);
            this.tab_main.Controls.Add(this.lbl_code);
            this.tab_main.Controls.Add(this.txt_name);
            this.tab_main.Controls.Add(this.lbl_name);
            this.tab_main.Location = new System.Drawing.Point(4, 4);
            this.tab_main.Name = "tab_main";
            this.tab_main.Padding = new System.Windows.Forms.Padding(3);
            this.tab_main.Size = new System.Drawing.Size(1107, 449);
            this.tab_main.TabIndex = 0;
            this.tab_main.Text = "Master";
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
            this.chk_active.Location = new System.Drawing.Point(384, 31);
            this.chk_active.Name = "chk_active";
            this.chk_active.Size = new System.Drawing.Size(56, 19);
            this.chk_active.TabIndex = 3;
            this.chk_active.Text = "Active";
            this.chk_active.UseVisualStyleBackColor = false;
            // 
            // dgv_units
            // 
            this.dgv_units.AllowUserToAddRows = false;
            this.dgv_units.AllowUserToResizeColumns = false;
            this.dgv_units.AllowUserToResizeRows = false;
            this.dgv_units.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_units.BackgroundColor = System.Drawing.Color.White;
            this.dgv_units.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_units.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_units.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_units.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_units.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_units.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_units.EnableHeadersVisualStyles = false;
            this.dgv_units.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_units.Location = new System.Drawing.Point(-1, 234);
            this.dgv_units.MultiSelect = false;
            this.dgv_units.Name = "dgv_units";
            this.dgv_units.ReadOnly = true;
            this.dgv_units.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_units.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_units.RowHeadersVisible = false;
            this.dgv_units.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_units.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_units.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_units.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_units.Size = new System.Drawing.Size(1108, 212);
            this.dgv_units.TabIndex = 149;
            this.dgv_units.TabStop = false;
            this.dgv_units.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_units_CellClick);
            // 
            // grp_srch
            // 
            this.grp_srch.Controls.Add(this.txt_name_search);
            this.grp_srch.Controls.Add(this.lbl_name_search);
            this.grp_srch.Controls.Add(this.txt_code_search);
            this.grp_srch.Controls.Add(this.lbl_code_search);
            this.grp_srch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_srch.Location = new System.Drawing.Point(21, 127);
            this.grp_srch.Name = "grp_srch";
            this.grp_srch.Size = new System.Drawing.Size(457, 92);
            this.grp_srch.TabIndex = 4;
            this.grp_srch.TabStop = false;
            this.grp_srch.Text = "Search";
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
            // txt_decimal_points
            // 
            this.txt_decimal_points.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_decimal_points.Location = new System.Drawing.Point(474, 85);
            this.txt_decimal_points.MaxLength = 100;
            this.txt_decimal_points.Name = "txt_decimal_points";
            this.txt_decimal_points.Size = new System.Drawing.Size(237, 23);
            this.txt_decimal_points.TabIndex = 112;
            this.txt_decimal_points.Visible = false;
            // 
            // lbl_decimalpoints
            // 
            this.lbl_decimalpoints.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_decimalpoints.AutoSize = true;
            this.lbl_decimalpoints.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_decimalpoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_decimalpoints.Location = new System.Drawing.Point(381, 88);
            this.lbl_decimalpoints.Name = "lbl_decimalpoints";
            this.lbl_decimalpoints.Size = new System.Drawing.Size(89, 15);
            this.lbl_decimalpoints.TabIndex = 111;
            this.lbl_decimalpoints.Text = "Decimal Points";
            this.lbl_decimalpoints.Visible = false;
            // 
            // txt_code
            // 
            this.txt_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_code.Location = new System.Drawing.Point(80, 85);
            this.txt_code.MaxLength = 50;
            this.txt_code.Name = "txt_code";
            this.txt_code.Size = new System.Drawing.Size(275, 23);
            this.txt_code.TabIndex = 2;
            // 
            // lbl_code
            // 
            this.lbl_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code.AutoSize = true;
            this.lbl_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code.Location = new System.Drawing.Point(18, 88);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(35, 15);
            this.lbl_code.TabIndex = 35;
            this.lbl_code.Text = "Code";
            // 
            // txt_name
            // 
            this.txt_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name.Location = new System.Drawing.Point(80, 30);
            this.txt_name.MaxLength = 100;
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(275, 23);
            this.txt_name.TabIndex = 1;
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(18, 33);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(40, 15);
            this.lbl_name.TabIndex = 33;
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
            // frm_unitsmaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_unitsmaster";
            this.Text = "frm_unitsmaster";
            this.Load += new System.EventHandler(this.frm_unitsmaster_Load);
            this.Shown += new System.EventHandler(this.frm_unitsmaster_Shown);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_master.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            this.tab_main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_units)).EndInit();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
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
        private System.Windows.Forms.Label lbl_UnitsMaster;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_name;
        public System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.TextBox txt_code;
        private System.Windows.Forms.Label lbl_decimalpoints;
        private System.Windows.Forms.TextBox txt_decimal_points;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.TextBox txt_name_search;
        private System.Windows.Forms.Label lbl_name_search;
        private System.Windows.Forms.TextBox txt_code_search;
        private System.Windows.Forms.Label lbl_code_search;
        private System.Windows.Forms.DataGridView dgv_units;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.CheckBox chk_active;
    }
}