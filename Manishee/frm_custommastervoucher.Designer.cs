namespace Manishee
{
    partial class frm_custommastervoucher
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnl_head = new System.Windows.Forms.Panel();
            this.lbl_filedname = new System.Windows.Forms.Label();
            this.lbl_voucherindex = new System.Windows.Forms.Label();
            this.lbl_colname = new System.Windows.Forms.Label();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.lbl_master = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.dgv_custom = new System.Windows.Forms.DataGridView();
            this.SNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.itemname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.View = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.masterid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_head.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_custom)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_head.Controls.Add(this.lbl_filedname);
            this.pnl_head.Controls.Add(this.lbl_voucherindex);
            this.pnl_head.Controls.Add(this.lbl_colname);
            this.pnl_head.Controls.Add(this.btn_save);
            this.pnl_head.Controls.Add(this.btn_close);
            this.pnl_head.Controls.Add(this.lbl_master);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(495, 42);
            this.pnl_head.TabIndex = 0;
            // 
            // lbl_filedname
            // 
            this.lbl_filedname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_filedname.AutoSize = true;
            this.lbl_filedname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_filedname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_filedname.Location = new System.Drawing.Point(109, 14);
            this.lbl_filedname.Name = "lbl_filedname";
            this.lbl_filedname.Size = new System.Drawing.Size(0, 15);
            this.lbl_filedname.TabIndex = 44;
            // 
            // lbl_voucherindex
            // 
            this.lbl_voucherindex.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_voucherindex.AutoSize = true;
            this.lbl_voucherindex.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_voucherindex.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_voucherindex.Location = new System.Drawing.Point(247, 14);
            this.lbl_voucherindex.Name = "lbl_voucherindex";
            this.lbl_voucherindex.Size = new System.Drawing.Size(0, 15);
            this.lbl_voucherindex.TabIndex = 43;
            this.lbl_voucherindex.Visible = false;
            // 
            // lbl_colname
            // 
            this.lbl_colname.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_colname.AutoSize = true;
            this.lbl_colname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_colname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_colname.Location = new System.Drawing.Point(193, 14);
            this.lbl_colname.Name = "lbl_colname";
            this.lbl_colname.Size = new System.Drawing.Size(0, 15);
            this.lbl_colname.TabIndex = 42;
            this.lbl_colname.Visible = false;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(340, 10);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(61, 22);
            this.btn_save.TabIndex = 41;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "&Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(422, 10);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(61, 22);
            this.btn_close.TabIndex = 40;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // lbl_master
            // 
            this.lbl_master.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_master.AutoSize = true;
            this.lbl_master.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_master.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_master.Location = new System.Drawing.Point(12, 14);
            this.lbl_master.Name = "lbl_master";
            this.lbl_master.Size = new System.Drawing.Size(56, 15);
            this.lbl_master.TabIndex = 36;
            this.lbl_master.Text = "Item List";
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.dgv_custom);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 42);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(495, 357);
            this.pnl_body.TabIndex = 1;
            // 
            // dgv_custom
            // 
            this.dgv_custom.AllowUserToAddRows = false;
            this.dgv_custom.AllowUserToDeleteRows = false;
            this.dgv_custom.AllowUserToResizeColumns = false;
            this.dgv_custom.AllowUserToResizeRows = false;
            this.dgv_custom.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.dgv_custom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_custom.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_custom.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_custom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_custom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNo,
            this.itemname,
            this.View,
            this.masterid});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_custom.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_custom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_custom.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_custom.EnableHeadersVisualStyles = false;
            this.dgv_custom.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_custom.Location = new System.Drawing.Point(0, 0);
            this.dgv_custom.MultiSelect = false;
            this.dgv_custom.Name = "dgv_custom";
            this.dgv_custom.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_custom.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_custom.RowHeadersVisible = false;
            this.dgv_custom.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_custom.Size = new System.Drawing.Size(495, 357);
            this.dgv_custom.TabIndex = 75;
            this.dgv_custom.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_custom_CellContentClick);
            this.dgv_custom.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_custom_CellEndEdit);
            // 
            // SNo
            // 
            this.SNo.HeaderText = "SNo";
            this.SNo.Name = "SNo";
            this.SNo.ReadOnly = true;
            this.SNo.Width = 40;
            // 
            // itemname
            // 
            this.itemname.HeaderText = "Item Name";
            this.itemname.MaxInputLength = 100;
            this.itemname.Name = "itemname";
            this.itemname.Width = 200;
            // 
            // View
            // 
            this.View.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.View.HeaderText = "Item View";
            this.View.Items.AddRange(new object[] {
            "Normal",
            "Hidden"});
            this.View.Name = "View";
            this.View.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.View.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.View.Width = 150;
            // 
            // masterid
            // 
            this.masterid.HeaderText = "mid";
            this.masterid.Name = "masterid";
            this.masterid.ReadOnly = true;
            this.masterid.Visible = false;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // frm_custommastervoucher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(495, 399);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_custommastervoucher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_custommaster";
            this.Load += new System.EventHandler(this.frm_custommaster_Load);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_custom)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label lbl_master;
        private System.Windows.Forms.DataGridView dgv_custom;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Label lbl_voucherindex;
        private System.Windows.Forms.Label lbl_colname;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn itemname;
        private System.Windows.Forms.DataGridViewComboBoxColumn View;
        private System.Windows.Forms.DataGridViewTextBoxColumn masterid;
        private System.Windows.Forms.Label lbl_filedname;
    }
}