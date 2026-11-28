namespace Manishee
{
    partial class frm_chart_settings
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.cmb_yaxis = new System.Windows.Forms.ComboBox();
            this.lbl_yaxis = new System.Windows.Forms.Label();
            this.cmb_charttype = new System.Windows.Forms.ComboBox();
            this.lbl_charttype = new System.Windows.Forms.Label();
            this.pnl_top.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(351, 45);
            this.pnl_top.TabIndex = 0;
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
            this.btn_close.Location = new System.Drawing.Point(264, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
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
            this.btn_save.Location = new System.Drawing.Point(173, 12);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(85, 29);
            this.btn_save.TabIndex = 88;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "      &Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_body.Controls.Add(this.cmb_yaxis);
            this.pnl_body.Controls.Add(this.lbl_yaxis);
            this.pnl_body.Controls.Add(this.cmb_charttype);
            this.pnl_body.Controls.Add(this.lbl_charttype);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 45);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(351, 143);
            this.pnl_body.TabIndex = 1;
            // 
            // cmb_yaxis
            // 
            this.cmb_yaxis.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_yaxis.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_yaxis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_yaxis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_yaxis.FormattingEnabled = true;
            this.cmb_yaxis.Location = new System.Drawing.Point(92, 54);
            this.cmb_yaxis.Name = "cmb_yaxis";
            this.cmb_yaxis.Size = new System.Drawing.Size(237, 23);
            this.cmb_yaxis.TabIndex = 107;
            this.cmb_yaxis.Visible = false;
            // 
            // lbl_yaxis
            // 
            this.lbl_yaxis.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_yaxis.AutoSize = true;
            this.lbl_yaxis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_yaxis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_yaxis.Location = new System.Drawing.Point(12, 57);
            this.lbl_yaxis.Name = "lbl_yaxis";
            this.lbl_yaxis.Size = new System.Drawing.Size(38, 15);
            this.lbl_yaxis.TabIndex = 108;
            this.lbl_yaxis.Text = "Y axis";
            this.lbl_yaxis.Visible = false;
            // 
            // cmb_charttype
            // 
            this.cmb_charttype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_charttype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_charttype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_charttype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_charttype.FormattingEnabled = true;
            this.cmb_charttype.Location = new System.Drawing.Point(92, 16);
            this.cmb_charttype.Name = "cmb_charttype";
            this.cmb_charttype.Size = new System.Drawing.Size(237, 23);
            this.cmb_charttype.TabIndex = 105;
            // 
            // lbl_charttype
            // 
            this.lbl_charttype.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_charttype.AutoSize = true;
            this.lbl_charttype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_charttype.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_charttype.Location = new System.Drawing.Point(12, 19);
            this.lbl_charttype.Name = "lbl_charttype";
            this.lbl_charttype.Size = new System.Drawing.Size(66, 15);
            this.lbl_charttype.TabIndex = 106;
            this.lbl_charttype.Text = "Chart Type";
            // 
            // frm_chart_settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(351, 188);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_chart_settings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frm_chart_settings";
            this.Load += new System.EventHandler(this.frm_chart_settings_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.ComboBox cmb_charttype;
        private System.Windows.Forms.Label lbl_charttype;
        private System.Windows.Forms.ComboBox cmb_yaxis;
        private System.Windows.Forms.Label lbl_yaxis;
    }
}