namespace Manishee
{
    partial class frm_vendorbisswiseageing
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_vendorbisswiseageing));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.lbl_customerbill = new System.Windows.Forms.Label();
            this.btn_print = new System.Windows.Forms.Button();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.btn_srt = new System.Windows.Forms.Button();
            this.btn_end = new System.Windows.Forms.Button();
            this.btn_prev = new System.Windows.Forms.Button();
            this.btn_next = new System.Windows.Forms.Button();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.dgv_customerbillwise = new System.Windows.Forms.DataGridView();
            this.pnl_head = new System.Windows.Forms.Panel();
            this.pictureBoxLoading = new System.Windows.Forms.PictureBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.btn_sumbit = new System.Windows.Forms.Button();
            this.dt_todate = new System.Windows.Forms.DateTimePicker();
            this.lbl_todte = new System.Windows.Forms.Label();
            this.cmb_costcenter = new System.Windows.Forms.ComboBox();
            this.lbl_costcenter = new System.Windows.Forms.Label();
            this.cmb_customer = new System.Windows.Forms.ComboBox();
            this.lbl_customername = new System.Windows.Forms.Label();
            this.dt_frmdt = new System.Windows.Forms.DateTimePicker();
            this.lbl_fromdte = new System.Windows.Forms.Label();
            this.cmb_dtformat = new System.Windows.Forms.ComboBox();
            this.pnl_top.SuspendLayout();
            this.pnl_buttom.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customerbillwise)).BeginInit();
            this.pnl_head.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoading)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.lbl_customerbill);
            this.pnl_top.Controls.Add(this.btn_print);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1712, 50);
            this.pnl_top.TabIndex = 5;
            // 
            // lbl_customerbill
            // 
            this.lbl_customerbill.AutoSize = true;
            this.lbl_customerbill.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customerbill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_customerbill.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_customerbill.Location = new System.Drawing.Point(556, 9);
            this.lbl_customerbill.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_customerbill.Name = "lbl_customerbill";
            this.lbl_customerbill.Size = new System.Drawing.Size(333, 40);
            this.lbl_customerbill.TabIndex = 24;
            this.lbl_customerbill.Text = "Vendor Billwise Ageing";
            // 
            // btn_print
            // 
            this.btn_print.BackColor = System.Drawing.Color.White;
            this.btn_print.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_print.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_print.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_print.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_print.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_print.Location = new System.Drawing.Point(1472, 9);
            this.btn_print.Margin = new System.Windows.Forms.Padding(4);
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
            this.pnl_buttom.Controls.Add(this.btn_srt);
            this.pnl_buttom.Controls.Add(this.btn_end);
            this.pnl_buttom.Controls.Add(this.btn_prev);
            this.pnl_buttom.Controls.Add(this.btn_next);
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 750);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1712, 64);
            this.pnl_buttom.TabIndex = 46;
            // 
            // btn_srt
            // 
            this.btn_srt.BackColor = System.Drawing.Color.White;
            this.btn_srt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_srt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_srt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_srt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_srt.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_srt.Location = new System.Drawing.Point(327, 6);
            this.btn_srt.Margin = new System.Windows.Forms.Padding(4);
            this.btn_srt.Name = "btn_srt";
            this.btn_srt.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_srt.Size = new System.Drawing.Size(117, 36);
            this.btn_srt.TabIndex = 158;
            this.btn_srt.TabStop = false;
            this.btn_srt.Text = "S&tart";
            this.btn_srt.UseVisualStyleBackColor = false;
            this.btn_srt.Click += new System.EventHandler(this.btn_srt_Click);
            // 
            // btn_end
            // 
            this.btn_end.BackColor = System.Drawing.Color.White;
            this.btn_end.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_end.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_end.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_end.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_end.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_end.Location = new System.Drawing.Point(756, 7);
            this.btn_end.Margin = new System.Windows.Forms.Padding(4);
            this.btn_end.Name = "btn_end";
            this.btn_end.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_end.Size = new System.Drawing.Size(117, 36);
            this.btn_end.TabIndex = 159;
            this.btn_end.TabStop = false;
            this.btn_end.Text = "En&d";
            this.btn_end.UseVisualStyleBackColor = false;
            this.btn_end.Click += new System.EventHandler(this.btn_end_Click);
            // 
            // btn_prev
            // 
            this.btn_prev.BackColor = System.Drawing.Color.White;
            this.btn_prev.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_prev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_prev.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_prev.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_prev.Image = global::Manishee.Properties.Resources.ManisheePrev;
            this.btn_prev.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_prev.Location = new System.Drawing.Point(475, 7);
            this.btn_prev.Margin = new System.Windows.Forms.Padding(4);
            this.btn_prev.Name = "btn_prev";
            this.btn_prev.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_prev.Size = new System.Drawing.Size(113, 36);
            this.btn_prev.TabIndex = 156;
            this.btn_prev.TabStop = false;
            this.btn_prev.Text = "      &Prev";
            this.btn_prev.UseVisualStyleBackColor = false;
            this.btn_prev.Click += new System.EventHandler(this.btn_prev_Click);
            // 
            // btn_next
            // 
            this.btn_next.BackColor = System.Drawing.Color.White;
            this.btn_next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_next.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_next.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_next.Image = global::Manishee.Properties.Resources.ManisheeNext;
            this.btn_next.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_next.Location = new System.Drawing.Point(612, 7);
            this.btn_next.Margin = new System.Windows.Forms.Padding(4);
            this.btn_next.Name = "btn_next";
            this.btn_next.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_next.Size = new System.Drawing.Size(113, 36);
            this.btn_next.TabIndex = 157;
            this.btn_next.TabStop = false;
            this.btn_next.Text = "      &Next";
            this.btn_next.UseVisualStyleBackColor = false;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.dgv_customerbillwise);
            this.pnl_body.Controls.Add(this.pnl_head);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 50);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1712, 700);
            this.pnl_body.TabIndex = 47;
            // 
            // dgv_customerbillwise
            // 
            this.dgv_customerbillwise.AllowUserToAddRows = false;
            this.dgv_customerbillwise.AllowUserToResizeColumns = false;
            this.dgv_customerbillwise.AllowUserToResizeRows = false;
            this.dgv_customerbillwise.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgv_customerbillwise.BackgroundColor = System.Drawing.Color.White;
            this.dgv_customerbillwise.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_customerbillwise.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = "0.00";
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_customerbillwise.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_customerbillwise.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_customerbillwise.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_customerbillwise.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_customerbillwise.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_customerbillwise.EnableHeadersVisualStyles = false;
            this.dgv_customerbillwise.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_customerbillwise.Location = new System.Drawing.Point(0, 0);
            this.dgv_customerbillwise.Margin = new System.Windows.Forms.Padding(4);
            this.dgv_customerbillwise.MultiSelect = false;
            this.dgv_customerbillwise.Name = "dgv_customerbillwise";
            this.dgv_customerbillwise.ReadOnly = true;
            this.dgv_customerbillwise.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_customerbillwise.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_customerbillwise.RowHeadersVisible = false;
            this.dgv_customerbillwise.RowHeadersWidth = 51;
            this.dgv_customerbillwise.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_customerbillwise.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_customerbillwise.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_customerbillwise.Size = new System.Drawing.Size(1341, 700);
            this.dgv_customerbillwise.TabIndex = 153;
            this.dgv_customerbillwise.TabStop = false;
            this.dgv_customerbillwise.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_customerbillwise_CellDoubleClick);
            this.dgv_customerbillwise.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_customerbillwise_CellMouseClick);
            // 
            // pnl_head
            // 
            this.pnl_head.Controls.Add(this.pictureBoxLoading);
            this.pnl_head.Controls.Add(this.dgv);
            this.pnl_head.Controls.Add(this.btn_sumbit);
            this.pnl_head.Controls.Add(this.dt_todate);
            this.pnl_head.Controls.Add(this.lbl_todte);
            this.pnl_head.Controls.Add(this.cmb_costcenter);
            this.pnl_head.Controls.Add(this.lbl_costcenter);
            this.pnl_head.Controls.Add(this.cmb_customer);
            this.pnl_head.Controls.Add(this.lbl_customername);
            this.pnl_head.Controls.Add(this.dt_frmdt);
            this.pnl_head.Controls.Add(this.lbl_fromdte);
            this.pnl_head.Controls.Add(this.cmb_dtformat);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_head.Location = new System.Drawing.Point(1341, 0);
            this.pnl_head.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(371, 700);
            this.pnl_head.TabIndex = 7;
            // 
            // pictureBoxLoading
            // 
            this.pictureBoxLoading.Image = global::Manishee.Properties.Resources._4;
            this.pictureBoxLoading.Location = new System.Drawing.Point(145, 372);
            this.pictureBoxLoading.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxLoading.Name = "pictureBoxLoading";
            this.pictureBoxLoading.Size = new System.Drawing.Size(105, 53);
            this.pictureBoxLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLoading.TabIndex = 150;
            this.pictureBoxLoading.TabStop = false;
            this.pictureBoxLoading.Visible = false;
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(145, 569);
            this.dgv.Margin = new System.Windows.Forms.Padding(4);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.Size = new System.Drawing.Size(136, 76);
            this.dgv.TabIndex = 149;
            this.dgv.Visible = false;
            // 
            // btn_sumbit
            // 
            this.btn_sumbit.BackColor = System.Drawing.Color.White;
            this.btn_sumbit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_sumbit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_sumbit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_sumbit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_sumbit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_sumbit.Location = new System.Drawing.Point(143, 281);
            this.btn_sumbit.Margin = new System.Windows.Forms.Padding(4);
            this.btn_sumbit.Name = "btn_sumbit";
            this.btn_sumbit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_sumbit.Size = new System.Drawing.Size(136, 37);
            this.btn_sumbit.TabIndex = 148;
            this.btn_sumbit.TabStop = false;
            this.btn_sumbit.Text = "&Submit";
            this.btn_sumbit.UseVisualStyleBackColor = false;
            this.btn_sumbit.Click += new System.EventHandler(this.btn_sumbit_Click_1);
            // 
            // dt_todate
            // 
            this.dt_todate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CustomFormat = "dd/MM/yyyy";
            this.dt_todate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_todate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_todate.Location = new System.Drawing.Point(216, 96);
            this.dt_todate.Margin = new System.Windows.Forms.Padding(4);
            this.dt_todate.Name = "dt_todate";
            this.dt_todate.Size = new System.Drawing.Size(135, 29);
            this.dt_todate.TabIndex = 147;
            this.dt_todate.Leave += new System.EventHandler(this.dt_todate_Leave_1);
            // 
            // lbl_todte
            // 
            this.lbl_todte.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_todte.AutoSize = true;
            this.lbl_todte.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_todte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_todte.Location = new System.Drawing.Point(212, 75);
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
            this.cmb_costcenter.Location = new System.Drawing.Point(49, 226);
            this.cmb_costcenter.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_costcenter.Name = "cmb_costcenter";
            this.cmb_costcenter.Size = new System.Drawing.Size(301, 28);
            this.cmb_costcenter.TabIndex = 145;
            this.cmb_costcenter.SelectedIndexChanged += new System.EventHandler(this.cmb_costcenter_SelectedIndexChanged_1);
            // 
            // lbl_costcenter
            // 
            this.lbl_costcenter.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_costcenter.AutoSize = true;
            this.lbl_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_costcenter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_costcenter.Location = new System.Drawing.Point(48, 205);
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
            this.cmb_customer.Location = new System.Drawing.Point(49, 161);
            this.cmb_customer.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_customer.Name = "cmb_customer";
            this.cmb_customer.Size = new System.Drawing.Size(301, 28);
            this.cmb_customer.TabIndex = 143;
            this.cmb_customer.SelectedIndexChanged += new System.EventHandler(this.cmb_customer_SelectedIndexChanged_1);
            // 
            // lbl_customername
            // 
            this.lbl_customername.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_customername.AutoSize = true;
            this.lbl_customername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_customername.Location = new System.Drawing.Point(45, 140);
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
            this.dt_frmdt.Location = new System.Drawing.Point(49, 96);
            this.dt_frmdt.Margin = new System.Windows.Forms.Padding(4);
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
            this.lbl_fromdte.Location = new System.Drawing.Point(48, 75);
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
            this.cmb_dtformat.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_dtformat.Name = "cmb_dtformat";
            this.cmb_dtformat.Size = new System.Drawing.Size(301, 28);
            this.cmb_dtformat.TabIndex = 139;
            this.cmb_dtformat.SelectedIndexChanged += new System.EventHandler(this.cmb_dtformat_SelectedIndexChanged_1);
            // 
            // frm_vendorbisswiseageing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1712, 814);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_vendorbisswiseageing";
            this.Text = "Vendor Billwise Ageing";
            this.Load += new System.EventHandler(this.frm_vendorbisswiseageing_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_buttom.ResumeLayout(false);
            this.pnl_body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_customerbillwise)).EndInit();
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoading)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label lbl_customerbill;
        private System.Windows.Forms.Button btn_print;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Button btn_srt;
        private System.Windows.Forms.Button btn_end;
        private System.Windows.Forms.Button btn_prev;
        private System.Windows.Forms.Button btn_next;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button btn_sumbit;
        private System.Windows.Forms.DateTimePicker dt_todate;
        private System.Windows.Forms.Label lbl_todte;
        private System.Windows.Forms.ComboBox cmb_costcenter;
        private System.Windows.Forms.Label lbl_costcenter;
        private System.Windows.Forms.ComboBox cmb_customer;
        private System.Windows.Forms.Label lbl_customername;
        private System.Windows.Forms.DateTimePicker dt_frmdt;
        private System.Windows.Forms.Label lbl_fromdte;
        private System.Windows.Forms.ComboBox cmb_dtformat;
        private System.Windows.Forms.DataGridView dgv_customerbillwise;
        private System.Windows.Forms.PictureBox pictureBoxLoading;
    }
}