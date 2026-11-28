namespace Manishee
{
    partial class frm_gstofflinefilling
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_gstofflinefilling));
            this.lbl_forthemonth = new System.Windows.Forms.Label();
            this.cmb_forthemonth = new System.Windows.Forms.ComboBox();
            this.rd_excel = new System.Windows.Forms.RadioButton();
            this.rd_json = new System.Windows.Forms.RadioButton();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.btn_export = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            this.chk_export = new System.Windows.Forms.CheckBox();
            this.chk_cndndelin = new System.Windows.Forms.CheckBox();
            this.pnl_buttom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_forthemonth
            // 
            this.lbl_forthemonth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_forthemonth.AutoSize = true;
            this.lbl_forthemonth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_forthemonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_forthemonth.Location = new System.Drawing.Point(36, 75);
            this.lbl_forthemonth.Name = "lbl_forthemonth";
            this.lbl_forthemonth.Size = new System.Drawing.Size(87, 15);
            this.lbl_forthemonth.TabIndex = 188;
            this.lbl_forthemonth.Text = "For the Month";
            // 
            // cmb_forthemonth
            // 
            this.cmb_forthemonth.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_forthemonth.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_forthemonth.DropDownWidth = 350;
            this.cmb_forthemonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_forthemonth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_forthemonth.FormattingEnabled = true;
            this.cmb_forthemonth.Location = new System.Drawing.Point(143, 72);
            this.cmb_forthemonth.Name = "cmb_forthemonth";
            this.cmb_forthemonth.Size = new System.Drawing.Size(188, 23);
            this.cmb_forthemonth.TabIndex = 224;
            // 
            // rd_excel
            // 
            this.rd_excel.AutoSize = true;
            this.rd_excel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rd_excel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.rd_excel.Location = new System.Drawing.Point(143, 117);
            this.rd_excel.Name = "rd_excel";
            this.rd_excel.Size = new System.Drawing.Size(54, 19);
            this.rd_excel.TabIndex = 225;
            this.rd_excel.TabStop = true;
            this.rd_excel.Text = "Excel";
            this.rd_excel.UseVisualStyleBackColor = true;
            // 
            // rd_json
            // 
            this.rd_json.AutoSize = true;
            this.rd_json.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rd_json.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.rd_json.Location = new System.Drawing.Point(222, 117);
            this.rd_json.Name = "rd_json";
            this.rd_json.Size = new System.Drawing.Size(55, 19);
            this.rd_json.TabIndex = 226;
            this.rd_json.TabStop = true;
            this.rd_json.Text = "JSON";
            this.rd_json.UseVisualStyleBackColor = true;
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Controls.Add(this.btn_export);
            this.pnl_buttom.Controls.Add(this.btn_save);
            this.pnl_buttom.Controls.Add(this.btn_Close);
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 209);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(450, 52);
            this.pnl_buttom.TabIndex = 227;
            // 
            // btn_export
            // 
            this.btn_export.BackColor = System.Drawing.Color.White;
            this.btn_export.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_export.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_export.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_export.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_export.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_export.Location = new System.Drawing.Point(202, 12);
            this.btn_export.Name = "btn_export";
            this.btn_export.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_export.Size = new System.Drawing.Size(75, 29);
            this.btn_export.TabIndex = 44;
            this.btn_export.Text = "Export";
            this.btn_export.UseVisualStyleBackColor = false;
            this.btn_export.Click += new System.EventHandler(this.btn_export_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(596, 11);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(103, 29);
            this.btn_save.TabIndex = 42;
            this.btn_save.Text = "&Save";
            this.btn_save.UseVisualStyleBackColor = false;
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.Color.White;
            this.btn_Close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Close.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_Close.Location = new System.Drawing.Point(295, 11);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_Close.Size = new System.Drawing.Size(82, 29);
            this.btn_Close.TabIndex = 43;
            this.btn_Close.Text = "&Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // chk_export
            // 
            this.chk_export.AutoSize = true;
            this.chk_export.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_export.Checked = true;
            this.chk_export.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_export.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_export.FlatAppearance.BorderSize = 2;
            this.chk_export.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_export.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_export.ForeColor = System.Drawing.Color.White;
            this.chk_export.Location = new System.Drawing.Point(143, 160);
            this.chk_export.Name = "chk_export";
            this.chk_export.Size = new System.Drawing.Size(176, 19);
            this.chk_export.TabIndex = 228;
            this.chk_export.Text = "Do not Export Product Name";
            this.chk_export.UseVisualStyleBackColor = false;
            // 
            // chk_cndndelin
            // 
            this.chk_cndndelin.AutoSize = true;
            this.chk_cndndelin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chk_cndndelin.Checked = true;
            this.chk_cndndelin.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_cndndelin.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chk_cndndelin.FlatAppearance.BorderSize = 2;
            this.chk_cndndelin.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chk_cndndelin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chk_cndndelin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_cndndelin.ForeColor = System.Drawing.Color.White;
            this.chk_cndndelin.Location = new System.Drawing.Point(25, 26);
            this.chk_cndndelin.Name = "chk_cndndelin";
            this.chk_cndndelin.Size = new System.Drawing.Size(72, 19);
            this.chk_cndndelin.TabIndex = 229;
            this.chk_cndndelin.Text = "Quarterly";
            this.chk_cndndelin.UseVisualStyleBackColor = false;
            // 
            // frm_gstofflinefilling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(450, 261);
            this.Controls.Add(this.chk_cndndelin);
            this.Controls.Add(this.chk_export);
            this.Controls.Add(this.pnl_buttom);
            this.Controls.Add(this.rd_json);
            this.Controls.Add(this.rd_excel);
            this.Controls.Add(this.cmb_forthemonth);
            this.Controls.Add(this.lbl_forthemonth);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_gstofflinefilling";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GST Offline Filling";
            this.Load += new System.EventHandler(this.frm_gstofflinefilling_Load);
            this.pnl_buttom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_forthemonth;
        private System.Windows.Forms.ComboBox cmb_forthemonth;
        private System.Windows.Forms.RadioButton rd_excel;
        private System.Windows.Forms.RadioButton rd_json;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_export;
        private System.Windows.Forms.CheckBox chk_export;
        private System.Windows.Forms.CheckBox chk_cndndelin;
    }
}