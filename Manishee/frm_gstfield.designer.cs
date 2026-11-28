namespace Manishee
{
    partial class frm_gstfield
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_gstfield));
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.txt_masterid = new System.Windows.Forms.TextBox();
            this.cmb_natureofdoc = new System.Windows.Forms.ComboBox();
            this.cmb_btype = new System.Windows.Forms.ComboBox();
            this.cmb_vtype = new System.Windows.Forms.ComboBox();
            this.lbl_ndocument = new System.Windows.Forms.Label();
            this.lbl_bussinestype = new System.Windows.Forms.Label();
            this.lbl_vouchertype = new System.Windows.Forms.Label();
            this.pnl_buttom.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Controls.Add(this.btn_save);
            this.pnl_buttom.Controls.Add(this.btn_cancel);
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 519);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(987, 64);
            this.pnl_buttom.TabIndex = 44;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(648, 14);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_save.Size = new System.Drawing.Size(137, 36);
            this.btn_save.TabIndex = 44;
            this.btn_save.Text = "&Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_cancel.Location = new System.Drawing.Point(801, 14);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btn_cancel.Size = new System.Drawing.Size(137, 36);
            this.btn_cancel.TabIndex = 43;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.txt_masterid);
            this.pnl_center.Controls.Add(this.cmb_natureofdoc);
            this.pnl_center.Controls.Add(this.cmb_btype);
            this.pnl_center.Controls.Add(this.cmb_vtype);
            this.pnl_center.Controls.Add(this.lbl_ndocument);
            this.pnl_center.Controls.Add(this.lbl_bussinestype);
            this.pnl_center.Controls.Add(this.lbl_vouchertype);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 0);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(987, 519);
            this.pnl_center.TabIndex = 45;
            // 
            // txt_masterid
            // 
            this.txt_masterid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_masterid.Location = new System.Drawing.Point(16, 0);
            this.txt_masterid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_masterid.MaxLength = 70;
            this.txt_masterid.Name = "txt_masterid";
            this.txt_masterid.Size = new System.Drawing.Size(52, 27);
            this.txt_masterid.TabIndex = 202;
            this.txt_masterid.Visible = false;
            // 
            // cmb_natureofdoc
            // 
            this.cmb_natureofdoc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_natureofdoc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_natureofdoc.DropDownWidth = 350;
            this.cmb_natureofdoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_natureofdoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_natureofdoc.FormattingEnabled = true;
            this.cmb_natureofdoc.Items.AddRange(new object[] {
            "",
            "Outward Supply",
            "None",
            "Delivery Notes"});
            this.cmb_natureofdoc.Location = new System.Drawing.Point(587, 73);
            this.cmb_natureofdoc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_natureofdoc.Name = "cmb_natureofdoc";
            this.cmb_natureofdoc.Size = new System.Drawing.Size(249, 28);
            this.cmb_natureofdoc.TabIndex = 201;
            // 
            // cmb_btype
            // 
            this.cmb_btype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_btype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_btype.DropDownWidth = 350;
            this.cmb_btype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_btype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_btype.FormattingEnabled = true;
            this.cmb_btype.Items.AddRange(new object[] {
            "",
            "B2B",
            "B2C",
            "EXP"});
            this.cmb_btype.Location = new System.Drawing.Point(295, 73);
            this.cmb_btype.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_btype.Name = "cmb_btype";
            this.cmb_btype.Size = new System.Drawing.Size(249, 28);
            this.cmb_btype.TabIndex = 200;
            // 
            // cmb_vtype
            // 
            this.cmb_vtype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_vtype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_vtype.DropDownWidth = 350;
            this.cmb_vtype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_vtype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_vtype.FormattingEnabled = true;
            this.cmb_vtype.Location = new System.Drawing.Point(4, 73);
            this.cmb_vtype.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmb_vtype.Name = "cmb_vtype";
            this.cmb_vtype.Size = new System.Drawing.Size(249, 28);
            this.cmb_vtype.TabIndex = 199;
            // 
            // lbl_ndocument
            // 
            this.lbl_ndocument.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_ndocument.AutoSize = true;
            this.lbl_ndocument.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ndocument.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_ndocument.Location = new System.Drawing.Point(619, 33);
            this.lbl_ndocument.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_ndocument.Name = "lbl_ndocument";
            this.lbl_ndocument.Size = new System.Drawing.Size(156, 20);
            this.lbl_ndocument.TabIndex = 188;
            this.lbl_ndocument.Text = "Nature Of Document";
            // 
            // lbl_bussinestype
            // 
            this.lbl_bussinestype.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_bussinestype.AutoSize = true;
            this.lbl_bussinestype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bussinestype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_bussinestype.Location = new System.Drawing.Point(351, 33);
            this.lbl_bussinestype.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_bussinestype.Name = "lbl_bussinestype";
            this.lbl_bussinestype.Size = new System.Drawing.Size(107, 20);
            this.lbl_bussinestype.TabIndex = 187;
            this.lbl_bussinestype.Text = "Business Type";
            // 
            // lbl_vouchertype
            // 
            this.lbl_vouchertype.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_vouchertype.AutoSize = true;
            this.lbl_vouchertype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_vouchertype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_vouchertype.Location = new System.Drawing.Point(41, 33);
            this.lbl_vouchertype.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_vouchertype.Name = "lbl_vouchertype";
            this.lbl_vouchertype.Size = new System.Drawing.Size(103, 20);
            this.lbl_vouchertype.TabIndex = 186;
            this.lbl_vouchertype.Text = "Voucher Type";
            // 
            // frm_gstfield
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(987, 583);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_buttom);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frm_gstfield";
            this.Text = "GST Field";
            this.Load += new System.EventHandler(this.frm_gstfield_Load);
            this.pnl_buttom.ResumeLayout(false);
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Label lbl_vouchertype;
        private System.Windows.Forms.Label lbl_ndocument;
        private System.Windows.Forms.Label lbl_bussinestype;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.ComboBox cmb_natureofdoc;
        private System.Windows.Forms.ComboBox cmb_btype;
        private System.Windows.Forms.ComboBox cmb_vtype;
        public System.Windows.Forms.TextBox txt_masterid;
    }
}