namespace Manishee
{
    partial class frm_Vendorbilwiseageingsummary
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Vendorbilwiseageingsummary));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.lbl_customerageingsumary = new System.Windows.Forms.Label();
            this.btn_print = new System.Windows.Forms.Button();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.btn_start = new System.Windows.Forms.Button();
            this.btn_End = new System.Windows.Forms.Button();
            this.btn_prevs = new System.Windows.Forms.Button();
            this.btn_Next = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.btn_submit = new System.Windows.Forms.Button();
            this.dt_todate = new System.Windows.Forms.DateTimePicker();
            this.lbl_todte = new System.Windows.Forms.Label();
            this.cmb_costcenter = new System.Windows.Forms.ComboBox();
            this.lbl_costcenter = new System.Windows.Forms.Label();
            this.cmb_customer = new System.Windows.Forms.ComboBox();
            this.lbl_customername = new System.Windows.Forms.Label();
            this.dt_frmdt = new System.Windows.Forms.DateTimePicker();
            this.lbl_fromdte = new System.Windows.Forms.Label();
            this.cmb_dtformat = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgv_custmageingsummary = new System.Windows.Forms.DataGridView();
            this.pictureBoxLoading = new System.Windows.Forms.PictureBox();
            this.pnl_top.SuspendLayout();
            this.pnl_buttom.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_custmageingsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoading)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.lbl_customerageingsumary);
            this.pnl_top.Controls.Add(this.btn_print);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1712, 50);
            this.pnl_top.TabIndex = 5;
            // 
            // lbl_customerageingsumary
            // 
            this.lbl_customerageingsumary.AutoSize = true;
            this.lbl_customerageingsumary.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customerageingsumary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_customerageingsumary.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_customerageingsumary.Location = new System.Drawing.Point(536, 5);
            this.lbl_customerageingsumary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_customerageingsumary.Name = "lbl_customerageingsumary";
            this.lbl_customerageingsumary.Size = new System.Drawing.Size(363, 40);
            this.lbl_customerageingsumary.TabIndex = 26;
            this.lbl_customerageingsumary.Text = "Vendor Ageing Summary";
            // 
            // btn_print
            // 
            this.btn_print.BackColor = System.Drawing.Color.White;
            this.btn_print.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_print.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_print.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_print.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_print.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_print.Location = new System.Drawing.Point(1505, 9);
            this.btn_print.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_print.Name = "btn_print";
            this.btn_print.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_print.Size = new System.Drawing.Size(191, 34);
            this.btn_print.TabIndex = 22;
            this.btn_print.Text = "&Export To Excel";
            this.btn_print.UseVisualStyleBackColor = false;
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Controls.Add(this.btn_start);
            this.pnl_buttom.Controls.Add(this.btn_End);
            this.pnl_buttom.Controls.Add(this.btn_prevs);
            this.pnl_buttom.Controls.Add(this.btn_Next);
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 750);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1712, 64);
            this.pnl_buttom.TabIndex = 46;
            // 
            // btn_start
            // 
            this.btn_start.BackColor = System.Drawing.Color.White;
            this.btn_start.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_start.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_start.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_start.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_start.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_start.Location = new System.Drawing.Point(471, 14);
            this.btn_start.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_start.Name = "btn_start";
            this.btn_start.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_start.Size = new System.Drawing.Size(117, 36);
            this.btn_start.TabIndex = 158;
            this.btn_start.TabStop = false;
            this.btn_start.Text = "S&tart";
            this.btn_start.UseVisualStyleBackColor = false;
            this.btn_start.Click += new System.EventHandler(this.btn_srt_Click);
            // 
            // btn_End
            // 
            this.btn_End.BackColor = System.Drawing.Color.White;
            this.btn_End.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_End.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_End.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_End.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_End.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_End.Location = new System.Drawing.Point(900, 15);
            this.btn_End.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_End.Name = "btn_End";
            this.btn_End.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_End.Size = new System.Drawing.Size(117, 36);
            this.btn_End.TabIndex = 159;
            this.btn_End.TabStop = false;
            this.btn_End.Text = "En&d";
            this.btn_End.UseVisualStyleBackColor = false;
            this.btn_End.Click += new System.EventHandler(this.btn_end_Click);
            // 
            // btn_prevs
            // 
            this.btn_prevs.BackColor = System.Drawing.Color.White;
            this.btn_prevs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_prevs.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_prevs.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_prevs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_prevs.Image = global::Manishee.Properties.Resources.ManisheePrev;
            this.btn_prevs.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_prevs.Location = new System.Drawing.Point(619, 15);
            this.btn_prevs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_prevs.Name = "btn_prevs";
            this.btn_prevs.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_prevs.Size = new System.Drawing.Size(113, 36);
            this.btn_prevs.TabIndex = 156;
            this.btn_prevs.TabStop = false;
            this.btn_prevs.Text = "      &Prev";
            this.btn_prevs.UseVisualStyleBackColor = false;
            this.btn_prevs.Click += new System.EventHandler(this.btn_prev_Click);
            // 
            // btn_Next
            // 
            this.btn_Next.BackColor = System.Drawing.Color.White;
            this.btn_Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_Next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_Next.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Next.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Next.Image = global::Manishee.Properties.Resources.ManisheeNext;
            this.btn_Next.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Next.Location = new System.Drawing.Point(756, 15);
            this.btn_Next.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_Next.Name = "btn_Next";
            this.btn_Next.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_Next.Size = new System.Drawing.Size(113, 36);
            this.btn_Next.TabIndex = 157;
            this.btn_Next.TabStop = false;
            this.btn_Next.Text = "      &Next";
            this.btn_Next.UseVisualStyleBackColor = false;
            this.btn_Next.Click += new System.EventHandler(this.btn_next_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.panel2.Controls.Add(this.pictureBoxLoading);
            this.panel2.Controls.Add(this.dgv);
            this.panel2.Controls.Add(this.btn_submit);
            this.panel2.Controls.Add(this.dt_todate);
            this.panel2.Controls.Add(this.lbl_todte);
            this.panel2.Controls.Add(this.cmb_costcenter);
            this.panel2.Controls.Add(this.lbl_costcenter);
            this.panel2.Controls.Add(this.cmb_customer);
            this.panel2.Controls.Add(this.lbl_customername);
            this.panel2.Controls.Add(this.dt_frmdt);
            this.panel2.Controls.Add(this.lbl_fromdte);
            this.panel2.Controls.Add(this.cmb_dtformat);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1341, 50);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(371, 700);
            this.panel2.TabIndex = 156;
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(109, 421);
            this.dgv.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.Size = new System.Drawing.Size(172, 52);
            this.dgv.TabIndex = 162;
            this.dgv.Visible = false;
            // 
            // btn_submit
            // 
            this.btn_submit.BackColor = System.Drawing.Color.White;
            this.btn_submit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_submit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_submit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_submit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_submit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_submit.Location = new System.Drawing.Point(145, 281);
            this.btn_submit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_submit.Name = "btn_submit";
            this.btn_submit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_submit.Size = new System.Drawing.Size(136, 28);
            this.btn_submit.TabIndex = 161;
            this.btn_submit.TabStop = false;
            this.btn_submit.Text = "&Submit";
            this.btn_submit.UseVisualStyleBackColor = false;
            this.btn_submit.Click += new System.EventHandler(this.btn_submit_Click_2);
            // 
            // dt_todate
            // 
            this.dt_todate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CustomFormat = "dd/MM/yyyy";
            this.dt_todate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_todate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_todate.Location = new System.Drawing.Point(219, 98);
            this.dt_todate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dt_todate.Name = "dt_todate";
            this.dt_todate.Size = new System.Drawing.Size(135, 29);
            this.dt_todate.TabIndex = 147;
            this.dt_todate.Leave += new System.EventHandler(this.dt_todate_Leave_2);
            // 
            // lbl_todte
            // 
            this.lbl_todte.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_todte.AutoSize = true;
            this.lbl_todte.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_todte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_todte.Location = new System.Drawing.Point(215, 77);
            this.lbl_todte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_todte.Name = "lbl_todte";
            this.lbl_todte.Size = new System.Drawing.Size(63, 20);
            this.lbl_todte.TabIndex = 146;
            this.lbl_todte.Text = "To Date";
            // 
            // cmb_costcenter
            // 
            this.cmb_costcenter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_costcenter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_costcenter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_costcenter.FormattingEnabled = true;
            this.cmb_costcenter.Location = new System.Drawing.Point(52, 234);
            this.cmb_costcenter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_costcenter.Name = "cmb_costcenter";
            this.cmb_costcenter.Size = new System.Drawing.Size(301, 28);
            this.cmb_costcenter.TabIndex = 145;
            this.cmb_costcenter.SelectedIndexChanged += new System.EventHandler(this.cmb_costcenter_SelectedIndexChanged_3);
            // 
            // lbl_costcenter
            // 
            this.lbl_costcenter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_costcenter.AutoSize = true;
            this.lbl_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_costcenter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_costcenter.Location = new System.Drawing.Point(48, 213);
            this.lbl_costcenter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_costcenter.Name = "lbl_costcenter";
            this.lbl_costcenter.Size = new System.Drawing.Size(130, 20);
            this.lbl_costcenter.TabIndex = 144;
            this.lbl_costcenter.Text = "Costcenter Name";
            // 
            // cmb_customer
            // 
            this.cmb_customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_customer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_customer.FormattingEnabled = true;
            this.cmb_customer.Location = new System.Drawing.Point(52, 169);
            this.cmb_customer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_customer.Name = "cmb_customer";
            this.cmb_customer.Size = new System.Drawing.Size(301, 28);
            this.cmb_customer.TabIndex = 143;
            this.cmb_customer.SelectedIndexChanged += new System.EventHandler(this.cmb_customer_SelectedIndexChanged_3);
            // 
            // lbl_customername
            // 
            this.lbl_customername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_customername.AutoSize = true;
            this.lbl_customername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_customername.Location = new System.Drawing.Point(48, 147);
            this.lbl_customername.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_customername.Name = "lbl_customername";
            this.lbl_customername.Size = new System.Drawing.Size(123, 20);
            this.lbl_customername.TabIndex = 142;
            this.lbl_customername.Text = "Customer Name";
            // 
            // dt_frmdt
            // 
            this.dt_frmdt.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_frmdt.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_frmdt.CustomFormat = "dd/MM/yyyy";
            this.dt_frmdt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_frmdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_frmdt.Location = new System.Drawing.Point(52, 98);
            this.dt_frmdt.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dt_frmdt.Name = "dt_frmdt";
            this.dt_frmdt.Size = new System.Drawing.Size(137, 29);
            this.dt_frmdt.TabIndex = 141;
            // 
            // lbl_fromdte
            // 
            this.lbl_fromdte.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_fromdte.AutoSize = true;
            this.lbl_fromdte.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fromdte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_fromdte.Location = new System.Drawing.Point(51, 77);
            this.lbl_fromdte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_fromdte.Name = "lbl_fromdte";
            this.lbl_fromdte.Size = new System.Drawing.Size(83, 20);
            this.lbl_fromdte.TabIndex = 140;
            this.lbl_fromdte.Text = "From Date";
            // 
            // cmb_dtformat
            // 
            this.cmb_dtformat.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_dtformat.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_dtformat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_dtformat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_dtformat.FormattingEnabled = true;
            this.cmb_dtformat.Items.AddRange(new object[] {
            "Date range",
            "As on date ",
            "Current month",
            "Previous month",
            "Current week",
            "Previous week",
            "Today",
            "Current year",
            "Previous year",
            "Current Financial Year",
            "Previous Financial Year",
            "Yesterday",
            "Current Quarter",
            "Previous Quarter"});
            this.cmb_dtformat.Location = new System.Drawing.Point(52, 30);
            this.cmb_dtformat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_dtformat.Name = "cmb_dtformat";
            this.cmb_dtformat.Size = new System.Drawing.Size(301, 28);
            this.cmb_dtformat.TabIndex = 139;
            this.cmb_dtformat.SelectedIndexChanged += new System.EventHandler(this.cmb_dtformat_SelectedIndexChanged_2);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.panel1.Controls.Add(this.dgv_custmageingsummary);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 50);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1341, 700);
            this.panel1.TabIndex = 157;
            // 
            // dgv_custmageingsummary
            // 
            this.dgv_custmageingsummary.AllowUserToAddRows = false;
            this.dgv_custmageingsummary.AllowUserToResizeColumns = false;
            this.dgv_custmageingsummary.AllowUserToResizeRows = false;
            this.dgv_custmageingsummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgv_custmageingsummary.BackgroundColor = System.Drawing.Color.White;
            this.dgv_custmageingsummary.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_custmageingsummary.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = "0.00";
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_custmageingsummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_custmageingsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_custmageingsummary.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_custmageingsummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_custmageingsummary.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_custmageingsummary.EnableHeadersVisualStyles = false;
            this.dgv_custmageingsummary.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_custmageingsummary.Location = new System.Drawing.Point(0, 0);
            this.dgv_custmageingsummary.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgv_custmageingsummary.MultiSelect = false;
            this.dgv_custmageingsummary.Name = "dgv_custmageingsummary";
            this.dgv_custmageingsummary.ReadOnly = true;
            this.dgv_custmageingsummary.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_custmageingsummary.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_custmageingsummary.RowHeadersVisible = false;
            this.dgv_custmageingsummary.RowHeadersWidth = 51;
            this.dgv_custmageingsummary.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_custmageingsummary.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_custmageingsummary.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_custmageingsummary.Size = new System.Drawing.Size(1341, 700);
            this.dgv_custmageingsummary.TabIndex = 157;
            this.dgv_custmageingsummary.TabStop = false;
            this.dgv_custmageingsummary.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_custmageingsummary_CellMouseClick);
            // 
            // pictureBoxLoading
            // 
            this.pictureBoxLoading.Image = global::Manishee.Properties.Resources._4;
            this.pictureBoxLoading.Location = new System.Drawing.Point(164, 332);
            this.pictureBoxLoading.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxLoading.Name = "pictureBoxLoading";
            this.pictureBoxLoading.Size = new System.Drawing.Size(105, 53);
            this.pictureBoxLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLoading.TabIndex = 163;
            this.pictureBoxLoading.TabStop = false;
            this.pictureBoxLoading.Visible = false;
            // 
            // frm_Vendorbilwiseageingsummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1712, 814);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frm_Vendorbilwiseageingsummary";
            this.Text = "Vendor Ageing Summary";
            this.Load += new System.EventHandler(this.frm_Vendorbilwiseageingsummary_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_buttom.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_custmageingsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoading)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label lbl_customerageingsumary;
        private System.Windows.Forms.Button btn_print;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Button btn_start;
        private System.Windows.Forms.Button btn_End;
        private System.Windows.Forms.Button btn_prevs;
        private System.Windows.Forms.Button btn_Next;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button btn_submit;
        private System.Windows.Forms.DateTimePicker dt_todate;
        private System.Windows.Forms.Label lbl_todte;
        private System.Windows.Forms.ComboBox cmb_costcenter;
        private System.Windows.Forms.Label lbl_costcenter;
        private System.Windows.Forms.ComboBox cmb_customer;
        private System.Windows.Forms.Label lbl_customername;
        private System.Windows.Forms.DateTimePicker dt_frmdt;
        private System.Windows.Forms.Label lbl_fromdte;
        private System.Windows.Forms.ComboBox cmb_dtformat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgv_custmageingsummary;
        private System.Windows.Forms.PictureBox pictureBoxLoading;
    }
}