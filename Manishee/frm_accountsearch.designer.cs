namespace Manishee
{
    partial class frm_accountsearch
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_accountsearch));
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_customize = new System.Windows.Forms.Button();
            this.txt_masterindex = new System.Windows.Forms.TextBox();
            this.txt_movesearch = new System.Windows.Forms.TextBox();
            this.lbl_loading = new System.Windows.Forms.Label();
            this.chk_selectall = new System.Windows.Forms.CheckBox();
            this.btn_back = new System.Windows.Forms.Button();
            this.chk_treeview = new System.Windows.Forms.CheckBox();
            this.lbl_group = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_dsearch = new System.Windows.Forms.Button();
            this.grp_search = new System.Windows.Forms.GroupBox();
            this.cmb_code = new System.Windows.Forms.ComboBox();
            this.cmb_name = new System.Windows.Forms.ComboBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.lbl_name = new System.Windows.Forms.Label();
            this.grp_action = new System.Windows.Forms.GroupBox();
            this.btn_set = new System.Windows.Forms.Button();
            this.btn_delgrp = new System.Windows.Forms.Button();
            this.btn_move = new System.Windows.Forms.Button();
            this.btn_addgrp = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.panel_body = new System.Windows.Forms.Panel();
            this.lbl_nodata = new System.Windows.Forms.Label();
            this.dgv_tree = new System.Windows.Forms.DataGridView();
            this.tree_accounts = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse6 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse7 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse8 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse9 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse10 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse11 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse12 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse13 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.lbl_mastername = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.grp_search.SuspendLayout();
            this.grp_action.SuspendLayout();
            this.panel_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tree)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.lbl_mastername);
            this.pnl_top.Controls.Add(this.btn_customize);
            this.pnl_top.Controls.Add(this.txt_masterindex);
            this.pnl_top.Controls.Add(this.txt_movesearch);
            this.pnl_top.Controls.Add(this.lbl_loading);
            this.pnl_top.Controls.Add(this.chk_selectall);
            this.pnl_top.Controls.Add(this.btn_back);
            this.pnl_top.Controls.Add(this.chk_treeview);
            this.pnl_top.Controls.Add(this.lbl_group);
            this.pnl_top.Controls.Add(this.label1);
            this.pnl_top.Controls.Add(this.btn_dsearch);
            this.pnl_top.Controls.Add(this.grp_search);
            this.pnl_top.Controls.Add(this.grp_action);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 118);
            this.pnl_top.TabIndex = 1;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // btn_customize
            // 
            this.btn_customize.BackColor = System.Drawing.Color.White;
            this.btn_customize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_customize.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_customize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_customize.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_customize.Location = new System.Drawing.Point(518, 59);
            this.btn_customize.Name = "btn_customize";
            this.btn_customize.Size = new System.Drawing.Size(99, 23);
            this.btn_customize.TabIndex = 88;
            this.btn_customize.TabStop = false;
            this.btn_customize.Text = "Add Fields";
            this.btn_customize.UseVisualStyleBackColor = false;
            this.btn_customize.Visible = false;
            this.btn_customize.Click += new System.EventHandler(this.btn_customize_Click);
            // 
            // txt_masterindex
            // 
            this.txt_masterindex.Enabled = false;
            this.txt_masterindex.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_masterindex.Location = new System.Drawing.Point(228, 95);
            this.txt_masterindex.MaxLength = 70;
            this.txt_masterindex.Name = "txt_masterindex";
            this.txt_masterindex.Size = new System.Drawing.Size(30, 23);
            this.txt_masterindex.TabIndex = 87;
            this.txt_masterindex.Visible = false;
            // 
            // txt_movesearch
            // 
            this.txt_movesearch.Enabled = false;
            this.txt_movesearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_movesearch.Location = new System.Drawing.Point(213, 95);
            this.txt_movesearch.MaxLength = 70;
            this.txt_movesearch.Name = "txt_movesearch";
            this.txt_movesearch.Size = new System.Drawing.Size(30, 23);
            this.txt_movesearch.TabIndex = 86;
            this.txt_movesearch.Visible = false;
            // 
            // lbl_loading
            // 
            this.lbl_loading.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_loading.AutoSize = true;
            this.lbl_loading.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_loading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_loading.Location = new System.Drawing.Point(877, 101);
            this.lbl_loading.Name = "lbl_loading";
            this.lbl_loading.Size = new System.Drawing.Size(68, 15);
            this.lbl_loading.TabIndex = 85;
            this.lbl_loading.Text = "Loading......";
            this.lbl_loading.Visible = false;
            // 
            // chk_selectall
            // 
            this.chk_selectall.AutoSize = true;
            this.chk_selectall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_selectall.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_selectall.FlatAppearance.BorderSize = 2;
            this.chk_selectall.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_selectall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_selectall.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_selectall.ForeColor = System.Drawing.Color.White;
            this.chk_selectall.Location = new System.Drawing.Point(1024, 102);
            this.chk_selectall.Name = "chk_selectall";
            this.chk_selectall.Size = new System.Drawing.Size(69, 17);
            this.chk_selectall.TabIndex = 84;
            this.chk_selectall.TabStop = false;
            this.chk_selectall.Text = "Select All";
            this.chk_selectall.UseVisualStyleBackColor = false;
            this.chk_selectall.CheckedChanged += new System.EventHandler(this.chk_selectall_CheckedChanged);
            // 
            // btn_back
            // 
            this.btn_back.BackColor = System.Drawing.Color.White;
            this.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_back.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_back.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_back.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_back.Location = new System.Drawing.Point(264, 98);
            this.btn_back.Name = "btn_back";
            this.btn_back.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_back.Size = new System.Drawing.Size(50, 20);
            this.btn_back.TabIndex = 83;
            this.btn_back.TabStop = false;
            this.btn_back.Text = "&Back";
            this.btn_back.UseVisualStyleBackColor = false;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // chk_treeview
            // 
            this.chk_treeview.AutoSize = true;
            this.chk_treeview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_treeview.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_treeview.FlatAppearance.BorderSize = 2;
            this.chk_treeview.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_treeview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_treeview.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_treeview.ForeColor = System.Drawing.Color.White;
            this.chk_treeview.Location = new System.Drawing.Point(19, 98);
            this.chk_treeview.Name = "chk_treeview";
            this.chk_treeview.Size = new System.Drawing.Size(77, 17);
            this.chk_treeview.TabIndex = 82;
            this.chk_treeview.TabStop = false;
            this.chk_treeview.Text = "Expand All";
            this.chk_treeview.UseVisualStyleBackColor = false;
            this.chk_treeview.CheckedChanged += new System.EventHandler(this.chk_active_CheckedChanged_1);
            // 
            // lbl_group
            // 
            this.lbl_group.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_group.AutoSize = true;
            this.lbl_group.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.lbl_group.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_group.ForeColor = System.Drawing.Color.White;
            this.lbl_group.Location = new System.Drawing.Point(320, 102);
            this.lbl_group.Name = "lbl_group";
            this.lbl_group.Size = new System.Drawing.Size(0, 13);
            this.lbl_group.TabIndex = 81;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(543, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 80;
            this.label1.Text = "Alt + S";
            // 
            // btn_dsearch
            // 
            this.btn_dsearch.BackColor = System.Drawing.Color.White;
            this.btn_dsearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_dsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_dsearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_dsearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_dsearch.Location = new System.Drawing.Point(518, 30);
            this.btn_dsearch.Name = "btn_dsearch";
            this.btn_dsearch.Size = new System.Drawing.Size(99, 23);
            this.btn_dsearch.TabIndex = 3;
            this.btn_dsearch.TabStop = false;
            this.btn_dsearch.Text = "Detailed &Search";
            this.btn_dsearch.UseVisualStyleBackColor = false;
            this.btn_dsearch.Click += new System.EventHandler(this.cmb_button_sales_ac_Click);
            // 
            // grp_search
            // 
            this.grp_search.Controls.Add(this.cmb_code);
            this.grp_search.Controls.Add(this.cmb_name);
            this.grp_search.Controls.Add(this.lbl_code);
            this.grp_search.Controls.Add(this.lbl_name);
            this.grp_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_search.Location = new System.Drawing.Point(19, 12);
            this.grp_search.Name = "grp_search";
            this.grp_search.Size = new System.Drawing.Size(493, 70);
            this.grp_search.TabIndex = 79;
            this.grp_search.TabStop = false;
            this.grp_search.Text = "&Search";
            this.grp_search.Enter += new System.EventHandler(this.grp_search_Enter);
            // 
            // cmb_code
            // 
            this.cmb_code.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_code.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_code.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_code.FormattingEnabled = true;
            this.cmb_code.Location = new System.Drawing.Point(283, 35);
            this.cmb_code.Name = "cmb_code";
            this.cmb_code.Size = new System.Drawing.Size(193, 23);
            this.cmb_code.TabIndex = 3;
            this.cmb_code.SelectedIndexChanged += new System.EventHandler(this.cmb_code_SelectedIndexChanged);
            // 
            // cmb_name
            // 
            this.cmb_name.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_name.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_name.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_name.FormattingEnabled = true;
            this.cmb_name.Location = new System.Drawing.Point(10, 35);
            this.cmb_name.Name = "cmb_name";
            this.cmb_name.Size = new System.Drawing.Size(260, 23);
            this.cmb_name.TabIndex = 2;
            this.cmb_name.SelectedIndexChanged += new System.EventHandler(this.cmb_name_SelectedIndexChanged);
            this.cmb_name.Leave += new System.EventHandler(this.cmb_name_Leave);
            // 
            // lbl_code
            // 
            this.lbl_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code.AutoSize = true;
            this.lbl_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code.Location = new System.Drawing.Point(357, 13);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(35, 15);
            this.lbl_code.TabIndex = 44;
            this.lbl_code.Text = "Code";
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(113, 13);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(40, 15);
            this.lbl_name.TabIndex = 43;
            this.lbl_name.Text = "Name";
            // 
            // grp_action
            // 
            this.grp_action.Controls.Add(this.btn_set);
            this.grp_action.Controls.Add(this.btn_delgrp);
            this.grp_action.Controls.Add(this.btn_move);
            this.grp_action.Controls.Add(this.btn_addgrp);
            this.grp_action.Controls.Add(this.btn_delete);
            this.grp_action.Controls.Add(this.btn_add);
            this.grp_action.Controls.Add(this.btn_close);
            this.grp_action.Controls.Add(this.btn_edit);
            this.grp_action.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_action.Location = new System.Drawing.Point(623, 7);
            this.grp_action.Name = "grp_action";
            this.grp_action.Size = new System.Drawing.Size(471, 93);
            this.grp_action.TabIndex = 78;
            this.grp_action.TabStop = false;
            this.grp_action.Text = "Action";
            // 
            // btn_set
            // 
            this.btn_set.BackColor = System.Drawing.Color.White;
            this.btn_set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_set.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_set.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_set.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_set.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_set.Location = new System.Drawing.Point(350, 54);
            this.btn_set.Name = "btn_set";
            this.btn_set.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_set.Size = new System.Drawing.Size(98, 29);
            this.btn_set.TabIndex = 11;
            this.btn_set.TabStop = false;
            this.btn_set.Text = "&Settings";
            this.btn_set.UseVisualStyleBackColor = false;
            this.btn_set.Click += new System.EventHandler(this.btn_set_Click);
            // 
            // btn_delgrp
            // 
            this.btn_delgrp.BackColor = System.Drawing.Color.White;
            this.btn_delgrp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_delgrp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_delgrp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_delgrp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delgrp.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_delgrp.Location = new System.Drawing.Point(236, 54);
            this.btn_delgrp.Name = "btn_delgrp";
            this.btn_delgrp.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_delgrp.Size = new System.Drawing.Size(98, 29);
            this.btn_delgrp.TabIndex = 10;
            this.btn_delgrp.TabStop = false;
            this.btn_delgrp.Text = "De&lete Group";
            this.btn_delgrp.UseVisualStyleBackColor = false;
            this.btn_delgrp.Click += new System.EventHandler(this.btn_delgrp_Click);
            // 
            // btn_move
            // 
            this.btn_move.BackColor = System.Drawing.Color.White;
            this.btn_move.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_move.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_move.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_move.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_move.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_move.Location = new System.Drawing.Point(122, 54);
            this.btn_move.Name = "btn_move";
            this.btn_move.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_move.Size = new System.Drawing.Size(98, 29);
            this.btn_move.TabIndex = 9;
            this.btn_move.TabStop = false;
            this.btn_move.Text = "&Move";
            this.btn_move.UseVisualStyleBackColor = false;
            this.btn_move.Click += new System.EventHandler(this.btn_move_Click);
            // 
            // btn_addgrp
            // 
            this.btn_addgrp.BackColor = System.Drawing.Color.White;
            this.btn_addgrp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_addgrp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_addgrp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_addgrp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_addgrp.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_addgrp.Location = new System.Drawing.Point(6, 54);
            this.btn_addgrp.Name = "btn_addgrp";
            this.btn_addgrp.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_addgrp.Size = new System.Drawing.Size(98, 29);
            this.btn_addgrp.TabIndex = 8;
            this.btn_addgrp.TabStop = false;
            this.btn_addgrp.Text = "Add &Group";
            this.btn_addgrp.UseVisualStyleBackColor = false;
            this.btn_addgrp.Click += new System.EventHandler(this.btn_addgrp_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.White;
            this.btn_delete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_delete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_delete.Location = new System.Drawing.Point(236, 17);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_delete.Size = new System.Drawing.Size(98, 29);
            this.btn_delete.TabIndex = 6;
            this.btn_delete.TabStop = false;
            this.btn_delete.Text = "&Delete";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.Color.White;
            this.btn_add.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_add.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_add.Location = new System.Drawing.Point(6, 17);
            this.btn_add.Name = "btn_add";
            this.btn_add.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_add.Size = new System.Drawing.Size(98, 29);
            this.btn_add.TabIndex = 4;
            this.btn_add.TabStop = false;
            this.btn_add.Text = "&Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(350, 17);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(98, 29);
            this.btn_close.TabIndex = 7;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.Color.White;
            this.btn_edit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_edit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_edit.Location = new System.Drawing.Point(122, 17);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_edit.Size = new System.Drawing.Size(98, 29);
            this.btn_edit.TabIndex = 5;
            this.btn_edit.TabStop = false;
            this.btn_edit.Text = "&Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // panel_body
            // 
            this.panel_body.BackColor = System.Drawing.Color.White;
            this.panel_body.Controls.Add(this.lbl_nodata);
            this.panel_body.Controls.Add(this.dgv_tree);
            this.panel_body.Controls.Add(this.tree_accounts);
            this.panel_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_body.Location = new System.Drawing.Point(0, 118);
            this.panel_body.Name = "panel_body";
            this.panel_body.Size = new System.Drawing.Size(1115, 476);
            this.panel_body.TabIndex = 2;
            // 
            // lbl_nodata
            // 
            this.lbl_nodata.AutoSize = true;
            this.lbl_nodata.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.lbl_nodata.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nodata.ForeColor = System.Drawing.Color.Transparent;
            this.lbl_nodata.Location = new System.Drawing.Point(625, 27);
            this.lbl_nodata.Name = "lbl_nodata";
            this.lbl_nodata.Size = new System.Drawing.Size(73, 21);
            this.lbl_nodata.TabIndex = 27;
            this.lbl_nodata.Text = "No Data";
            this.lbl_nodata.Visible = false;
            // 
            // dgv_tree
            // 
            this.dgv_tree.AllowUserToAddRows = false;
            this.dgv_tree.AllowUserToResizeColumns = false;
            this.dgv_tree.AllowUserToResizeRows = false;
            this.dgv_tree.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_tree.BackgroundColor = System.Drawing.Color.White;
            this.dgv_tree.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_tree.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_tree.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgv_tree.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_tree.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgv_tree.Dock = System.Windows.Forms.DockStyle.Right;
            this.dgv_tree.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_tree.EnableHeadersVisualStyles = false;
            this.dgv_tree.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_tree.Location = new System.Drawing.Point(264, 0);
            this.dgv_tree.MultiSelect = false;
            this.dgv_tree.Name = "dgv_tree";
            this.dgv_tree.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_tree.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgv_tree.RowHeadersVisible = false;
            this.dgv_tree.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_tree.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_tree.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_tree.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_tree.Size = new System.Drawing.Size(851, 476);
            this.dgv_tree.TabIndex = 4;
            this.dgv_tree.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_finance_CellContentClick);
            this.dgv_tree.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_tree_CellDoubleClick);
            this.dgv_tree.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_tree_CellEnter);
            this.dgv_tree.CellValidated += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_tree_CellValidated);
            this.dgv_tree.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_tree_CellValueChanged);
            this.dgv_tree.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgv_tree_RowsAdded);
            this.dgv_tree.Scroll += new System.Windows.Forms.ScrollEventHandler(this.dgv_finance_Scroll);
            this.dgv_tree.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_finance_KeyDown);
            this.dgv_tree.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgv_finance_KeyPress);
            this.dgv_tree.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgv_finance_KeyUp);
            this.dgv_tree.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgv_finance_MouseDoubleClick);
            // 
            // tree_accounts
            // 
            this.tree_accounts.BackColor = System.Drawing.Color.White;
            this.tree_accounts.Dock = System.Windows.Forms.DockStyle.Left;
            this.tree_accounts.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tree_accounts.FullRowSelect = true;
            this.tree_accounts.HideSelection = false;
            this.tree_accounts.ImageIndex = 1;
            this.tree_accounts.ImageList = this.imageList1;
            this.tree_accounts.Location = new System.Drawing.Point(0, 0);
            this.tree_accounts.Name = "tree_accounts";
            this.tree_accounts.SelectedImageIndex = 0;
            this.tree_accounts.Size = new System.Drawing.Size(266, 476);
            this.tree_accounts.TabIndex = 1;
            this.tree_accounts.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.tree_accounts_DrawNode);
            this.tree_accounts.BeforeSelect += new System.Windows.Forms.TreeViewCancelEventHandler(this.tree_accounts_BeforeSelect);
            this.tree_accounts.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tree_accounts_AfterSelect);
            this.tree_accounts.Leave += new System.EventHandler(this.tree_accounts_Leave);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "folder (2).png");
            this.imageList1.Images.SetKeyName(1, "vector (12).png");
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 15;
            this.bunifuElipse2.TargetControl = this.dgv_tree;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_add;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_close;
            // 
            // bunifuElipse5
            // 
            this.bunifuElipse5.ElipseRadius = 25;
            this.bunifuElipse5.TargetControl = this.btn_edit;
            // 
            // bunifuElipse6
            // 
            this.bunifuElipse6.ElipseRadius = 25;
            this.bunifuElipse6.TargetControl = this.btn_delete;
            // 
            // bunifuElipse7
            // 
            this.bunifuElipse7.ElipseRadius = 25;
            this.bunifuElipse7.TargetControl = this.btn_dsearch;
            // 
            // bunifuElipse8
            // 
            this.bunifuElipse8.ElipseRadius = 25;
            this.bunifuElipse8.TargetControl = this.btn_addgrp;
            // 
            // bunifuElipse9
            // 
            this.bunifuElipse9.ElipseRadius = 25;
            this.bunifuElipse9.TargetControl = this.btn_move;
            // 
            // bunifuElipse10
            // 
            this.bunifuElipse10.ElipseRadius = 25;
            this.bunifuElipse10.TargetControl = this.btn_back;
            // 
            // bunifuElipse11
            // 
            this.bunifuElipse11.ElipseRadius = 25;
            this.bunifuElipse11.TargetControl = this.btn_delgrp;
            // 
            // bunifuElipse12
            // 
            this.bunifuElipse12.ElipseRadius = 25;
            this.bunifuElipse12.TargetControl = this.btn_set;
            // 
            // bunifuElipse13
            // 
            this.bunifuElipse13.ElipseRadius = 25;
            this.bunifuElipse13.TargetControl = this.btn_customize;
            // 
            // lbl_mastername
            // 
            this.lbl_mastername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_mastername.AutoSize = true;
            this.lbl_mastername.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_mastername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_mastername.Location = new System.Drawing.Point(99, 94);
            this.lbl_mastername.Name = "lbl_mastername";
            this.lbl_mastername.Size = new System.Drawing.Size(129, 21);
            this.lbl_mastername.TabIndex = 89;
            this.lbl_mastername.Text = "Account Master";
            // 
            // frm_accountsearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1115, 594);
            this.Controls.Add(this.panel_body);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_accountsearch";
            this.Text = "Accounts Master";
            this.Load += new System.EventHandler(this.frm_financesearch_Load);
            this.Shown += new System.EventHandler(this.frm_financesearch_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_financesearch_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.frm_financesearch_KeyUp);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.grp_search.ResumeLayout(false);
            this.grp_search.PerformLayout();
            this.grp_action.ResumeLayout(false);
            this.panel_body.ResumeLayout(false);
            this.panel_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tree)).EndInit();
            this.ResumeLayout(false);

        }

        

        #endregion

        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel panel_body;
        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.DataGridView dgv_tree;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private System.Windows.Forms.Button btn_add;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private System.Windows.Forms.Button btn_edit;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.GroupBox grp_search;
        private System.Windows.Forms.GroupBox grp_action;
        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Button btn_delete;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse6;
        private System.Windows.Forms.Button btn_dsearch;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TreeView tree_accounts;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label lbl_group;
        private System.Windows.Forms.Button btn_addgrp;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse8;
        private System.Windows.Forms.CheckBox chk_treeview;
        private System.Windows.Forms.ComboBox cmb_code;
        private System.Windows.Forms.Button btn_back;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse9;
        private System.Windows.Forms.CheckBox chk_selectall;
        private System.Windows.Forms.Button btn_move;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse10;
        private System.Windows.Forms.Button btn_delgrp;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse11;
        private System.Windows.Forms.Button btn_set;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse12;
        private System.Windows.Forms.Label lbl_nodata;
        private System.Windows.Forms.Label lbl_loading;
        public System.Windows.Forms.ComboBox cmb_name;
        private System.Windows.Forms.TextBox txt_movesearch;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse13;
        public System.Windows.Forms.Button btn_customize;
        private System.Windows.Forms.TextBox txt_masterindex;
        public System.Windows.Forms.Label lbl_mastername;
    }
}