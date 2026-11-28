namespace Manishee
{
    partial class frm_barcode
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_barcode));
            this.BarcodeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.barcode = new Manishee.barcode();
            this.pnl_head = new System.Windows.Forms.Panel();
            this.btn_Qrcode = new System.Windows.Forms.Button();
            this.btn_barcod = new System.Windows.Forms.Button();
            this.btn_setting = new System.Windows.Forms.Button();
            this.dgv_sal = new System.Windows.Forms.DataGridView();
            this.txt_Barcode = new System.Windows.Forms.TextBox();
            this.pnl_img = new System.Windows.Forms.Panel();
            this.pic_bar = new System.Windows.Forms.PictureBox();
            this.pic_Qr = new System.Windows.Forms.PictureBox();
            this.lbl_barcode = new System.Windows.Forms.Label();
            this.lbl_qrcode = new System.Windows.Forms.Label();
            this.txt_Qrcode = new System.Windows.Forms.TextBox();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.barcode1 = new Manishee.barcode();
            ((System.ComponentModel.ISupportInitialize)(this.BarcodeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barcode)).BeginInit();
            this.pnl_head.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sal)).BeginInit();
            this.pnl_img.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_bar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Qr)).BeginInit();
            this.pnl_center.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barcode1)).BeginInit();
            this.SuspendLayout();
            // 
            // BarcodeBindingSource
            // 
            this.BarcodeBindingSource.DataMember = "Barcode";
            this.BarcodeBindingSource.DataSource = this.barcode;
            // 
            // barcode
            // 
            this.barcode.DataSetName = "barcode";
            this.barcode.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_head.Controls.Add(this.btn_Qrcode);
            this.pnl_head.Controls.Add(this.btn_barcod);
            this.pnl_head.Controls.Add(this.btn_setting);
            this.pnl_head.Controls.Add(this.dgv_sal);
            this.pnl_head.Controls.Add(this.txt_Barcode);
            this.pnl_head.Controls.Add(this.pnl_img);
            this.pnl_head.Controls.Add(this.pic_Qr);
            this.pnl_head.Controls.Add(this.lbl_barcode);
            this.pnl_head.Controls.Add(this.lbl_qrcode);
            this.pnl_head.Controls.Add(this.txt_Qrcode);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(803, 78);
            this.pnl_head.TabIndex = 0;
            // 
            // btn_Qrcode
            // 
            this.btn_Qrcode.BackColor = System.Drawing.Color.White;
            this.btn_Qrcode.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_Qrcode.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_Qrcode.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Qrcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Qrcode.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_Qrcode.Location = new System.Drawing.Point(698, 14);
            this.btn_Qrcode.Name = "btn_Qrcode";
            this.btn_Qrcode.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_Qrcode.Size = new System.Drawing.Size(102, 28);
            this.btn_Qrcode.TabIndex = 128;
            this.btn_Qrcode.TabStop = false;
            this.btn_Qrcode.Text = "Qrcode";
            this.btn_Qrcode.UseVisualStyleBackColor = false;
            this.btn_Qrcode.Click += new System.EventHandler(this.btn_Qrcode_Click_1);
            // 
            // btn_barcod
            // 
            this.btn_barcod.BackColor = System.Drawing.Color.White;
            this.btn_barcod.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_barcod.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_barcod.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_barcod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_barcod.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_barcod.Location = new System.Drawing.Point(585, 14);
            this.btn_barcod.Name = "btn_barcod";
            this.btn_barcod.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_barcod.Size = new System.Drawing.Size(102, 28);
            this.btn_barcod.TabIndex = 127;
            this.btn_barcod.TabStop = false;
            this.btn_barcod.Text = "Barcode";
            this.btn_barcod.UseVisualStyleBackColor = false;
            this.btn_barcod.Click += new System.EventHandler(this.btn_barcod_Click_1);
            // 
            // btn_setting
            // 
            this.btn_setting.Location = new System.Drawing.Point(100, 50);
            this.btn_setting.Margin = new System.Windows.Forms.Padding(2);
            this.btn_setting.Name = "btn_setting";
            this.btn_setting.Size = new System.Drawing.Size(70, 24);
            this.btn_setting.TabIndex = 3;
            this.btn_setting.Text = "setting";
            this.btn_setting.UseVisualStyleBackColor = true;
            this.btn_setting.Visible = false;
            this.btn_setting.Click += new System.EventHandler(this.btn_setting_Click);
            // 
            // dgv_sal
            // 
            this.dgv_sal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_sal.Location = new System.Drawing.Point(42, 51);
            this.dgv_sal.Name = "dgv_sal";
            this.dgv_sal.Size = new System.Drawing.Size(53, 25);
            this.dgv_sal.TabIndex = 126;
            this.dgv_sal.Visible = false;
            // 
            // txt_Barcode
            // 
            this.txt_Barcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Barcode.Location = new System.Drawing.Point(252, 21);
            this.txt_Barcode.MaxLength = 100;
            this.txt_Barcode.Name = "txt_Barcode";
            this.txt_Barcode.Size = new System.Drawing.Size(275, 23);
            this.txt_Barcode.TabIndex = 119;
            this.txt_Barcode.Visible = false;
            // 
            // pnl_img
            // 
            this.pnl_img.Controls.Add(this.pic_bar);
            this.pnl_img.Location = new System.Drawing.Point(95, 3);
            this.pnl_img.Name = "pnl_img";
            this.pnl_img.Size = new System.Drawing.Size(49, 42);
            this.pnl_img.TabIndex = 125;
            // 
            // pic_bar
            // 
            this.pic_bar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pic_bar.Location = new System.Drawing.Point(0, 0);
            this.pic_bar.Name = "pic_bar";
            this.pic_bar.Size = new System.Drawing.Size(49, 42);
            this.pic_bar.TabIndex = 121;
            this.pic_bar.TabStop = false;
            this.pic_bar.Visible = false;
            // 
            // pic_Qr
            // 
            this.pic_Qr.Location = new System.Drawing.Point(51, 3);
            this.pic_Qr.Name = "pic_Qr";
            this.pic_Qr.Size = new System.Drawing.Size(27, 39);
            this.pic_Qr.TabIndex = 124;
            this.pic_Qr.TabStop = false;
            this.pic_Qr.Visible = false;
            // 
            // lbl_barcode
            // 
            this.lbl_barcode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_barcode.AutoSize = true;
            this.lbl_barcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_barcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_barcode.Location = new System.Drawing.Point(188, 24);
            this.lbl_barcode.Name = "lbl_barcode";
            this.lbl_barcode.Size = new System.Drawing.Size(53, 15);
            this.lbl_barcode.TabIndex = 16;
            this.lbl_barcode.Text = "Barcode";
            this.lbl_barcode.Visible = false;
            // 
            // lbl_qrcode
            // 
            this.lbl_qrcode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_qrcode.AutoSize = true;
            this.lbl_qrcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_qrcode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_qrcode.Location = new System.Drawing.Point(193, 53);
            this.lbl_qrcode.Name = "lbl_qrcode";
            this.lbl_qrcode.Size = new System.Drawing.Size(48, 15);
            this.lbl_qrcode.TabIndex = 17;
            this.lbl_qrcode.Text = "Qrcode";
            this.lbl_qrcode.Visible = false;
            this.lbl_qrcode.Click += new System.EventHandler(this.lbl_qrcode_Click);
            // 
            // txt_Qrcode
            // 
            this.txt_Qrcode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Qrcode.Location = new System.Drawing.Point(252, 50);
            this.txt_Qrcode.MaxLength = 100;
            this.txt_Qrcode.Name = "txt_Qrcode";
            this.txt_Qrcode.Size = new System.Drawing.Size(275, 23);
            this.txt_Qrcode.TabIndex = 120;
            this.txt_Qrcode.Visible = false;
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.reportViewer1);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 78);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(803, 403);
            this.pnl_center.TabIndex = 0;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.BarcodeBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(803, 403);
            this.reportViewer1.TabIndex = 127;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 481);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(803, 31);
            this.pnl_buttom.TabIndex = 1;
            // 
            // barcode1
            // 
            this.barcode1.DataSetName = "barcode";
            this.barcode1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // frm_barcode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 512);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_barcode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Barcode";
            this.Load += new System.EventHandler(this.frm_barcode_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BarcodeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barcode)).EndInit();
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_sal)).EndInit();
            this.pnl_img.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pic_bar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Qr)).EndInit();
            this.pnl_center.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.barcode1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Button btn_setting;
        private System.Windows.Forms.Label lbl_qrcode;
        private System.Windows.Forms.Label lbl_barcode;
        private System.Windows.Forms.PictureBox pic_bar;
        public System.Windows.Forms.TextBox txt_Qrcode;
        public System.Windows.Forms.TextBox txt_Barcode;
        private System.Windows.Forms.PictureBox pic_Qr;
        private System.Windows.Forms.Panel pnl_img;
        private System.Windows.Forms.DataGridView dgv_sal;
        private barcode barcode1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource BarcodeBindingSource;
        private barcode barcode;
        private System.Windows.Forms.Button btn_Qrcode;
        private System.Windows.Forms.Button btn_barcod;
    }
}