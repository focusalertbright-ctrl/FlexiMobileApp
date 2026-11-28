namespace Manishee
{
    partial class frm_stockledger_report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_stockledger_report));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_print_export = new System.Windows.Forms.Button();
            this.btn_print = new System.Windows.Forms.Button();
            this.lbl_totapage = new System.Windows.Forms.Label();
            this.lbl_report = new System.Windows.Forms.Label();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_bot_right = new System.Windows.Forms.Panel();
            this.pictureBoxLoading = new System.Windows.Forms.PictureBox();
            this.pnl_bot_left = new System.Windows.Forms.Panel();
            this.btn_srt = new System.Windows.Forms.Button();
            this.btn_end = new System.Windows.Forms.Button();
            this.btn_prev = new System.Windows.Forms.Button();
            this.btn_next = new System.Windows.Forms.Button();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.pnl_cen_right = new System.Windows.Forms.Panel();
            this.pnl_buttom_btn = new System.Windows.Forms.Panel();
            this.btn_submit = new System.Windows.Forms.Button();
            this.lbl_warehouse_select = new System.Windows.Forms.Label();
            this.lbl_product_select = new System.Windows.Forms.Label();
            this.lbl_Warehouse = new System.Windows.Forms.Label();
            this.lbl_Productname = new System.Windows.Forms.Label();
            this.lbl_todte = new System.Windows.Forms.Label();
            this.lbl_fromdte = new System.Windows.Forms.Label();
            this.cmb_fwarehouse1 = new System.Windows.Forms.ComboBox();
            this.cmb_fprodid1 = new System.Windows.Forms.ComboBox();
            this.dt_todate = new System.Windows.Forms.DateTimePicker();
            this.dt_frmdt = new System.Windows.Forms.DateTimePicker();
            this.cmb_dtformat = new System.Windows.Forms.ComboBox();
            this.pnl_cen_left = new System.Windows.Forms.Panel();
            this.dgv_repsetting = new System.Windows.Forms.DataGridView();
            this.chk_hide = new System.Windows.Forms.CheckBox();
            this.pnl_top.SuspendLayout();
            this.pnl_bottom.SuspendLayout();
            this.pnl_bot_right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoading)).BeginInit();
            this.pnl_bot_left.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.pnl_cen_right.SuspendLayout();
            this.pnl_buttom_btn.SuspendLayout();
            this.pnl_cen_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_repsetting)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.chk_hide);
            this.pnl_top.Controls.Add(this.btn_print_export);
            this.pnl_top.Controls.Add(this.btn_print);
            this.pnl_top.Controls.Add(this.lbl_totapage);
            this.pnl_top.Controls.Add(this.lbl_report);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1741, 62);
            this.pnl_top.TabIndex = 0;
            // 
            // btn_print_export
            // 
            this.btn_print_export.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_print_export.BackColor = System.Drawing.Color.White;
            this.btn_print_export.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_print_export.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_print_export.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_print_export.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_print_export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_print_export.Location = new System.Drawing.Point(1618, 17);
            this.btn_print_export.Margin = new System.Windows.Forms.Padding(4);
            this.btn_print_export.Name = "btn_print_export";
            this.btn_print_export.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_print_export.Size = new System.Drawing.Size(89, 34);
            this.btn_print_export.TabIndex = 121;
            this.btn_print_export.Text = "&Printer";
            this.btn_print_export.UseVisualStyleBackColor = false;
            this.btn_print_export.Click += new System.EventHandler(this.btn_print_export_Click);
            // 
            // btn_print
            // 
            this.btn_print.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_print.BackColor = System.Drawing.Color.White;
            this.btn_print.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_print.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_print.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_print.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_print.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_print.Location = new System.Drawing.Point(1461, 17);
            this.btn_print.Margin = new System.Windows.Forms.Padding(4);
            this.btn_print.Name = "btn_print";
            this.btn_print.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_print.Size = new System.Drawing.Size(149, 34);
            this.btn_print.TabIndex = 27;
            this.btn_print.TabStop = false;
            this.btn_print.Text = "&Export To Excel";
            this.btn_print.UseVisualStyleBackColor = false;
            this.btn_print.Click += new System.EventHandler(this.btn_print_Click);
            // 
            // lbl_totapage
            // 
            this.lbl_totapage.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_totapage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_totapage.Location = new System.Drawing.Point(1204, 21);
            this.lbl_totapage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_totapage.Name = "lbl_totapage";
            this.lbl_totapage.Size = new System.Drawing.Size(40, 26);
            this.lbl_totapage.TabIndex = 26;
            this.lbl_totapage.Text = "tt";
            this.lbl_totapage.Visible = false;
            // 
            // lbl_report
            // 
            this.lbl_report.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_report.AutoSize = true;
            this.lbl_report.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_report.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_report.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lbl_report.Location = new System.Drawing.Point(469, 11);
            this.lbl_report.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_report.Name = "lbl_report";
            this.lbl_report.Size = new System.Drawing.Size(296, 40);
            this.lbl_report.TabIndex = 25;
            this.lbl_report.Text = "Stock Ledger Report";
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Controls.Add(this.pnl_bot_right);
            this.pnl_bottom.Controls.Add(this.pnl_bot_left);
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 799);
            this.pnl_bottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1741, 62);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_bot_right
            // 
            this.pnl_bot_right.Controls.Add(this.pictureBoxLoading);
            this.pnl_bot_right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_bot_right.Location = new System.Drawing.Point(1378, 0);
            this.pnl_bot_right.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_bot_right.Name = "pnl_bot_right";
            this.pnl_bot_right.Size = new System.Drawing.Size(363, 62);
            this.pnl_bot_right.TabIndex = 1;
            // 
            // pictureBoxLoading
            // 
            this.pictureBoxLoading.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pictureBoxLoading.Image = global::Manishee.Properties.Resources.ManisheeLoad;
            this.pictureBoxLoading.Location = new System.Drawing.Point(185, 7);
            this.pictureBoxLoading.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxLoading.Name = "pictureBoxLoading";
            this.pictureBoxLoading.Size = new System.Drawing.Size(105, 53);
            this.pictureBoxLoading.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLoading.TabIndex = 151;
            this.pictureBoxLoading.TabStop = false;
            this.pictureBoxLoading.Visible = false;
            // 
            // pnl_bot_left
            // 
            this.pnl_bot_left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bot_left.Controls.Add(this.btn_srt);
            this.pnl_bot_left.Controls.Add(this.btn_end);
            this.pnl_bot_left.Controls.Add(this.btn_prev);
            this.pnl_bot_left.Controls.Add(this.btn_next);
            this.pnl_bot_left.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_bot_left.Location = new System.Drawing.Point(0, 0);
            this.pnl_bot_left.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_bot_left.Name = "pnl_bot_left";
            this.pnl_bot_left.Size = new System.Drawing.Size(1353, 62);
            this.pnl_bot_left.TabIndex = 0;
            // 
            // btn_srt
            // 
            this.btn_srt.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_srt.BackColor = System.Drawing.Color.White;
            this.btn_srt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_srt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_srt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_srt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_srt.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_srt.Location = new System.Drawing.Point(421, 11);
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
            this.btn_end.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_end.BackColor = System.Drawing.Color.White;
            this.btn_end.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_end.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_end.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_end.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_end.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_end.Location = new System.Drawing.Point(849, 11);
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
            this.btn_prev.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_prev.BackColor = System.Drawing.Color.White;
            this.btn_prev.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_prev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_prev.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_prev.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_prev.Image = global::Manishee.Properties.Resources.ManisheePrev;
            this.btn_prev.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_prev.Location = new System.Drawing.Point(565, 11);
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
            this.btn_next.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_next.BackColor = System.Drawing.Color.White;
            this.btn_next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_next.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_next.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_next.Image = global::Manishee.Properties.Resources.ManisheeNext;
            this.btn_next.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_next.Location = new System.Drawing.Point(709, 11);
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
            // pnl_center
            // 
            this.pnl_center.Controls.Add(this.pnl_cen_right);
            this.pnl_center.Controls.Add(this.pnl_cen_left);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 62);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1741, 737);
            this.pnl_center.TabIndex = 2;
            // 
            // pnl_cen_right
            // 
            this.pnl_cen_right.Controls.Add(this.pnl_buttom_btn);
            this.pnl_cen_right.Controls.Add(this.lbl_warehouse_select);
            this.pnl_cen_right.Controls.Add(this.lbl_product_select);
            this.pnl_cen_right.Controls.Add(this.lbl_Warehouse);
            this.pnl_cen_right.Controls.Add(this.lbl_Productname);
            this.pnl_cen_right.Controls.Add(this.lbl_todte);
            this.pnl_cen_right.Controls.Add(this.lbl_fromdte);
            this.pnl_cen_right.Controls.Add(this.cmb_fwarehouse1);
            this.pnl_cen_right.Controls.Add(this.cmb_fprodid1);
            this.pnl_cen_right.Controls.Add(this.dt_todate);
            this.pnl_cen_right.Controls.Add(this.dt_frmdt);
            this.pnl_cen_right.Controls.Add(this.cmb_dtformat);
            this.pnl_cen_right.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnl_cen_right.Location = new System.Drawing.Point(1473, 0);
            this.pnl_cen_right.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_cen_right.Name = "pnl_cen_right";
            this.pnl_cen_right.Size = new System.Drawing.Size(268, 737);
            this.pnl_cen_right.TabIndex = 1;
            // 
            // pnl_buttom_btn
            // 
            this.pnl_buttom_btn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom_btn.Controls.Add(this.btn_submit);
            this.pnl_buttom_btn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom_btn.Location = new System.Drawing.Point(0, 681);
            this.pnl_buttom_btn.Name = "pnl_buttom_btn";
            this.pnl_buttom_btn.Size = new System.Drawing.Size(268, 56);
            this.pnl_buttom_btn.TabIndex = 121;
            // 
            // btn_submit
            // 
            this.btn_submit.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_submit.BackColor = System.Drawing.Color.White;
            this.btn_submit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_submit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_submit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_submit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_submit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_submit.Location = new System.Drawing.Point(69, 13);
            this.btn_submit.Margin = new System.Windows.Forms.Padding(4);
            this.btn_submit.Name = "btn_submit";
            this.btn_submit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_submit.Size = new System.Drawing.Size(136, 35);
            this.btn_submit.TabIndex = 118;
            this.btn_submit.TabStop = false;
            this.btn_submit.Text = "&Submit";
            this.btn_submit.UseVisualStyleBackColor = false;
            this.btn_submit.Click += new System.EventHandler(this.btn_submit_Click);
            // 
            // lbl_warehouse_select
            // 
            this.lbl_warehouse_select.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_warehouse_select.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.lbl_warehouse_select.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_warehouse_select.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_warehouse_select.Location = new System.Drawing.Point(23, 517);
            this.lbl_warehouse_select.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_warehouse_select.Name = "lbl_warehouse_select";
            this.lbl_warehouse_select.Size = new System.Drawing.Size(232, 79);
            this.lbl_warehouse_select.TabIndex = 120;
            // 
            // lbl_product_select
            // 
            this.lbl_product_select.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbl_product_select.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.lbl_product_select.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_product_select.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lbl_product_select.Location = new System.Drawing.Point(23, 409);
            this.lbl_product_select.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_product_select.Name = "lbl_product_select";
            this.lbl_product_select.Size = new System.Drawing.Size(232, 82);
            this.lbl_product_select.TabIndex = 119;
            // 
            // lbl_Warehouse
            // 
            this.lbl_Warehouse.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Warehouse.AutoSize = true;
            this.lbl_Warehouse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Warehouse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_Warehouse.Location = new System.Drawing.Point(16, 214);
            this.lbl_Warehouse.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Warehouse.Name = "lbl_Warehouse";
            this.lbl_Warehouse.Size = new System.Drawing.Size(87, 20);
            this.lbl_Warehouse.TabIndex = 48;
            this.lbl_Warehouse.Text = "Warehouse";
            // 
            // lbl_Productname
            // 
            this.lbl_Productname.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Productname.AutoSize = true;
            this.lbl_Productname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Productname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_Productname.Location = new System.Drawing.Point(16, 147);
            this.lbl_Productname.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Productname.Name = "lbl_Productname";
            this.lbl_Productname.Size = new System.Drawing.Size(110, 20);
            this.lbl_Productname.TabIndex = 47;
            this.lbl_Productname.Text = "Product Name";
            // 
            // lbl_todte
            // 
            this.lbl_todte.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_todte.AutoSize = true;
            this.lbl_todte.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_todte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_todte.Location = new System.Drawing.Point(141, 68);
            this.lbl_todte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_todte.Name = "lbl_todte";
            this.lbl_todte.Size = new System.Drawing.Size(63, 20);
            this.lbl_todte.TabIndex = 40;
            this.lbl_todte.Text = "To Date";
            // 
            // lbl_fromdte
            // 
            this.lbl_fromdte.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_fromdte.AutoSize = true;
            this.lbl_fromdte.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fromdte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_fromdte.Location = new System.Drawing.Point(16, 68);
            this.lbl_fromdte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_fromdte.Name = "lbl_fromdte";
            this.lbl_fromdte.Size = new System.Drawing.Size(83, 20);
            this.lbl_fromdte.TabIndex = 39;
            this.lbl_fromdte.Text = "From Date";
            // 
            // cmb_fwarehouse1
            // 
            this.cmb_fwarehouse1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_fwarehouse1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_fwarehouse1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_fwarehouse1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_fwarehouse1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_fwarehouse1.FormattingEnabled = true;
            this.cmb_fwarehouse1.Location = new System.Drawing.Point(16, 238);
            this.cmb_fwarehouse1.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_fwarehouse1.Name = "cmb_fwarehouse1";
            this.cmb_fwarehouse1.Size = new System.Drawing.Size(235, 28);
            this.cmb_fwarehouse1.TabIndex = 50;
            // 
            // cmb_fprodid1
            // 
            this.cmb_fprodid1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_fprodid1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_fprodid1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_fprodid1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_fprodid1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_fprodid1.FormattingEnabled = true;
            this.cmb_fprodid1.Location = new System.Drawing.Point(16, 171);
            this.cmb_fprodid1.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_fprodid1.Name = "cmb_fprodid1";
            this.cmb_fprodid1.Size = new System.Drawing.Size(235, 28);
            this.cmb_fprodid1.TabIndex = 49;
            // 
            // dt_todate
            // 
            this.dt_todate.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dt_todate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CustomFormat = "dd/MM/yyyy";
            this.dt_todate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_todate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_todate.Location = new System.Drawing.Point(145, 101);
            this.dt_todate.Margin = new System.Windows.Forms.Padding(4);
            this.dt_todate.Name = "dt_todate";
            this.dt_todate.Size = new System.Drawing.Size(110, 29);
            this.dt_todate.TabIndex = 42;
            // 
            // dt_frmdt
            // 
            this.dt_frmdt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dt_frmdt.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_frmdt.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_frmdt.CustomFormat = "dd/MM/yyyy";
            this.dt_frmdt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_frmdt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_frmdt.Location = new System.Drawing.Point(20, 101);
            this.dt_frmdt.Margin = new System.Windows.Forms.Padding(4);
            this.dt_frmdt.Name = "dt_frmdt";
            this.dt_frmdt.Size = new System.Drawing.Size(117, 29);
            this.dt_frmdt.TabIndex = 41;
            // 
            // cmb_dtformat
            // 
            this.cmb_dtformat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.cmb_dtformat.Location = new System.Drawing.Point(20, 27);
            this.cmb_dtformat.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_dtformat.Name = "cmb_dtformat";
            this.cmb_dtformat.Size = new System.Drawing.Size(235, 28);
            this.cmb_dtformat.TabIndex = 38;
            this.cmb_dtformat.SelectedIndexChanged += new System.EventHandler(this.cmb_dtformat_SelectedIndexChanged);
            // 
            // pnl_cen_left
            // 
            this.pnl_cen_left.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_cen_left.Controls.Add(this.dgv_repsetting);
            this.pnl_cen_left.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_cen_left.Location = new System.Drawing.Point(0, 0);
            this.pnl_cen_left.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_cen_left.Name = "pnl_cen_left";
            this.pnl_cen_left.Size = new System.Drawing.Size(1741, 737);
            this.pnl_cen_left.TabIndex = 0;
            // 
            // dgv_repsetting
            // 
            this.dgv_repsetting.AllowUserToAddRows = false;
            this.dgv_repsetting.AllowUserToResizeColumns = false;
            this.dgv_repsetting.AllowUserToResizeRows = false;
            this.dgv_repsetting.BackgroundColor = System.Drawing.Color.White;
            this.dgv_repsetting.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = "0.00";
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_repsetting.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_repsetting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_repsetting.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_repsetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_repsetting.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_repsetting.EnableHeadersVisualStyles = false;
            this.dgv_repsetting.GridColor = System.Drawing.Color.Black;
            this.dgv_repsetting.Location = new System.Drawing.Point(0, 0);
            this.dgv_repsetting.Margin = new System.Windows.Forms.Padding(4);
            this.dgv_repsetting.MultiSelect = false;
            this.dgv_repsetting.Name = "dgv_repsetting";
            this.dgv_repsetting.ReadOnly = true;
            this.dgv_repsetting.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_repsetting.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_repsetting.RowHeadersVisible = false;
            this.dgv_repsetting.RowHeadersWidth = 51;
            this.dgv_repsetting.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_repsetting.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_repsetting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_repsetting.Size = new System.Drawing.Size(1741, 737);
            this.dgv_repsetting.TabIndex = 152;
            this.dgv_repsetting.TabStop = false;
            this.dgv_repsetting.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_repsetting_CellClick);
            this.dgv_repsetting.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_repsetting_CellDoubleClick);
            this.dgv_repsetting.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_repsetting_CellEndEdit);
            this.dgv_repsetting.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dgv_repsetting_RowStateChanged);
            // 
            // chk_hide
            // 
            this.chk_hide.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.chk_hide.AutoSize = true;
            this.chk_hide.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_hide.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chk_hide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.chk_hide.Location = new System.Drawing.Point(1349, 23);
            this.chk_hide.Name = "chk_hide";
            this.chk_hide.Size = new System.Drawing.Size(105, 24);
            this.chk_hide.TabIndex = 122;
            this.chk_hide.Text = "Hide Panel";
            this.chk_hide.UseVisualStyleBackColor = false;
            this.chk_hide.CheckedChanged += new System.EventHandler(this.chk_hide_CheckedChanged);
            // 
            // frm_stockledger_report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1741, 861);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frm_stockledger_report";
            this.Text = "frm_stockledger_report";
            this.Load += new System.EventHandler(this.frm_stockledger_report_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_bottom.ResumeLayout(false);
            this.pnl_bot_right.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoading)).EndInit();
            this.pnl_bot_left.ResumeLayout(false);
            this.pnl_center.ResumeLayout(false);
            this.pnl_cen_right.ResumeLayout(false);
            this.pnl_cen_right.PerformLayout();
            this.pnl_buttom_btn.ResumeLayout(false);
            this.pnl_cen_left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_repsetting)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label lbl_report;
        private System.Windows.Forms.Label lbl_totapage;
        private System.Windows.Forms.Button btn_print;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_cen_left;
        private System.Windows.Forms.Panel pnl_cen_right;
        private System.Windows.Forms.DataGridView dgv_repsetting;
        private System.Windows.Forms.DateTimePicker dt_todate;
        private System.Windows.Forms.DateTimePicker dt_frmdt;
        private System.Windows.Forms.Label lbl_todte;
        private System.Windows.Forms.Label lbl_fromdte;
        private System.Windows.Forms.ComboBox cmb_dtformat;
        private System.Windows.Forms.ComboBox cmb_fwarehouse1;
        private System.Windows.Forms.ComboBox cmb_fprodid1;
        private System.Windows.Forms.Label lbl_Warehouse;
        private System.Windows.Forms.Label lbl_Productname;
        private System.Windows.Forms.Button btn_submit;
        private System.Windows.Forms.Panel pnl_bot_right;
        private System.Windows.Forms.Panel pnl_bot_left;
        private System.Windows.Forms.Button btn_srt;
        private System.Windows.Forms.Button btn_end;
        private System.Windows.Forms.Button btn_prev;
        private System.Windows.Forms.Button btn_next;
        private System.Windows.Forms.Label lbl_product_select;
        private System.Windows.Forms.Label lbl_warehouse_select;
        private System.Windows.Forms.PictureBox pictureBoxLoading;
        private System.Windows.Forms.Panel pnl_buttom_btn;
        private System.Windows.Forms.Button btn_print_export;
        private System.Windows.Forms.CheckBox chk_hide;
    }
}