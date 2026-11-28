namespace Manishee
{
    partial class frm_transactionmastersettings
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_control_transactionmastersettings = new System.Windows.Forms.TabControl();
            this.tab_account = new System.Windows.Forms.TabPage();
            this.dgv_attachments = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewComboBoxColumn1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lbl_attachments = new System.Windows.Forms.Label();
            this.dgv_custom = new System.Windows.Forms.DataGridView();
            this.SNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Field = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FieldName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FieldType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.FieldView = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lbl_customfield = new System.Windows.Forms.Label();
            this.chk_ebable = new System.Windows.Forms.CheckBox();
            this.txt_title = new System.Windows.Forms.TextBox();
            this.lbl_title = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_control_transactionmastersettings.SuspendLayout();
            this.tab_account.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_attachments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_custom)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_update);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1036, 44);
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
            this.btn_close.Location = new System.Drawing.Point(752, 9);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 29;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.Color.White;
            this.btn_update.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_update.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_update.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_update.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_update.Location = new System.Drawing.Point(644, 9);
            this.btn_update.Name = "btn_update";
            this.btn_update.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_update.Size = new System.Drawing.Size(91, 29);
            this.btn_update.TabIndex = 28;
            this.btn_update.TabStop = false;
            this.btn_update.Text = "         &Update";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // pnl_center
            // 
            this.pnl_center.Controls.Add(this.tab_control_transactionmastersettings);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 44);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1036, 576);
            this.pnl_center.TabIndex = 1;
            // 
            // tab_control_transactionmastersettings
            // 
            this.tab_control_transactionmastersettings.Controls.Add(this.tab_account);
            this.tab_control_transactionmastersettings.Controls.Add(this.tabPage2);
            this.tab_control_transactionmastersettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_control_transactionmastersettings.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.tab_control_transactionmastersettings.Location = new System.Drawing.Point(0, 0);
            this.tab_control_transactionmastersettings.Name = "tab_control_transactionmastersettings";
            this.tab_control_transactionmastersettings.SelectedIndex = 0;
            this.tab_control_transactionmastersettings.Size = new System.Drawing.Size(1036, 576);
            this.tab_control_transactionmastersettings.TabIndex = 0;
            // 
            // tab_account
            // 
            this.tab_account.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_account.Controls.Add(this.dgv_attachments);
            this.tab_account.Controls.Add(this.lbl_attachments);
            this.tab_account.Controls.Add(this.dgv_custom);
            this.tab_account.Controls.Add(this.lbl_customfield);
            this.tab_account.Controls.Add(this.chk_ebable);
            this.tab_account.Controls.Add(this.txt_title);
            this.tab_account.Controls.Add(this.lbl_title);
            this.tab_account.Location = new System.Drawing.Point(4, 22);
            this.tab_account.Name = "tab_account";
            this.tab_account.Padding = new System.Windows.Forms.Padding(3);
            this.tab_account.Size = new System.Drawing.Size(1028, 550);
            this.tab_account.TabIndex = 0;
            this.tab_account.Text = "Custom Settings";
            // 
            // dgv_attachments
            // 
            this.dgv_attachments.AllowUserToAddRows = false;
            this.dgv_attachments.AllowUserToDeleteRows = false;
            this.dgv_attachments.AllowUserToResizeColumns = false;
            this.dgv_attachments.AllowUserToResizeRows = false;
            this.dgv_attachments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgv_attachments.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.dgv_attachments.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_attachments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_attachments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgv_attachments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_attachments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewComboBoxColumn1,
            this.dataGridViewComboBoxColumn2});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_attachments.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgv_attachments.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_attachments.EnableHeadersVisualStyles = false;
            this.dgv_attachments.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_attachments.Location = new System.Drawing.Point(11, 385);
            this.dgv_attachments.MultiSelect = false;
            this.dgv_attachments.Name = "dgv_attachments";
            this.dgv_attachments.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_attachments.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgv_attachments.RowHeadersVisible = false;
            this.dgv_attachments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_attachments.Size = new System.Drawing.Size(465, 143);
            this.dgv_attachments.TabIndex = 80;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "SNo";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 40;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Field";
            this.dataGridViewTextBoxColumn2.MaxInputLength = 49;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Visible = false;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Field Name";
            this.dataGridViewTextBoxColumn3.MaxInputLength = 20;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 150;
            // 
            // dataGridViewComboBoxColumn1
            // 
            this.dataGridViewComboBoxColumn1.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dataGridViewComboBoxColumn1.HeaderText = "Field Type";
            this.dataGridViewComboBoxColumn1.Items.AddRange(new object[] {
            "Text",
            "Multiline Text",
            "Number",
            "Decimal",
            "Combobox",
            "Date",
            "Masked Date",
            "Image",
            "File",
            "Acc Master",
            "Prod Master",
            "CC Master"});
            this.dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            this.dataGridViewComboBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewComboBoxColumn1.Visible = false;
            // 
            // dataGridViewComboBoxColumn2
            // 
            this.dataGridViewComboBoxColumn2.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dataGridViewComboBoxColumn2.HeaderText = "Field View";
            this.dataGridViewComboBoxColumn2.Items.AddRange(new object[] {
            "Normal",
            "Mandatory",
            "ReadOnly and Mandatory",
            "ReadOnly",
            "Hidden",
            "Unique"});
            this.dataGridViewComboBoxColumn2.Name = "dataGridViewComboBoxColumn2";
            this.dataGridViewComboBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewComboBoxColumn2.Width = 150;
            // 
            // lbl_attachments
            // 
            this.lbl_attachments.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_attachments.AutoSize = true;
            this.lbl_attachments.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_attachments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_attachments.Location = new System.Drawing.Point(8, 354);
            this.lbl_attachments.Name = "lbl_attachments";
            this.lbl_attachments.Size = new System.Drawing.Size(79, 15);
            this.lbl_attachments.TabIndex = 79;
            this.lbl_attachments.Text = "Attachments";
            // 
            // dgv_custom
            // 
            this.dgv_custom.AllowUserToAddRows = false;
            this.dgv_custom.AllowUserToDeleteRows = false;
            this.dgv_custom.AllowUserToResizeColumns = false;
            this.dgv_custom.AllowUserToResizeRows = false;
            this.dgv_custom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgv_custom.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.dgv_custom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_custom.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_custom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgv_custom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_custom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNo,
            this.Field,
            this.FieldName,
            this.FieldType,
            this.FieldView});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_custom.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgv_custom.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_custom.EnableHeadersVisualStyles = false;
            this.dgv_custom.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_custom.Location = new System.Drawing.Point(11, 98);
            this.dgv_custom.MultiSelect = false;
            this.dgv_custom.Name = "dgv_custom";
            this.dgv_custom.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_custom.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgv_custom.RowHeadersVisible = false;
            this.dgv_custom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_custom.Size = new System.Drawing.Size(465, 242);
            this.dgv_custom.TabIndex = 75;
            this.dgv_custom.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_custom_CellEndEdit);
            // 
            // SNo
            // 
            this.SNo.HeaderText = "SNo";
            this.SNo.Name = "SNo";
            this.SNo.ReadOnly = true;
            this.SNo.Width = 40;
            // 
            // Field
            // 
            this.Field.HeaderText = "Field";
            this.Field.MaxInputLength = 49;
            this.Field.Name = "Field";
            this.Field.ReadOnly = true;
            this.Field.Visible = false;
            // 
            // FieldName
            // 
            this.FieldName.HeaderText = "Field Name";
            this.FieldName.MaxInputLength = 20;
            this.FieldName.Name = "FieldName";
            this.FieldName.Width = 150;
            // 
            // FieldType
            // 
            this.FieldType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.FieldType.HeaderText = "Field Type";
            this.FieldType.Items.AddRange(new object[] {
            "Text",
            "Multiline Text",
            "Number",
            "Decimal",
            "Combobox",
            "Date",
            "Masked Date",
            "Image",
            "File",
            "Acc Master",
            "Prod Master",
            "CC Master"});
            this.FieldType.Name = "FieldType";
            this.FieldType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.FieldType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // FieldView
            // 
            this.FieldView.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.FieldView.HeaderText = "Field View";
            this.FieldView.Items.AddRange(new object[] {
            "Normal",
            "Mandatory",
            "ReadOnly and Mandatory",
            "ReadOnly",
            "Hidden",
            "Unique"});
            this.FieldView.Name = "FieldView";
            this.FieldView.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.FieldView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.FieldView.Width = 150;
            // 
            // lbl_customfield
            // 
            this.lbl_customfield.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_customfield.AutoSize = true;
            this.lbl_customfield.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customfield.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_customfield.Location = new System.Drawing.Point(8, 71);
            this.lbl_customfield.Name = "lbl_customfield";
            this.lbl_customfield.Size = new System.Drawing.Size(174, 15);
            this.lbl_customfield.TabIndex = 74;
            this.lbl_customfield.Text = "Additional Field Customization";
            // 
            // chk_ebable
            // 
            this.chk_ebable.AutoSize = true;
            this.chk_ebable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_ebable.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_ebable.FlatAppearance.BorderSize = 2;
            this.chk_ebable.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_ebable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_ebable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_ebable.ForeColor = System.Drawing.Color.White;
            this.chk_ebable.Location = new System.Drawing.Point(441, 21);
            this.chk_ebable.Name = "chk_ebable";
            this.chk_ebable.Size = new System.Drawing.Size(58, 19);
            this.chk_ebable.TabIndex = 73;
            this.chk_ebable.TabStop = false;
            this.chk_ebable.Text = "Enable";
            this.chk_ebable.UseVisualStyleBackColor = false;
            this.chk_ebable.CheckedChanged += new System.EventHandler(this.chk_ebable_CheckedChanged);
            // 
            // txt_title
            // 
            this.txt_title.Enabled = false;
            this.txt_title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_title.Location = new System.Drawing.Point(137, 17);
            this.txt_title.MaxLength = 60;
            this.txt_title.Name = "txt_title";
            this.txt_title.Size = new System.Drawing.Size(277, 23);
            this.txt_title.TabIndex = 37;
            // 
            // lbl_title
            // 
            this.lbl_title.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_title.AutoSize = true;
            this.lbl_title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_title.Location = new System.Drawing.Point(8, 20);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(99, 15);
            this.lbl_title.TabIndex = 36;
            this.lbl_title.Text = "Transaction Title";
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1028, 550);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this.btn_update;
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
            // frm_transactionmastersettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1036, 620);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_transactionmastersettings";
            this.Text = "frm_transactionmastersettings";
            this.Load += new System.EventHandler(this.frm_transactionmastersettings_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_center.ResumeLayout(false);
            this.tab_control_transactionmastersettings.ResumeLayout(false);
            this.tab_account.ResumeLayout(false);
            this.tab_account.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_attachments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_custom)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.TabControl tab_control_transactionmastersettings;
        private System.Windows.Forms.TabPage tab_account;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.TextBox txt_title;
        private System.Windows.Forms.CheckBox chk_ebable;
        private System.Windows.Forms.Label lbl_customfield;
        private System.Windows.Forms.DataGridView dgv_custom;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Field;
        private System.Windows.Forms.DataGridViewTextBoxColumn FieldName;
        private System.Windows.Forms.DataGridViewComboBoxColumn FieldType;
        private System.Windows.Forms.DataGridViewComboBoxColumn FieldView;
        private System.Windows.Forms.Label lbl_attachments;
        private System.Windows.Forms.DataGridView dgv_attachments;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn2;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
    }
}