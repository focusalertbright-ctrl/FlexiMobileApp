namespace Manishee
{
    partial class frm_Serialnotrack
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Serialnotrack));
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.txt_totquantity = new System.Windows.Forms.TextBox();
            this.lab_tquantity = new System.Windows.Forms.Label();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_ok = new System.Windows.Forms.Button();
            this.btn_clear = new System.Windows.Forms.Button();
            this.pnl_header = new System.Windows.Forms.Panel();
            this.txt_serialid = new System.Windows.Forms.TextBox();
            this.lbl_serialnotrack = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.btn_click = new System.Windows.Forms.Button();
            this.txt_nofitems = new System.Windows.Forms.TextBox();
            this.txt_aliasno = new System.Windows.Forms.TextBox();
            this.txt_serialno = new System.Windows.Forms.TextBox();
            this.txt_quantity = new System.Windows.Forms.TextBox();
            this.lab_numberofitems = new System.Windows.Forms.Label();
            this.lab_quantity = new System.Windows.Forms.Label();
            this.lab_aliasno = new System.Windows.Forms.Label();
            this.lab_serialno = new System.Windows.Forms.Label();
            this.dgv_serialnotrack = new System.Windows.Forms.DataGridView();
            this.pnl_buttom.SuspendLayout();
            this.pnl_header.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_serialnotrack)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Controls.Add(this.txt_totquantity);
            this.pnl_buttom.Controls.Add(this.lab_tquantity);
            this.pnl_buttom.Controls.Add(this.btn_cancel);
            this.pnl_buttom.Controls.Add(this.btn_ok);
            this.pnl_buttom.Controls.Add(this.btn_clear);
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 556);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1163, 52);
            this.pnl_buttom.TabIndex = 44;
            // 
            // txt_totquantity
            // 
            this.txt_totquantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_totquantity.Location = new System.Drawing.Point(158, 9);
            this.txt_totquantity.MaxLength = 100;
            this.txt_totquantity.Name = "txt_totquantity";
            this.txt_totquantity.ReadOnly = true;
            this.txt_totquantity.Size = new System.Drawing.Size(188, 23);
            this.txt_totquantity.TabIndex = 209;
            this.txt_totquantity.TextChanged += new System.EventHandler(this.txt_totquantity_TextChanged);
            // 
            // lab_tquantity
            // 
            this.lab_tquantity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lab_tquantity.AutoSize = true;
            this.lab_tquantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_tquantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lab_tquantity.Location = new System.Drawing.Point(64, 12);
            this.lab_tquantity.Name = "lab_tquantity";
            this.lab_tquantity.Size = new System.Drawing.Size(88, 15);
            this.lab_tquantity.TabIndex = 95;
            this.lab_tquantity.Text = "Total Quantity:";
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_cancel.Location = new System.Drawing.Point(696, 11);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_cancel.Size = new System.Drawing.Size(85, 29);
            this.btn_cancel.TabIndex = 94;
            this.btn_cancel.TabStop = false;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.White;
            this.btn_ok.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_ok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_ok.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_ok.Location = new System.Drawing.Point(587, 11);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_ok.Size = new System.Drawing.Size(85, 29);
            this.btn_ok.TabIndex = 93;
            this.btn_ok.TabStop = false;
            this.btn_ok.Text = "OK";
            this.btn_ok.UseVisualStyleBackColor = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // btn_clear
            // 
            this.btn_clear.BackColor = System.Drawing.Color.White;
            this.btn_clear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_clear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_clear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_clear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_clear.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_clear.Location = new System.Drawing.Point(478, 11);
            this.btn_clear.Name = "btn_clear";
            this.btn_clear.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_clear.Size = new System.Drawing.Size(85, 29);
            this.btn_clear.TabIndex = 92;
            this.btn_clear.TabStop = false;
            this.btn_clear.Text = "Clear";
            this.btn_clear.UseVisualStyleBackColor = false;
            this.btn_clear.Click += new System.EventHandler(this.btn_clear_Click);
            // 
            // pnl_header
            // 
            this.pnl_header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_header.Controls.Add(this.txt_serialid);
            this.pnl_header.Controls.Add(this.lbl_serialnotrack);
            this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_header.Location = new System.Drawing.Point(0, 0);
            this.pnl_header.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_header.Name = "pnl_header";
            this.pnl_header.Size = new System.Drawing.Size(1163, 52);
            this.pnl_header.TabIndex = 45;
            // 
            // txt_serialid
            // 
            this.txt_serialid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_serialid.Location = new System.Drawing.Point(196, 11);
            this.txt_serialid.MaxLength = 100;
            this.txt_serialid.Name = "txt_serialid";
            this.txt_serialid.Size = new System.Drawing.Size(37, 23);
            this.txt_serialid.TabIndex = 126;
            this.txt_serialid.Visible = false;
            // 
            // lbl_serialnotrack
            // 
            this.lbl_serialnotrack.AutoSize = true;
            this.lbl_serialnotrack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_serialnotrack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_serialnotrack.Location = new System.Drawing.Point(32, 9);
            this.lbl_serialnotrack.Name = "lbl_serialnotrack";
            this.lbl_serialnotrack.Size = new System.Drawing.Size(145, 21);
            this.lbl_serialnotrack.TabIndex = 1;
            this.lbl_serialnotrack.Text = "SerialNo Tracking";
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_body.Controls.Add(this.btn_click);
            this.pnl_body.Controls.Add(this.txt_nofitems);
            this.pnl_body.Controls.Add(this.txt_aliasno);
            this.pnl_body.Controls.Add(this.txt_serialno);
            this.pnl_body.Controls.Add(this.txt_quantity);
            this.pnl_body.Controls.Add(this.lab_numberofitems);
            this.pnl_body.Controls.Add(this.lab_quantity);
            this.pnl_body.Controls.Add(this.lab_aliasno);
            this.pnl_body.Controls.Add(this.lab_serialno);
            this.pnl_body.Controls.Add(this.dgv_serialnotrack);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 52);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1163, 504);
            this.pnl_body.TabIndex = 46;
            // 
            // btn_click
            // 
            this.btn_click.BackColor = System.Drawing.Color.White;
            this.btn_click.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_click.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_click.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_click.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_click.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_click.Location = new System.Drawing.Point(865, 50);
            this.btn_click.Name = "btn_click";
            this.btn_click.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_click.Size = new System.Drawing.Size(59, 23);
            this.btn_click.TabIndex = 212;
            this.btn_click.Text = "&Select";
            this.btn_click.UseVisualStyleBackColor = false;
            this.btn_click.Click += new System.EventHandler(this.btn_click_Click);
            // 
            // txt_nofitems
            // 
            this.txt_nofitems.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nofitems.Location = new System.Drawing.Point(964, 52);
            this.txt_nofitems.MaxLength = 100;
            this.txt_nofitems.Name = "txt_nofitems";
            this.txt_nofitems.ReadOnly = true;
            this.txt_nofitems.Size = new System.Drawing.Size(161, 23);
            this.txt_nofitems.TabIndex = 211;
            // 
            // txt_aliasno
            // 
            this.txt_aliasno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_aliasno.Location = new System.Drawing.Point(266, 52);
            this.txt_aliasno.MaxLength = 100;
            this.txt_aliasno.Name = "txt_aliasno";
            this.txt_aliasno.Size = new System.Drawing.Size(188, 23);
            this.txt_aliasno.TabIndex = 210;
            this.txt_aliasno.TextChanged += new System.EventHandler(this.txt_aliasno_TextChanged);
            this.txt_aliasno.Leave += new System.EventHandler(this.txt_aliasno_Leave);
            // 
            // txt_serialno
            // 
            this.txt_serialno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_serialno.Location = new System.Drawing.Point(36, 52);
            this.txt_serialno.MaxLength = 100;
            this.txt_serialno.Name = "txt_serialno";
            this.txt_serialno.Size = new System.Drawing.Size(188, 23);
            this.txt_serialno.TabIndex = 209;
            this.txt_serialno.TextChanged += new System.EventHandler(this.txt_serialno_TextChanged);
            this.txt_serialno.Enter += new System.EventHandler(this.txt_serialno_Enter_1);
            this.txt_serialno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_serialno_KeyDown);
            this.txt_serialno.Leave += new System.EventHandler(this.txt_serialno_Leave);
            // 
            // txt_quantity
            // 
            this.txt_quantity.Enabled = false;
            this.txt_quantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_quantity.Location = new System.Drawing.Point(481, 52);
            this.txt_quantity.Name = "txt_quantity";
            this.txt_quantity.ReadOnly = true;
            this.txt_quantity.Size = new System.Drawing.Size(191, 23);
            this.txt_quantity.TabIndex = 23;
            // 
            // lab_numberofitems
            // 
            this.lab_numberofitems.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lab_numberofitems.AutoSize = true;
            this.lab_numberofitems.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_numberofitems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lab_numberofitems.Location = new System.Drawing.Point(961, 21);
            this.lab_numberofitems.Name = "lab_numberofitems";
            this.lab_numberofitems.Size = new System.Drawing.Size(105, 15);
            this.lab_numberofitems.TabIndex = 21;
            this.lab_numberofitems.Text = "Number of items:";
            // 
            // lab_quantity
            // 
            this.lab_quantity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lab_quantity.AutoSize = true;
            this.lab_quantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_quantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lab_quantity.Location = new System.Drawing.Point(478, 21);
            this.lab_quantity.Name = "lab_quantity";
            this.lab_quantity.Size = new System.Drawing.Size(55, 15);
            this.lab_quantity.TabIndex = 20;
            this.lab_quantity.Text = "Quantity";
            // 
            // lab_aliasno
            // 
            this.lab_aliasno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lab_aliasno.AutoSize = true;
            this.lab_aliasno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_aliasno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lab_aliasno.Location = new System.Drawing.Point(265, 21);
            this.lab_aliasno.Name = "lab_aliasno";
            this.lab_aliasno.Size = new System.Drawing.Size(81, 15);
            this.lab_aliasno.TabIndex = 19;
            this.lab_aliasno.Text = "Alias Number";
            // 
            // lab_serialno
            // 
            this.lab_serialno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lab_serialno.AutoSize = true;
            this.lab_serialno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_serialno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lab_serialno.Location = new System.Drawing.Point(33, 21);
            this.lab_serialno.Name = "lab_serialno";
            this.lab_serialno.Size = new System.Drawing.Size(87, 15);
            this.lab_serialno.TabIndex = 17;
            this.lab_serialno.Text = "Serial Number";
            // 
            // dgv_serialnotrack
            // 
            this.dgv_serialnotrack.AllowUserToAddRows = false;
            this.dgv_serialnotrack.AllowUserToResizeColumns = false;
            this.dgv_serialnotrack.AllowUserToResizeRows = false;
            this.dgv_serialnotrack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgv_serialnotrack.BackgroundColor = System.Drawing.Color.White;
            this.dgv_serialnotrack.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_serialnotrack.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_serialnotrack.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_serialnotrack.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_serialnotrack.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_serialnotrack.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_serialnotrack.EnableHeadersVisualStyles = false;
            this.dgv_serialnotrack.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_serialnotrack.Location = new System.Drawing.Point(3, 150);
            this.dgv_serialnotrack.Name = "dgv_serialnotrack";
            this.dgv_serialnotrack.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_serialnotrack.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_serialnotrack.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_serialnotrack.Size = new System.Drawing.Size(1122, 331);
            this.dgv_serialnotrack.TabIndex = 16;
            this.dgv_serialnotrack.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_serialnotrack_CellEndEdit);
            this.dgv_serialnotrack.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_serialnotrack_CellLeave);
            this.dgv_serialnotrack.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_serialnotrack_CellMouseClick);
            this.dgv_serialnotrack.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_serialnotrack_DataError);
            // 
            // frm_Serialnotrack
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 608);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_header);
            this.Controls.Add(this.pnl_buttom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frm_Serialnotrack";
            this.Load += new System.EventHandler(this.frm_Serialnotrack_Load);
            this.Shown += new System.EventHandler(this.frm_Serialnotrack_Shown);
            this.pnl_buttom.ResumeLayout(false);
            this.pnl_buttom.PerformLayout();
            this.pnl_header.ResumeLayout(false);
            this.pnl_header.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_serialnotrack)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Panel pnl_header;
        private System.Windows.Forms.Panel pnl_body;
        public System.Windows.Forms.DataGridView dgv_serialnotrack;
        private System.Windows.Forms.Label lab_serialno;
        private System.Windows.Forms.Label lab_numberofitems;
        private System.Windows.Forms.Label lab_quantity;
        private System.Windows.Forms.Label lab_aliasno;
        private System.Windows.Forms.TextBox txt_quantity;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_ok;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Label lab_tquantity;
        public System.Windows.Forms.TextBox txt_totquantity;
        public System.Windows.Forms.TextBox txt_nofitems;
        public System.Windows.Forms.TextBox txt_aliasno;
        public System.Windows.Forms.TextBox txt_serialno;
        private System.Windows.Forms.Label lbl_serialnotrack;
        public System.Windows.Forms.TextBox txt_serialid;
        private System.Windows.Forms.Button btn_click;
    }
}