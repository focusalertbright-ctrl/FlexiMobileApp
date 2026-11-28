namespace Manishee
{
    partial class AboutBox1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutBox1));
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.lbl_productname = new System.Windows.Forms.Label();
            this.lbl_version = new System.Windows.Forms.Label();
            this.lbl_copyright = new System.Windows.Forms.Label();
            this.lbl_releasedate = new System.Windows.Forms.Label();
            this.txt_description = new System.Windows.Forms.TextBox();
            this.btn_license = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67F));
            this.tableLayoutPanel.Controls.Add(this.logoPictureBox, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.lbl_productname, 1, 0);
            this.tableLayoutPanel.Controls.Add(this.lbl_version, 1, 1);
            this.tableLayoutPanel.Controls.Add(this.lbl_copyright, 1, 2);
            this.tableLayoutPanel.Controls.Add(this.lbl_releasedate, 1, 3);
            this.tableLayoutPanel.Controls.Add(this.txt_description, 1, 4);
            this.tableLayoutPanel.Controls.Add(this.btn_license, 1, 5);
            this.tableLayoutPanel.Controls.Add(this.btn_cancel, 1, 6);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(12, 11);
            this.tableLayoutPanel.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowCount = 7;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.286748F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.286748F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.286748F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.286748F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.55401F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.756098F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.407665F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(743, 353);
            this.tableLayoutPanel.TabIndex = 0;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.BackgroundImage = global::Manishee.Properties.Resources.Manishee_for_Billing_logo_2;
            this.logoPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.logoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logoPictureBox.Location = new System.Drawing.Point(4, 4);
            this.logoPictureBox.Margin = new System.Windows.Forms.Padding(4);
            this.logoPictureBox.Name = "logoPictureBox";
            this.tableLayoutPanel.SetRowSpan(this.logoPictureBox, 6);
            this.logoPictureBox.Size = new System.Drawing.Size(237, 307);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.logoPictureBox.TabIndex = 12;
            this.logoPictureBox.TabStop = false;
            // 
            // lbl_productname
            // 
            this.lbl_productname.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_productname.Location = new System.Drawing.Point(253, 0);
            this.lbl_productname.Margin = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.lbl_productname.MaximumSize = new System.Drawing.Size(0, 21);
            this.lbl_productname.Name = "lbl_productname";
            this.lbl_productname.Size = new System.Drawing.Size(486, 21);
            this.lbl_productname.TabIndex = 19;
            this.lbl_productname.Text = "Manishee";
            this.lbl_productname.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_version
            // 
            this.lbl_version.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_version.Location = new System.Drawing.Point(253, 32);
            this.lbl_version.Margin = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.lbl_version.MaximumSize = new System.Drawing.Size(0, 21);
            this.lbl_version.Name = "lbl_version";
            this.lbl_version.Size = new System.Drawing.Size(486, 21);
            this.lbl_version.TabIndex = 0;
            this.lbl_version.Text = "Version 1.1";
            this.lbl_version.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_copyright
            // 
            this.lbl_copyright.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_copyright.Location = new System.Drawing.Point(253, 64);
            this.lbl_copyright.Margin = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.lbl_copyright.MaximumSize = new System.Drawing.Size(0, 21);
            this.lbl_copyright.Name = "lbl_copyright";
            this.lbl_copyright.Size = new System.Drawing.Size(486, 21);
            this.lbl_copyright.TabIndex = 21;
            this.lbl_copyright.Text = "Copyright © 2026 Tera ERP Solutions";
            this.lbl_copyright.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_releasedate
            // 
            this.lbl_releasedate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_releasedate.Location = new System.Drawing.Point(253, 96);
            this.lbl_releasedate.Margin = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.lbl_releasedate.MaximumSize = new System.Drawing.Size(0, 21);
            this.lbl_releasedate.Name = "lbl_releasedate";
            this.lbl_releasedate.Size = new System.Drawing.Size(486, 21);
            this.lbl_releasedate.TabIndex = 22;
            this.lbl_releasedate.Text = "Release Date";
            this.lbl_releasedate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_description
            // 
            this.txt_description.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_description.Location = new System.Drawing.Point(253, 132);
            this.txt_description.Margin = new System.Windows.Forms.Padding(8, 4, 4, 4);
            this.txt_description.Multiline = true;
            this.txt_description.Name = "txt_description";
            this.txt_description.ReadOnly = true;
            this.txt_description.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txt_description.Size = new System.Drawing.Size(486, 145);
            this.txt_description.TabIndex = 23;
            this.txt_description.TabStop = false;
            this.txt_description.Text = resources.GetString("txt_description.Text");
            // 
            // btn_license
            // 
            this.btn_license.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_license.Location = new System.Drawing.Point(639, 285);
            this.btn_license.Margin = new System.Windows.Forms.Padding(4);
            this.btn_license.Name = "btn_license";
            this.btn_license.Size = new System.Drawing.Size(100, 26);
            this.btn_license.TabIndex = 25;
            this.btn_license.Text = "&License";
            this.btn_license.Click += new System.EventHandler(this.btn_license_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_cancel.Location = new System.Drawing.Point(639, 322);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(4);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(100, 27);
            this.btn_cancel.TabIndex = 26;
            this.btn_cancel.Text = "&Cancel";
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // AboutBox1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(767, 375);
            this.Controls.Add(this.tableLayoutPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutBox1";
            this.Padding = new System.Windows.Forms.Padding(12, 11, 12, 11);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "License Details";
            this.Load += new System.EventHandler(this.AboutBox1_Load);
            this.tableLayoutPanel.ResumeLayout(false);
            this.tableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Label lbl_productname;
        private System.Windows.Forms.Label lbl_version;
        private System.Windows.Forms.Label lbl_copyright;
        private System.Windows.Forms.Label lbl_releasedate;
        private System.Windows.Forms.TextBox txt_description;
        private System.Windows.Forms.Button btn_license;
        private System.Windows.Forms.Button btn_cancel;
    }
}
