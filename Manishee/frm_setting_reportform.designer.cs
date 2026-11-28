namespace Manishee
{
    partial class frm_setting_reportform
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
            this.btn_down = new System.Windows.Forms.Button();
            this.btn_up = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.lbl_setting_reports = new System.Windows.Forms.Label();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_control_setting = new System.Windows.Forms.TabControl();
            this.tab_main = new System.Windows.Forms.TabPage();
            this.dgv_setting = new System.Windows.Forms.DataGridView();
            this.freportid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.freportcolumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.faggregate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fconvertion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fquery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fdecimal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fwidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.findex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ftotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fvisible = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.falies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fflg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fcolquery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fcol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fcol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fcolumntype = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Aggregate = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Visible = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColumType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.datatype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.pnl_setting2 = new System.Windows.Forms.Panel();
            this.txt_fid = new System.Windows.Forms.TextBox();
            this.txt_orderby = new System.Windows.Forms.TextBox();
            this.lbl_orderby = new System.Windows.Forms.Label();
            this.txt_groupby = new System.Windows.Forms.TextBox();
            this.lbl_groupby = new System.Windows.Forms.Label();
            this.txt_where = new System.Windows.Forms.TextBox();
            this.lbl_where = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_control_setting.SuspendLayout();
            this.tab_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_setting)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.pnl_setting2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.btn_down);
            this.pnl_top.Controls.Add(this.btn_up);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.lbl_setting_reports);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1487, 73);
            this.pnl_top.TabIndex = 0;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // btn_down
            // 
            this.btn_down.BackColor = System.Drawing.Color.White;
            this.btn_down.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_down.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_down.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_down.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_down.Image = global::Manishee.Properties.Resources.ManisheeNext;
            this.btn_down.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_down.Location = new System.Drawing.Point(1357, 14);
            this.btn_down.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_down.Name = "btn_down";
            this.btn_down.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_down.Size = new System.Drawing.Size(45, 36);
            this.btn_down.TabIndex = 91;
            this.btn_down.TabStop = false;
            this.btn_down.UseVisualStyleBackColor = false;
            this.btn_down.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_up
            // 
            this.btn_up.BackColor = System.Drawing.Color.White;
            this.btn_up.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_up.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_up.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_up.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_up.Image = global::Manishee.Properties.Resources.ManisheePrev;
            this.btn_up.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_up.Location = new System.Drawing.Point(1281, 14);
            this.btn_up.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_up.Name = "btn_up";
            this.btn_up.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_up.Size = new System.Drawing.Size(48, 36);
            this.btn_up.TabIndex = 90;
            this.btn_up.TabStop = false;
            this.btn_up.Text = "   ";
            this.btn_up.UseVisualStyleBackColor = false;
            this.btn_up.Click += new System.EventHandler(this.btn_up_Click);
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
            this.btn_close.Location = new System.Drawing.Point(1051, 15);
            this.btn_close.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 7, 0);
            this.btn_close.Size = new System.Drawing.Size(113, 36);
            this.btn_close.TabIndex = 89;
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
            this.btn_save.Location = new System.Drawing.Point(900, 16);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_save.Size = new System.Drawing.Size(113, 36);
            this.btn_save.TabIndex = 86;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // lbl_setting_reports
            // 
            this.lbl_setting_reports.AutoSize = true;
            this.lbl_setting_reports.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_setting_reports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_setting_reports.Location = new System.Drawing.Point(48, 27);
            this.lbl_setting_reports.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_setting_reports.Name = "lbl_setting_reports";
            this.lbl_setting_reports.Size = new System.Drawing.Size(160, 28);
            this.lbl_setting_reports.TabIndex = 0;
            this.lbl_setting_reports.Text = "Setting Reports";
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 711);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1487, 89);
            this.pnl_buttom.TabIndex = 1;
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_center.Controls.Add(this.tab_control_setting);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 73);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1487, 638);
            this.pnl_center.TabIndex = 2;
            // 
            // tab_control_setting
            // 
            this.tab_control_setting.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_control_setting.Controls.Add(this.tab_main);
            this.tab_control_setting.Controls.Add(this.tabPage1);
            this.tab_control_setting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_control_setting.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tab_control_setting.Location = new System.Drawing.Point(0, 0);
            this.tab_control_setting.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tab_control_setting.Name = "tab_control_setting";
            this.tab_control_setting.SelectedIndex = 0;
            this.tab_control_setting.Size = new System.Drawing.Size(1487, 638);
            this.tab_control_setting.TabIndex = 0;
            this.tab_control_setting.SelectedIndexChanged += new System.EventHandler(this.tab_control_setting_SelectedIndexChanged);
            // 
            // tab_main
            // 
            this.tab_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_main.Controls.Add(this.dgv_setting);
            this.tab_main.Location = new System.Drawing.Point(4, 4);
            this.tab_main.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tab_main.Name = "tab_main";
            this.tab_main.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tab_main.Size = new System.Drawing.Size(1479, 605);
            this.tab_main.TabIndex = 0;
            this.tab_main.Text = "Setting";
            // 
            // dgv_setting
            // 
            this.dgv_setting.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.dgv_setting.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_setting.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_setting.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_setting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_setting.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.freportid,
            this.freportcolumn,
            this.faggregate,
            this.fconvertion,
            this.fquery,
            this.fdecimal,
            this.fwidth,
            this.findex,
            this.ftotal,
            this.fvisible,
            this.falies,
            this.fflg,
            this.fcolquery,
            this.fcol1,
            this.fcol2,
            this.fcolumntype,
            this.Aggregate,
            this.Total,
            this.Visible,
            this.ColumType,
            this.datatype});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_setting.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_setting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_setting.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_setting.EnableHeadersVisualStyles = false;
            this.dgv_setting.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_setting.Location = new System.Drawing.Point(4, 4);
            this.dgv_setting.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgv_setting.MultiSelect = false;
            this.dgv_setting.Name = "dgv_setting";
            this.dgv_setting.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_setting.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_setting.RowHeadersVisible = false;
            this.dgv_setting.RowHeadersWidth = 51;
            this.dgv_setting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_setting.Size = new System.Drawing.Size(1471, 597);
            this.dgv_setting.TabIndex = 76;
            this.dgv_setting.EditModeChanged += new System.EventHandler(this.dgv_setting_EditModeChanged);
            this.dgv_setting.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_setting_CellClick);
            this.dgv_setting.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_setting_CellContentClick);
            this.dgv_setting.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_setting_CellClick);
            this.dgv_setting.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_setting_CellLeave);
            this.dgv_setting.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_setting_CellMouseClick);
            this.dgv_setting.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_setting_CellMouseClick);
            this.dgv_setting.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_setting_CellMouseUp);
            this.dgv_setting.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgv_setting_CellValidating);
            this.dgv_setting.ColumnAdded += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dgv_setting_ColumnAdded);
            this.dgv_setting.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgv_setting_DataBindingComplete);
            this.dgv_setting.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_setting_DataError);
            this.dgv_setting.Click += new System.EventHandler(this.dgv_setting_Click);
            this.dgv_setting.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.dgv_setting_ControlAdded);
            this.dgv_setting.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dgv_setting_MouseClick);
            // 
            // freportid
            // 
            this.freportid.HeaderText = "Reportid";
            this.freportid.MinimumWidth = 6;
            this.freportid.Name = "freportid";
            this.freportid.Width = 125;
            // 
            // freportcolumn
            // 
            this.freportcolumn.HeaderText = "freportcolumn";
            this.freportcolumn.MinimumWidth = 6;
            this.freportcolumn.Name = "freportcolumn";
            this.freportcolumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.freportcolumn.Width = 280;
            // 
            // faggregate
            // 
            this.faggregate.HeaderText = "faggregate";
            this.faggregate.MinimumWidth = 6;
            this.faggregate.Name = "faggregate";
            this.faggregate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.faggregate.Width = 125;
            // 
            // fconvertion
            // 
            this.fconvertion.HeaderText = "fconvertion";
            this.fconvertion.MinimumWidth = 6;
            this.fconvertion.Name = "fconvertion";
            this.fconvertion.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fconvertion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.fconvertion.Width = 125;
            // 
            // fquery
            // 
            this.fquery.HeaderText = "Query";
            this.fquery.MinimumWidth = 6;
            this.fquery.Name = "fquery";
            this.fquery.Width = 300;
            // 
            // fdecimal
            // 
            this.fdecimal.HeaderText = "Decimal";
            this.fdecimal.MinimumWidth = 6;
            this.fdecimal.Name = "fdecimal";
            this.fdecimal.Width = 125;
            // 
            // fwidth
            // 
            this.fwidth.HeaderText = "Width";
            this.fwidth.MinimumWidth = 6;
            this.fwidth.Name = "fwidth";
            this.fwidth.Width = 125;
            // 
            // findex
            // 
            this.findex.HeaderText = "Index";
            this.findex.MinimumWidth = 6;
            this.findex.Name = "findex";
            this.findex.Width = 125;
            // 
            // ftotal
            // 
            this.ftotal.HeaderText = "ftotal";
            this.ftotal.MinimumWidth = 6;
            this.ftotal.Name = "ftotal";
            this.ftotal.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ftotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ftotal.Width = 125;
            // 
            // fvisible
            // 
            this.fvisible.HeaderText = "fvisible";
            this.fvisible.MinimumWidth = 6;
            this.fvisible.Name = "fvisible";
            this.fvisible.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fvisible.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.fvisible.Width = 125;
            // 
            // falies
            // 
            this.falies.HeaderText = "Alias";
            this.falies.MinimumWidth = 6;
            this.falies.Name = "falies";
            this.falies.Width = 300;
            // 
            // fflg
            // 
            this.fflg.HeaderText = "Flag";
            this.fflg.MinimumWidth = 6;
            this.fflg.Name = "fflg";
            this.fflg.Width = 125;
            // 
            // fcolquery
            // 
            this.fcolquery.HeaderText = "fcolquery";
            this.fcolquery.MinimumWidth = 6;
            this.fcolquery.Name = "fcolquery";
            this.fcolquery.Width = 125;
            // 
            // fcol1
            // 
            this.fcol1.HeaderText = "fcol1";
            this.fcol1.MinimumWidth = 6;
            this.fcol1.Name = "fcol1";
            this.fcol1.Width = 125;
            // 
            // fcol2
            // 
            this.fcol2.HeaderText = "fcol2";
            this.fcol2.MinimumWidth = 6;
            this.fcol2.Name = "fcol2";
            this.fcol2.Width = 125;
            // 
            // fcolumntype
            // 
            this.fcolumntype.HeaderText = "Colum Name";
            this.fcolumntype.MinimumWidth = 6;
            this.fcolumntype.Name = "fcolumntype";
            this.fcolumntype.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.fcolumntype.Width = 125;
            // 
            // Aggregate
            // 
            this.Aggregate.HeaderText = "Aggregate";
            this.Aggregate.MinimumWidth = 6;
            this.Aggregate.Name = "Aggregate";
            this.Aggregate.Width = 125;
            // 
            // Total
            // 
            this.Total.HeaderText = "Total";
            this.Total.MinimumWidth = 6;
            this.Total.Name = "Total";
            this.Total.Width = 125;
            // 
            // Visible
            // 
            this.Visible.HeaderText = "Visible";
            this.Visible.MinimumWidth = 6;
            this.Visible.Name = "Visible";
            this.Visible.Width = 125;
            // 
            // ColumType
            // 
            this.ColumType.HeaderText = "ColumType";
            this.ColumType.MinimumWidth = 6;
            this.ColumType.Name = "ColumType";
            this.ColumType.Width = 125;
            // 
            // datatype
            // 
            this.datatype.HeaderText = "datatype";
            this.datatype.MinimumWidth = 6;
            this.datatype.Name = "datatype";
            this.datatype.Width = 125;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.tabPage1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tabPage1.Controls.Add(this.pnl_setting2);
            this.tabPage1.Location = new System.Drawing.Point(4, 4);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1479, 606);
            this.tabPage1.TabIndex = 1;
            this.tabPage1.Text = "Setting2";
            // 
            // pnl_setting2
            // 
            this.pnl_setting2.Controls.Add(this.txt_fid);
            this.pnl_setting2.Controls.Add(this.txt_orderby);
            this.pnl_setting2.Controls.Add(this.lbl_orderby);
            this.pnl_setting2.Controls.Add(this.txt_groupby);
            this.pnl_setting2.Controls.Add(this.lbl_groupby);
            this.pnl_setting2.Controls.Add(this.txt_where);
            this.pnl_setting2.Controls.Add(this.lbl_where);
            this.pnl_setting2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_setting2.Location = new System.Drawing.Point(0, 0);
            this.pnl_setting2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_setting2.Name = "pnl_setting2";
            this.pnl_setting2.Size = new System.Drawing.Size(1479, 606);
            this.pnl_setting2.TabIndex = 0;
            // 
            // txt_fid
            // 
            this.txt_fid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fid.Location = new System.Drawing.Point(9, 4);
            this.txt_fid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_fid.MaxLength = 100;
            this.txt_fid.Name = "txt_fid";
            this.txt_fid.Size = new System.Drawing.Size(48, 27);
            this.txt_fid.TabIndex = 125;
            this.txt_fid.Visible = false;
            // 
            // txt_orderby
            // 
            this.txt_orderby.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_orderby.Location = new System.Drawing.Point(169, 180);
            this.txt_orderby.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_orderby.MaxLength = 100;
            this.txt_orderby.Name = "txt_orderby";
            this.txt_orderby.Size = new System.Drawing.Size(365, 27);
            this.txt_orderby.TabIndex = 124;
            // 
            // lbl_orderby
            // 
            this.lbl_orderby.AutoSize = true;
            this.lbl_orderby.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_orderby.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_orderby.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_orderby.Location = new System.Drawing.Point(44, 178);
            this.lbl_orderby.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_orderby.Name = "lbl_orderby";
            this.lbl_orderby.Size = new System.Drawing.Size(91, 25);
            this.lbl_orderby.TabIndex = 123;
            this.lbl_orderby.Text = "Order by";
            // 
            // txt_groupby
            // 
            this.txt_groupby.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_groupby.Location = new System.Drawing.Point(169, 100);
            this.txt_groupby.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_groupby.MaxLength = 100;
            this.txt_groupby.Name = "txt_groupby";
            this.txt_groupby.Size = new System.Drawing.Size(365, 27);
            this.txt_groupby.TabIndex = 122;
            // 
            // lbl_groupby
            // 
            this.lbl_groupby.AutoSize = true;
            this.lbl_groupby.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_groupby.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_groupby.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_groupby.Location = new System.Drawing.Point(44, 98);
            this.lbl_groupby.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_groupby.Name = "lbl_groupby";
            this.lbl_groupby.Size = new System.Drawing.Size(97, 25);
            this.lbl_groupby.TabIndex = 121;
            this.lbl_groupby.Text = "Group by";
            // 
            // txt_where
            // 
            this.txt_where.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_where.Location = new System.Drawing.Point(169, 26);
            this.txt_where.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_where.MaxLength = 100;
            this.txt_where.Name = "txt_where";
            this.txt_where.Size = new System.Drawing.Size(365, 27);
            this.txt_where.TabIndex = 120;
            // 
            // lbl_where
            // 
            this.lbl_where.AutoSize = true;
            this.lbl_where.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_where.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_where.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_where.Location = new System.Drawing.Point(44, 25);
            this.lbl_where.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_where.Name = "lbl_where";
            this.lbl_where.Size = new System.Drawing.Size(70, 25);
            this.lbl_where.TabIndex = 119;
            this.lbl_where.Text = "Where";
            // 
            // frm_setting_reportform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1487, 800);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frm_setting_reportform";
            this.Text = "frm_setting_reportform";
            this.Load += new System.EventHandler(this.frm_setting_reportform_Load);
            this.Shown += new System.EventHandler(this.frm_setting_reportform_Shown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.frm_setting_reportform_MouseClick);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.tab_control_setting.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_setting)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.pnl_setting2.ResumeLayout(false);
            this.pnl_setting2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label lbl_setting_reports;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.TabControl tab_control_setting;
        private System.Windows.Forms.TabPage tab_main;
        private System.Windows.Forms.DataGridView dgv_setting;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel pnl_setting2;
        private System.Windows.Forms.Label lbl_where;
        public System.Windows.Forms.TextBox txt_orderby;
        private System.Windows.Forms.Label lbl_orderby;
        public System.Windows.Forms.TextBox txt_groupby;
        private System.Windows.Forms.Label lbl_groupby;
        public System.Windows.Forms.TextBox txt_where;
        private System.Windows.Forms.Button btn_down;
        private System.Windows.Forms.Button btn_up;
        private System.Windows.Forms.DataGridViewTextBoxColumn freportid;
        private System.Windows.Forms.DataGridViewTextBoxColumn freportcolumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn faggregate;
        private System.Windows.Forms.DataGridViewTextBoxColumn fconvertion;
        private System.Windows.Forms.DataGridViewTextBoxColumn fquery;
        private System.Windows.Forms.DataGridViewTextBoxColumn fdecimal;
        private System.Windows.Forms.DataGridViewTextBoxColumn fwidth;
        private System.Windows.Forms.DataGridViewTextBoxColumn findex;
        private System.Windows.Forms.DataGridViewTextBoxColumn ftotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn fvisible;
        private System.Windows.Forms.DataGridViewTextBoxColumn falies;
        private System.Windows.Forms.DataGridViewTextBoxColumn fflg;
        private System.Windows.Forms.DataGridViewTextBoxColumn fcolquery;
        private System.Windows.Forms.DataGridViewTextBoxColumn fcol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn fcol2;
        private System.Windows.Forms.DataGridViewComboBoxColumn fcolumntype;
        private System.Windows.Forms.DataGridViewComboBoxColumn Aggregate;
        private System.Windows.Forms.DataGridViewComboBoxColumn Total;
        private System.Windows.Forms.DataGridViewComboBoxColumn Visible;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumType;
        private System.Windows.Forms.DataGridViewTextBoxColumn datatype;
        public System.Windows.Forms.TextBox txt_fid;
    }
}