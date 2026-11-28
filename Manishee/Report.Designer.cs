namespace Manishee
{
    partial class Report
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Report));
            this.Dt_InvoiceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ReportDS = new Manishee.ReportDS();
            this.Dt_companydetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.pnl_body_cen = new System.Windows.Forms.Panel();
            this.pnl_left = new System.Windows.Forms.Panel();
            this.btn_typeofprint = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_send = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Dt_InvoiceBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReportDS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dt_companydetailsBindingSource)).BeginInit();
            this.pnl_body.SuspendLayout();
            this.pnl_body_cen.SuspendLayout();
            this.pnl_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Dt_InvoiceBindingSource
            // 
            this.Dt_InvoiceBindingSource.DataMember = "Dt_Invoice";
            this.Dt_InvoiceBindingSource.DataSource = this.ReportDS;
            // 
            // ReportDS
            // 
            this.ReportDS.DataSetName = "ReportDS";
            this.ReportDS.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Dt_companydetailsBindingSource
            // 
            this.Dt_companydetailsBindingSource.DataMember = "Dt_companydetails";
            this.Dt_companydetailsBindingSource.DataSource = this.ReportDS;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "Dt_Invoice";
            reportDataSource1.Value = this.Dt_InvoiceBindingSource;
            reportDataSource2.Name = "Dt_companydetails";
            reportDataSource2.Value = this.Dt_companydetailsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(4);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(813, 564);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.ReportExport += new Microsoft.Reporting.WinForms.ExportEventHandler(this.reportViewer1_ReportExport);
            // 
            // pnl_body
            // 
            this.pnl_body.Controls.Add(this.pnl_body_cen);
            this.pnl_body.Controls.Add(this.pnl_left);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 0);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(884, 564);
            this.pnl_body.TabIndex = 2;
            // 
            // pnl_body_cen
            // 
            this.pnl_body_cen.Controls.Add(this.reportViewer1);
            this.pnl_body_cen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body_cen.Location = new System.Drawing.Point(71, 0);
            this.pnl_body_cen.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_body_cen.Name = "pnl_body_cen";
            this.pnl_body_cen.Size = new System.Drawing.Size(813, 564);
            this.pnl_body_cen.TabIndex = 1;
            // 
            // pnl_left
            // 
            this.pnl_left.BackColor = System.Drawing.Color.White;
            this.pnl_left.Controls.Add(this.btn_typeofprint);
            this.pnl_left.Controls.Add(this.pictureBox1);
            this.pnl_left.Controls.Add(this.btn_send);
            this.pnl_left.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnl_left.Location = new System.Drawing.Point(0, 0);
            this.pnl_left.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_left.Name = "pnl_left";
            this.pnl_left.Size = new System.Drawing.Size(71, 564);
            this.pnl_left.TabIndex = 0;
            // 
            // btn_typeofprint
            // 
            this.btn_typeofprint.BackColor = System.Drawing.Color.White;
            this.btn_typeofprint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_typeofprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_typeofprint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_typeofprint.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_typeofprint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_typeofprint.Location = new System.Drawing.Point(4, 132);
            this.btn_typeofprint.Margin = new System.Windows.Forms.Padding(4);
            this.btn_typeofprint.Name = "btn_typeofprint";
            this.btn_typeofprint.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btn_typeofprint.Size = new System.Drawing.Size(65, 65);
            this.btn_typeofprint.TabIndex = 60;
            this.btn_typeofprint.TabStop = false;
            this.btn_typeofprint.Text = "      &Print";
            this.btn_typeofprint.UseVisualStyleBackColor = false;
            this.btn_typeofprint.Visible = false;
            this.btn_typeofprint.Click += new System.EventHandler(this.btn_typeofprint_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Manishee.Properties.Resources.ManisheeLoad;
            this.pictureBox1.Location = new System.Drawing.Point(8, 77);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(59, 47);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 59;
            this.pictureBox1.TabStop = false;
            // 
            // btn_send
            // 
            this.btn_send.BackColor = System.Drawing.Color.White;
            this.btn_send.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_send.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_send.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_send.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_send.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_send.Location = new System.Drawing.Point(4, 4);
            this.btn_send.Margin = new System.Windows.Forms.Padding(4);
            this.btn_send.Name = "btn_send";
            this.btn_send.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.btn_send.Size = new System.Drawing.Size(65, 65);
            this.btn_send.TabIndex = 58;
            this.btn_send.TabStop = false;
            this.btn_send.Text = "      &WhatsApp";
            this.btn_send.UseVisualStyleBackColor = false;
            this.btn_send.Visible = false;
            this.btn_send.Click += new System.EventHandler(this.btn_send_Click);
            // 
            // Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(884, 564);
            this.Controls.Add(this.pnl_body);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Report";
            this.Text = "Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Report_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Dt_InvoiceBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReportDS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Dt_companydetailsBindingSource)).EndInit();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body_cen.ResumeLayout(false);
            this.pnl_left.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource Dt_InvoiceBindingSource;
        private ReportDS ReportDS;
        private System.Windows.Forms.BindingSource Dt_companydetailsBindingSource;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Panel pnl_body_cen;
        private System.Windows.Forms.Panel pnl_left;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Button btn_send;
        public System.Windows.Forms.Button btn_typeofprint;
    }
}