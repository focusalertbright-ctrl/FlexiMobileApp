namespace Manishee
{
    partial class frm_remainders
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_top = new System.Windows.Forms.Panel();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.lbl_remainder = new System.Windows.Forms.Label();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.tab_master = new System.Windows.Forms.TabControl();
            this.tab_main = new System.Windows.Forms.TabPage();
            this.txt_remainbefore = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_periodic = new System.Windows.Forms.ComboBox();
            this.txt_description = new System.Windows.Forms.TextBox();
            this.dt_remainder = new System.Windows.Forms.DateTimePicker();
            this.grp_srch = new System.Windows.Forms.GroupBox();
            this.txt_name_search = new System.Windows.Forms.TextBox();
            this.lbl_name_search = new System.Windows.Forms.Label();
            this.dgv_remainder = new System.Windows.Forms.DataGridView();
            this.lbl_periodicdate = new System.Windows.Forms.Label();
            this.lbl_reaminder = new System.Windows.Forms.Label();
            this.lbl_description = new System.Windows.Forms.Label();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_master.SuspendLayout();
            this.tab_main.SuspendLayout();
            this.grp_srch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_remainder)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.txt_mid);
            this.pnl_top.Controls.Add(this.lbl_remainder);
            this.pnl_top.Controls.Add(this.btn_delete);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_clear);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1487, 65);
            this.pnl_top.TabIndex = 0;
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(172, 25);
            this.txt_mid.Margin = new System.Windows.Forms.Padding(4);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(52, 27);
            this.txt_mid.TabIndex = 88;
            this.txt_mid.Visible = false;
            // 
            // lbl_remainder
            // 
            this.lbl_remainder.AutoSize = true;
            this.lbl_remainder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_remainder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_remainder.Location = new System.Drawing.Point(40, 25);
            this.lbl_remainder.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_remainder.Name = "lbl_remainder";
            this.lbl_remainder.Size = new System.Drawing.Size(103, 28);
            this.lbl_remainder.TabIndex = 87;
            this.lbl_remainder.Text = "Reminder";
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
            this.btn_delete.Location = new System.Drawing.Point(1117, 15);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(4);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_delete.Size = new System.Drawing.Size(113, 36);
            this.btn_delete.TabIndex = 86;
            this.btn_delete.TabStop = false;
            this.btn_delete.Text = "       &Delete";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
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
            this.btn_close.Location = new System.Drawing.Point(1239, 15);
            this.btn_close.Margin = new System.Windows.Forms.Padding(4);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_close.Size = new System.Drawing.Size(113, 36);
            this.btn_close.TabIndex = 85;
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
            this.btn_clear.Location = new System.Drawing.Point(996, 15);
            this.btn_clear.Margin = new System.Windows.Forms.Padding(4);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_clear.Size = new System.Drawing.Size(113, 36);
            this.btn_clear.TabIndex = 84;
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
            this.btn_save.Location = new System.Drawing.Point(875, 15);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_save.Size = new System.Drawing.Size(113, 36);
            this.btn_save.TabIndex = 83;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.pnl_buttom);
            this.pnl_center.Controls.Add(this.tab_master);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 65);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1487, 735);
            this.pnl_center.TabIndex = 1;
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 709);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1487, 26);
            this.pnl_buttom.TabIndex = 6;
            // 
            // tab_master
            // 
            this.tab_master.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_master.Controls.Add(this.tab_main);
            this.tab_master.Dock = System.Windows.Forms.DockStyle.Top;
            this.tab_master.Location = new System.Drawing.Point(0, 0);
            this.tab_master.Margin = new System.Windows.Forms.Padding(4);
            this.tab_master.Name = "tab_master";
            this.tab_master.SelectedIndex = 0;
            this.tab_master.Size = new System.Drawing.Size(1487, 702);
            this.tab_master.TabIndex = 0;
            // 
            // tab_main
            // 
            this.tab_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_main.Controls.Add(this.txt_remainbefore);
            this.tab_main.Controls.Add(this.label1);
            this.tab_main.Controls.Add(this.cmb_periodic);
            this.tab_main.Controls.Add(this.txt_description);
            this.tab_main.Controls.Add(this.dt_remainder);
            this.tab_main.Controls.Add(this.grp_srch);
            this.tab_main.Controls.Add(this.dgv_remainder);
            this.tab_main.Controls.Add(this.lbl_periodicdate);
            this.tab_main.Controls.Add(this.lbl_reaminder);
            this.tab_main.Controls.Add(this.lbl_description);
            this.tab_main.Controls.Add(this.txt_Name);
            this.tab_main.Controls.Add(this.lbl_name);
            this.tab_main.ForeColor = System.Drawing.Color.Black;
            this.tab_main.Location = new System.Drawing.Point(4, 4);
            this.tab_main.Margin = new System.Windows.Forms.Padding(4);
            this.tab_main.Name = "tab_main";
            this.tab_main.Padding = new System.Windows.Forms.Padding(4);
            this.tab_main.Size = new System.Drawing.Size(1479, 673);
            this.tab_main.TabIndex = 0;
            this.tab_main.Text = "Master";
            // 
            // txt_remainbefore
            // 
            this.txt_remainbefore.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txt_remainbefore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_remainbefore.Location = new System.Drawing.Point(837, 210);
            this.txt_remainbefore.Margin = new System.Windows.Forms.Padding(4);
            this.txt_remainbefore.MaxLength = 1000;
            this.txt_remainbefore.Name = "txt_remainbefore";
            this.txt_remainbefore.Size = new System.Drawing.Size(265, 27);
            this.txt_remainbefore.TabIndex = 174;
            this.txt_remainbefore.TextChanged += new System.EventHandler(this.txt_remainbefore_TextChanged_1);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label1.Location = new System.Drawing.Point(637, 220);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 154;
            this.label1.Text = "Reminder Before";
            // 
            // cmb_periodic
            // 
            this.cmb_periodic.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.cmb_periodic.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_periodic.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_periodic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_periodic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_periodic.FormattingEnabled = true;
            this.cmb_periodic.Items.AddRange(new object[] {
            "",
            "Weekly",
            "Monthly",
            "Quarterly",
            "Annually",
            "Biannually"});
            this.cmb_periodic.Location = new System.Drawing.Point(837, 129);
            this.cmb_periodic.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_periodic.Name = "cmb_periodic";
            this.cmb_periodic.Size = new System.Drawing.Size(265, 28);
            this.cmb_periodic.TabIndex = 152;
            // 
            // txt_description
            // 
            this.txt_description.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txt_description.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_description.Location = new System.Drawing.Point(185, 111);
            this.txt_description.Margin = new System.Windows.Forms.Padding(4);
            this.txt_description.MaxLength = 70;
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new System.Drawing.Size(368, 88);
            this.txt_description.TabIndex = 151;
            this.txt_description.TextChanged += new System.EventHandler(this.txt_description_TextChanged);
            // 
            // dt_remainder
            // 
            this.dt_remainder.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.dt_remainder.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_remainder.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_remainder.CustomFormat = "dd/MM/yyyy";
            this.dt_remainder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_remainder.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_remainder.Location = new System.Drawing.Point(837, 49);
            this.dt_remainder.Margin = new System.Windows.Forms.Padding(4);
            this.dt_remainder.Name = "dt_remainder";
            this.dt_remainder.Size = new System.Drawing.Size(265, 29);
            this.dt_remainder.TabIndex = 149;
            // 
            // grp_srch
            // 
            this.grp_srch.Controls.Add(this.txt_name_search);
            this.grp_srch.Controls.Add(this.lbl_name_search);
            this.grp_srch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_srch.Location = new System.Drawing.Point(40, 247);
            this.grp_srch.Margin = new System.Windows.Forms.Padding(4);
            this.grp_srch.Name = "grp_srch";
            this.grp_srch.Padding = new System.Windows.Forms.Padding(4);
            this.grp_srch.Size = new System.Drawing.Size(353, 116);
            this.grp_srch.TabIndex = 148;
            this.grp_srch.TabStop = false;
            this.grp_srch.Text = "Search";
            // 
            // txt_name_search
            // 
            this.txt_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name_search.Location = new System.Drawing.Point(27, 62);
            this.txt_name_search.Margin = new System.Windows.Forms.Padding(4);
            this.txt_name_search.Name = "txt_name_search";
            this.txt_name_search.Size = new System.Drawing.Size(311, 27);
            this.txt_name_search.TabIndex = 12;
            this.txt_name_search.TextChanged += new System.EventHandler(this.txt_name_search_TextChanged);
            // 
            // lbl_name_search
            // 
            this.lbl_name_search.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name_search.AutoSize = true;
            this.lbl_name_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name_search.Location = new System.Drawing.Point(117, 27);
            this.lbl_name_search.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_name_search.Name = "lbl_name_search";
            this.lbl_name_search.Size = new System.Drawing.Size(51, 20);
            this.lbl_name_search.TabIndex = 45;
            this.lbl_name_search.Text = "Name";
            // 
            // dgv_remainder
            // 
            this.dgv_remainder.AllowUserToAddRows = false;
            this.dgv_remainder.AllowUserToResizeColumns = false;
            this.dgv_remainder.AllowUserToResizeRows = false;
            this.dgv_remainder.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_remainder.BackgroundColor = System.Drawing.Color.White;
            this.dgv_remainder.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_remainder.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_remainder.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_remainder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_remainder.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_remainder.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_remainder.EnableHeadersVisualStyles = false;
            this.dgv_remainder.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_remainder.Location = new System.Drawing.Point(-8, 412);
            this.dgv_remainder.Margin = new System.Windows.Forms.Padding(4);
            this.dgv_remainder.MultiSelect = false;
            this.dgv_remainder.Name = "dgv_remainder";
            this.dgv_remainder.ReadOnly = true;
            this.dgv_remainder.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_remainder.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_remainder.RowHeadersVisible = false;
            this.dgv_remainder.RowHeadersWidth = 51;
            this.dgv_remainder.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_remainder.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_remainder.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_remainder.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_remainder.Size = new System.Drawing.Size(1484, 257);
            this.dgv_remainder.TabIndex = 147;
            this.dgv_remainder.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_remainder_CellClick);
            // 
            // lbl_periodicdate
            // 
            this.lbl_periodicdate.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_periodicdate.AutoSize = true;
            this.lbl_periodicdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_periodicdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_periodicdate.Location = new System.Drawing.Point(637, 129);
            this.lbl_periodicdate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_periodicdate.Name = "lbl_periodicdate";
            this.lbl_periodicdate.Size = new System.Drawing.Size(69, 20);
            this.lbl_periodicdate.TabIndex = 126;
            this.lbl_periodicdate.Text = "Periodic ";
            // 
            // lbl_reaminder
            // 
            this.lbl_reaminder.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_reaminder.AutoSize = true;
            this.lbl_reaminder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_reaminder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_reaminder.Location = new System.Drawing.Point(637, 55);
            this.lbl_reaminder.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_reaminder.Name = "lbl_reaminder";
            this.lbl_reaminder.Size = new System.Drawing.Size(114, 20);
            this.lbl_reaminder.TabIndex = 125;
            this.lbl_reaminder.Text = "Reminder Date";
            // 
            // lbl_description
            // 
            this.lbl_description.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_description.AutoSize = true;
            this.lbl_description.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_description.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_description.Location = new System.Drawing.Point(36, 114);
            this.lbl_description.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_description.Name = "lbl_description";
            this.lbl_description.Size = new System.Drawing.Size(89, 20);
            this.lbl_description.TabIndex = 123;
            this.lbl_description.Text = "Description";
            // 
            // txt_Name
            // 
            this.txt_Name.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txt_Name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Name.Location = new System.Drawing.Point(185, 46);
            this.txt_Name.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Name.MaxLength = 70;
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(365, 27);
            this.txt_Name.TabIndex = 42;
            this.txt_Name.TextChanged += new System.EventHandler(this.txt_Name_TextChanged);
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(36, 49);
            this.lbl_name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(51, 20);
            this.lbl_name.TabIndex = 43;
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
            // frm_remainders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1487, 800);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_remainders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remainders";
            this.Load += new System.EventHandler(this.frm_remainders_Load);
            this.Shown += new System.EventHandler(this.frm_remainders_Shown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_master.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            this.tab_main.PerformLayout();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_remainder)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.TabControl tab_master;
        private System.Windows.Forms.TabPage tab_main;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Label lbl_remainder;
        public System.Windows.Forms.TextBox txt_mid;
        public System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Label lbl_description;
        private System.Windows.Forms.Label lbl_periodicdate;
        private System.Windows.Forms.Label lbl_reaminder;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.DataGridView dgv_remainder;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.TextBox txt_name_search;
        private System.Windows.Forms.Label lbl_name_search;
        public System.Windows.Forms.TextBox txt_description;
        private System.Windows.Forms.DateTimePicker dt_remainder;
        private System.Windows.Forms.ComboBox cmb_periodic;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox txt_remainbefore;
    }
}