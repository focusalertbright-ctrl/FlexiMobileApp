namespace Manishee
{
    partial class frm_serialnotracking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_serialnotracking));
            this.pnl_header = new System.Windows.Forms.Panel();
            this.btn_ok = new System.Windows.Forms.Button();
            this.txt_serialid = new System.Windows.Forms.TextBox();
            this.lbl_serialnotrack = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.chkbx_unselectall = new System.Windows.Forms.CheckBox();
            this.chkb_selectall = new System.Windows.Forms.CheckBox();
            this.txt_serialno = new System.Windows.Forms.TextBox();
            this.dgv_serialnotrack = new System.Windows.Forms.DataGridView();
            this.pnl_header.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_serialnotrack)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_header
            // 
            this.pnl_header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_header.Controls.Add(this.btn_ok);
            this.pnl_header.Controls.Add(this.txt_serialid);
            this.pnl_header.Controls.Add(this.lbl_serialnotrack);
            this.pnl_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_header.Location = new System.Drawing.Point(0, 0);
            this.pnl_header.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_header.Name = "pnl_header";
            this.pnl_header.Size = new System.Drawing.Size(905, 52);
            this.pnl_header.TabIndex = 46;
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.White;
            this.btn_ok.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_ok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_ok.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ok.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_ok.Location = new System.Drawing.Point(776, 12);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_ok.Size = new System.Drawing.Size(59, 23);
            this.btn_ok.TabIndex = 213;
            this.btn_ok.Text = "&OK";
            this.btn_ok.UseVisualStyleBackColor = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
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
            this.pnl_body.Controls.Add(this.chkbx_unselectall);
            this.pnl_body.Controls.Add(this.chkb_selectall);
            this.pnl_body.Controls.Add(this.txt_serialno);
            this.pnl_body.Controls.Add(this.dgv_serialnotrack);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 52);
            this.pnl_body.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(905, 519);
            this.pnl_body.TabIndex = 47;
            // 
            // chkbx_unselectall
            // 
            this.chkbx_unselectall.AutoSize = true;
            this.chkbx_unselectall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chkbx_unselectall.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chkbx_unselectall.FlatAppearance.BorderSize = 2;
            this.chkbx_unselectall.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chkbx_unselectall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkbx_unselectall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbx_unselectall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.chkbx_unselectall.Location = new System.Drawing.Point(403, 31);
            this.chkbx_unselectall.Name = "chkbx_unselectall";
            this.chkbx_unselectall.Size = new System.Drawing.Size(85, 19);
            this.chkbx_unselectall.TabIndex = 211;
            this.chkbx_unselectall.TabStop = false;
            this.chkbx_unselectall.Text = "Unselect All";
            this.chkbx_unselectall.UseVisualStyleBackColor = false;
            this.chkbx_unselectall.CheckedChanged += new System.EventHandler(this.chkbx_unselectall_CheckedChanged);
            // 
            // chkb_selectall
            // 
            this.chkb_selectall.AutoSize = true;
            this.chkb_selectall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.chkb_selectall.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.chkb_selectall.FlatAppearance.BorderSize = 2;
            this.chkb_selectall.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.chkb_selectall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkb_selectall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkb_selectall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.chkb_selectall.Location = new System.Drawing.Point(305, 31);
            this.chkb_selectall.Name = "chkb_selectall";
            this.chkb_selectall.Size = new System.Drawing.Size(71, 19);
            this.chkb_selectall.TabIndex = 210;
            this.chkb_selectall.TabStop = false;
            this.chkb_selectall.Text = "Select All";
            this.chkb_selectall.UseVisualStyleBackColor = false;
            this.chkb_selectall.CheckedChanged += new System.EventHandler(this.chkb_selectall_CheckedChanged);
            // 
            // txt_serialno
            // 
            this.txt_serialno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_serialno.Location = new System.Drawing.Point(36, 27);
            this.txt_serialno.MaxLength = 100;
            this.txt_serialno.Name = "txt_serialno";
            this.txt_serialno.Size = new System.Drawing.Size(188, 23);
            this.txt_serialno.TabIndex = 209;
            this.txt_serialno.TextChanged += new System.EventHandler(this.txt_serialno_TextChanged);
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
            this.dgv_serialnotrack.Location = new System.Drawing.Point(6, 97);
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
            this.dgv_serialnotrack.Size = new System.Drawing.Size(899, 346);
            this.dgv_serialnotrack.TabIndex = 16;
            this.dgv_serialnotrack.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_serialnotrack_CellValueChanged);
            this.dgv_serialnotrack.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgv_serialnotrack_CurrentCellDirtyStateChanged);
            // 
            // frm_serialnotracking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(905, 571);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_header);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_serialnotracking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_serialnotracking_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_serialnotracking_FormClosed);
            this.Load += new System.EventHandler(this.frm_serialnotracking_Load);
            this.pnl_header.ResumeLayout(false);
            this.pnl_header.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_serialnotrack)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_header;
        public System.Windows.Forms.TextBox txt_serialid;
        private System.Windows.Forms.Label lbl_serialnotrack;
        private System.Windows.Forms.Panel pnl_body;
        public System.Windows.Forms.TextBox txt_serialno;
        public System.Windows.Forms.DataGridView dgv_serialnotrack;
        private System.Windows.Forms.CheckBox chkbx_unselectall;
        private System.Windows.Forms.CheckBox chkb_selectall;
        private System.Windows.Forms.Button btn_ok;
    }
}