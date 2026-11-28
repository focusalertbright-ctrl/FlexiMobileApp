namespace Manishee
{
    partial class frm_invoice_report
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
            this.btn_excel = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.Account_Master = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_body_center = new System.Windows.Forms.Panel();
            this.dgv_report = new System.Windows.Forms.DataGridView();
            this.pnl_body_top = new System.Windows.Forms.Panel();
            this.dt_todate = new System.Windows.Forms.DateTimePicker();
            this.lbl_todate = new System.Windows.Forms.Label();
            this.dt_fromdate = new System.Windows.Forms.DateTimePicker();
            this.lbl_fromdate = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.pnl_body_center.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report)).BeginInit();
            this.pnl_body_top.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_top.Controls.Add(this.btn_excel);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.Account_Master);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 53);
            this.pnl_top.TabIndex = 2;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // btn_excel
            // 
            this.btn_excel.BackColor = System.Drawing.Color.White;
            this.btn_excel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_excel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_excel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_excel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_excel.Image = global::Manishee.Properties.Resources.printing__1_;
            this.btn_excel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_excel.Location = new System.Drawing.Point(911, 12);
            this.btn_excel.Name = "btn_excel";
            this.btn_excel.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_excel.Size = new System.Drawing.Size(85, 29);
            this.btn_excel.TabIndex = 63;
            this.btn_excel.TabStop = false;
            this.btn_excel.Text = "         &Excel";
            this.btn_excel.UseVisualStyleBackColor = false;
            this.btn_excel.Click += new System.EventHandler(this.btn_excel_Click);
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
            // Account_Master
            // 
            this.Account_Master.AutoSize = true;
            this.Account_Master.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Account_Master.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.Account_Master.Location = new System.Drawing.Point(30, 14);
            this.Account_Master.Name = "Account_Master";
            this.Account_Master.Size = new System.Drawing.Size(121, 21);
            this.Account_Master.TabIndex = 18;
            this.Account_Master.Text = "Invoice Report";
            this.Account_Master.Click += new System.EventHandler(this.label2_Click);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_body.Controls.Add(this.pnl_body_center);
            this.pnl_body.Controls.Add(this.pnl_body_top);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 53);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1115, 597);
            this.pnl_body.TabIndex = 4;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pnl_body_center
            // 
            this.pnl_body_center.Controls.Add(this.dgv_report);
            this.pnl_body_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body_center.Location = new System.Drawing.Point(0, 85);
            this.pnl_body_center.Name = "pnl_body_center";
            this.pnl_body_center.Size = new System.Drawing.Size(1111, 508);
            this.pnl_body_center.TabIndex = 108;
            // 
            // dgv_report
            // 
            this.dgv_report.AllowUserToAddRows = false;
            this.dgv_report.AllowUserToResizeColumns = false;
            this.dgv_report.AllowUserToResizeRows = false;
            this.dgv_report.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_report.BackgroundColor = System.Drawing.Color.White;
            this.dgv_report.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_report.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_report.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_report.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_report.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_report.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_report.EnableHeadersVisualStyles = false;
            this.dgv_report.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_report.Location = new System.Drawing.Point(-2, 0);
            this.dgv_report.MultiSelect = false;
            this.dgv_report.Name = "dgv_report";
            this.dgv_report.ReadOnly = true;
            this.dgv_report.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_report.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_report.RowHeadersVisible = false;
            this.dgv_report.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_report.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_report.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_report.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_report.Size = new System.Drawing.Size(1113, 508);
            this.dgv_report.TabIndex = 148;
            this.dgv_report.TabStop = false;
            // 
            // pnl_body_top
            // 
            this.pnl_body_top.Controls.Add(this.dt_todate);
            this.pnl_body_top.Controls.Add(this.lbl_todate);
            this.pnl_body_top.Controls.Add(this.dt_fromdate);
            this.pnl_body_top.Controls.Add(this.lbl_fromdate);
            this.pnl_body_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_body_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_body_top.Name = "pnl_body_top";
            this.pnl_body_top.Size = new System.Drawing.Size(1111, 85);
            this.pnl_body_top.TabIndex = 107;
            // 
            // dt_todate
            // 
            this.dt_todate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_todate.CustomFormat = "dd/MM/yyyy";
            this.dt_todate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_todate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_todate.Location = new System.Drawing.Point(477, 38);
            this.dt_todate.Name = "dt_todate";
            this.dt_todate.Size = new System.Drawing.Size(136, 25);
            this.dt_todate.TabIndex = 105;
            this.dt_todate.Leave += new System.EventHandler(this.dt_todate_Leave);
            // 
            // lbl_todate
            // 
            this.lbl_todate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_todate.AutoSize = true;
            this.lbl_todate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_todate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_todate.Location = new System.Drawing.Point(510, 11);
            this.lbl_todate.Name = "lbl_todate";
            this.lbl_todate.Size = new System.Drawing.Size(50, 15);
            this.lbl_todate.TabIndex = 106;
            this.lbl_todate.Text = "To Date";
            // 
            // dt_fromdate
            // 
            this.dt_fromdate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_fromdate.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.dt_fromdate.CustomFormat = "dd/MM/yyyy";
            this.dt_fromdate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_fromdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_fromdate.Location = new System.Drawing.Point(269, 38);
            this.dt_fromdate.Name = "dt_fromdate";
            this.dt_fromdate.Size = new System.Drawing.Size(136, 25);
            this.dt_fromdate.TabIndex = 103;
            this.dt_fromdate.Leave += new System.EventHandler(this.dt_fromdate_Leave);
            // 
            // lbl_fromdate
            // 
            this.lbl_fromdate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_fromdate.AutoSize = true;
            this.lbl_fromdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fromdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_fromdate.Location = new System.Drawing.Point(293, 11);
            this.lbl_fromdate.Name = "lbl_fromdate";
            this.lbl_fromdate.Size = new System.Drawing.Size(66, 15);
            this.lbl_fromdate.TabIndex = 104;
            this.lbl_fromdate.Text = "From Date";
            // 
            // frm_invoice_report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1115, 650);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_top);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_invoice_report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Account Master";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_account_master_FormClosing);
            this.Load += new System.EventHandler(this.FormTest_Load);
            this.Shown += new System.EventHandler(this.frm_account_master_Shown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body_center.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_report)).EndInit();
            this.pnl_body_top.ResumeLayout(false);
            this.pnl_body_top.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label Account_Master;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.DateTimePicker dt_fromdate;
        private System.Windows.Forms.Label lbl_fromdate;
        private System.Windows.Forms.DateTimePicker dt_todate;
        private System.Windows.Forms.Label lbl_todate;
        private System.Windows.Forms.Panel pnl_body_top;
        private System.Windows.Forms.Panel pnl_body_center;
        private System.Windows.Forms.DataGridView dgv_report;
        private System.Windows.Forms.Button btn_excel;
    }
}