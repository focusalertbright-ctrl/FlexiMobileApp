namespace Manishee
{
    partial class frm_billadjust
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
            this.lbl_billadjust = new System.Windows.Forms.Label();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.txt_ref = new System.Windows.Forms.TextBox();
            this.txt_refid = new System.Windows.Forms.TextBox();
            this.txt_duedate = new System.Windows.Forms.TextBox();
            this.txt_amount = new System.Windows.Forms.TextBox();
            this.txt_costid = new System.Windows.Forms.TextBox();
            this.txt_accid = new System.Windows.Forms.TextBox();
            this.txt_date = new System.Windows.Forms.TextBox();
            this.lbl_duedate = new System.Windows.Forms.Label();
            this.lbl_amount = new System.Windows.Forms.Label();
            this.lbl_costid = new System.Windows.Forms.Label();
            this.lbl_accid = new System.Windows.Forms.Label();
            this.lbl_date = new System.Windows.Forms.Label();
            this.lbl_ref = new System.Windows.Forms.Label();
            this.lbl_refid = new System.Windows.Forms.Label();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.dgv_billadjust = new System.Windows.Forms.DataGridView();
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_billadjust)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.lbl_billadjust);
            this.pnl_top.Controls.Add(this.btn_delete);
            this.pnl_top.Controls.Add(this.btn_update);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1476, 100);
            this.pnl_top.TabIndex = 1;
            // 
            // lbl_billadjust
            // 
            this.lbl_billadjust.AutoSize = true;
            this.lbl_billadjust.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_billadjust.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_billadjust.Location = new System.Drawing.Point(27, 29);
            this.lbl_billadjust.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_billadjust.Name = "lbl_billadjust";
            this.lbl_billadjust.Size = new System.Drawing.Size(110, 28);
            this.lbl_billadjust.TabIndex = 23;
            this.lbl_billadjust.Text = "Bill Adjust";
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(1229, 34);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(75, 23);
            this.btn_delete.TabIndex = 3;
            this.btn_delete.Text = "Delete";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.Location = new System.Drawing.Point(1108, 34);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(75, 23);
            this.btn_update.TabIndex = 2;
            this.btn_update.Text = "Update";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(996, 34);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(75, 23);
            this.btn_save.TabIndex = 0;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.dgv_billadjust);
            this.pnl_center.Controls.Add(this.txt_ref);
            this.pnl_center.Controls.Add(this.txt_refid);
            this.pnl_center.Controls.Add(this.txt_duedate);
            this.pnl_center.Controls.Add(this.txt_amount);
            this.pnl_center.Controls.Add(this.txt_costid);
            this.pnl_center.Controls.Add(this.txt_accid);
            this.pnl_center.Controls.Add(this.txt_date);
            this.pnl_center.Controls.Add(this.lbl_duedate);
            this.pnl_center.Controls.Add(this.lbl_amount);
            this.pnl_center.Controls.Add(this.lbl_costid);
            this.pnl_center.Controls.Add(this.lbl_accid);
            this.pnl_center.Controls.Add(this.lbl_date);
            this.pnl_center.Controls.Add(this.lbl_ref);
            this.pnl_center.Controls.Add(this.lbl_refid);
            this.pnl_center.Controls.Add(this.pnl_buttom);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 100);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1476, 459);
            this.pnl_center.TabIndex = 4;
            // 
            // txt_ref
            // 
            this.txt_ref.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ref.Location = new System.Drawing.Point(324, 125);
            this.txt_ref.Margin = new System.Windows.Forms.Padding(4);
            this.txt_ref.MaxLength = 100;
            this.txt_ref.Name = "txt_ref";
            this.txt_ref.Size = new System.Drawing.Size(365, 27);
            this.txt_ref.TabIndex = 123;
            // 
            // txt_refid
            // 
            this.txt_refid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_refid.Location = new System.Drawing.Point(324, 56);
            this.txt_refid.Margin = new System.Windows.Forms.Padding(4);
            this.txt_refid.MaxLength = 100;
            this.txt_refid.Name = "txt_refid";
            this.txt_refid.Size = new System.Drawing.Size(365, 27);
            this.txt_refid.TabIndex = 122;
            // 
            // txt_duedate
            // 
            this.txt_duedate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_duedate.Location = new System.Drawing.Point(963, 185);
            this.txt_duedate.Margin = new System.Windows.Forms.Padding(4);
            this.txt_duedate.MaxLength = 100;
            this.txt_duedate.Name = "txt_duedate";
            this.txt_duedate.Size = new System.Drawing.Size(365, 27);
            this.txt_duedate.TabIndex = 121;
            // 
            // txt_amount
            // 
            this.txt_amount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_amount.Location = new System.Drawing.Point(963, 122);
            this.txt_amount.Margin = new System.Windows.Forms.Padding(4);
            this.txt_amount.MaxLength = 100;
            this.txt_amount.Name = "txt_amount";
            this.txt_amount.Size = new System.Drawing.Size(365, 27);
            this.txt_amount.TabIndex = 120;
            // 
            // txt_costid
            // 
            this.txt_costid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_costid.Location = new System.Drawing.Point(963, 56);
            this.txt_costid.Margin = new System.Windows.Forms.Padding(4);
            this.txt_costid.MaxLength = 100;
            this.txt_costid.Name = "txt_costid";
            this.txt_costid.Size = new System.Drawing.Size(365, 27);
            this.txt_costid.TabIndex = 119;
            // 
            // txt_accid
            // 
            this.txt_accid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_accid.Location = new System.Drawing.Point(324, 245);
            this.txt_accid.Margin = new System.Windows.Forms.Padding(4);
            this.txt_accid.MaxLength = 100;
            this.txt_accid.Name = "txt_accid";
            this.txt_accid.Size = new System.Drawing.Size(365, 27);
            this.txt_accid.TabIndex = 118;
            // 
            // txt_date
            // 
            this.txt_date.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_date.Location = new System.Drawing.Point(324, 181);
            this.txt_date.Margin = new System.Windows.Forms.Padding(4);
            this.txt_date.MaxLength = 100;
            this.txt_date.Name = "txt_date";
            this.txt_date.Size = new System.Drawing.Size(365, 27);
            this.txt_date.TabIndex = 115;
            // 
            // lbl_duedate
            // 
            this.lbl_duedate.AutoSize = true;
            this.lbl_duedate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_duedate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_duedate.Location = new System.Drawing.Point(735, 177);
            this.lbl_duedate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_duedate.Name = "lbl_duedate";
            this.lbl_duedate.Size = new System.Drawing.Size(95, 28);
            this.lbl_duedate.TabIndex = 113;
            this.lbl_duedate.Text = "DueDate";
            // 
            // lbl_amount
            // 
            this.lbl_amount.AutoSize = true;
            this.lbl_amount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_amount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_amount.Location = new System.Drawing.Point(735, 118);
            this.lbl_amount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_amount.Name = "lbl_amount";
            this.lbl_amount.Size = new System.Drawing.Size(88, 28);
            this.lbl_amount.TabIndex = 112;
            this.lbl_amount.Text = "Amount";
            // 
            // lbl_costid
            // 
            this.lbl_costid.AutoSize = true;
            this.lbl_costid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_costid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_costid.Location = new System.Drawing.Point(735, 52);
            this.lbl_costid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_costid.Name = "lbl_costid";
            this.lbl_costid.Size = new System.Drawing.Size(71, 28);
            this.lbl_costid.TabIndex = 111;
            this.lbl_costid.Text = "CostId";
            // 
            // lbl_accid
            // 
            this.lbl_accid.AutoSize = true;
            this.lbl_accid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_accid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_accid.Location = new System.Drawing.Point(118, 241);
            this.lbl_accid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_accid.Name = "lbl_accid";
            this.lbl_accid.Size = new System.Drawing.Size(64, 28);
            this.lbl_accid.TabIndex = 110;
            this.lbl_accid.Text = "Accid";
            // 
            // lbl_date
            // 
            this.lbl_date.AutoSize = true;
            this.lbl_date.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_date.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_date.Location = new System.Drawing.Point(118, 181);
            this.lbl_date.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_date.Name = "lbl_date";
            this.lbl_date.Size = new System.Drawing.Size(57, 28);
            this.lbl_date.TabIndex = 109;
            this.lbl_date.Text = "Date";
            // 
            // lbl_ref
            // 
            this.lbl_ref.AutoSize = true;
            this.lbl_ref.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ref.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_ref.Location = new System.Drawing.Point(118, 121);
            this.lbl_ref.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_ref.Name = "lbl_ref";
            this.lbl_ref.Size = new System.Drawing.Size(44, 28);
            this.lbl_ref.TabIndex = 108;
            this.lbl_ref.Text = "Ref";
            // 
            // lbl_refid
            // 
            this.lbl_refid.AutoSize = true;
            this.lbl_refid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_refid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_refid.Location = new System.Drawing.Point(118, 52);
            this.lbl_refid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_refid.Name = "lbl_refid";
            this.lbl_refid.Size = new System.Drawing.Size(62, 28);
            this.lbl_refid.TabIndex = 107;
            this.lbl_refid.Text = "RefId";
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 427);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1476, 32);
            this.pnl_buttom.TabIndex = 3;
            // 
            // dgv_billadjust
            // 
            this.dgv_billadjust.AllowUserToAddRows = false;
            this.dgv_billadjust.AllowUserToResizeColumns = false;
            this.dgv_billadjust.AllowUserToResizeRows = false;
            this.dgv_billadjust.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_billadjust.BackgroundColor = System.Drawing.Color.White;
            this.dgv_billadjust.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_billadjust.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_billadjust.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_billadjust.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_billadjust.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_billadjust.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_billadjust.EnableHeadersVisualStyles = false;
            this.dgv_billadjust.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_billadjust.Location = new System.Drawing.Point(32, 280);
            this.dgv_billadjust.Margin = new System.Windows.Forms.Padding(4);
            this.dgv_billadjust.MultiSelect = false;
            this.dgv_billadjust.Name = "dgv_billadjust";
            this.dgv_billadjust.ReadOnly = true;
            this.dgv_billadjust.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_billadjust.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_billadjust.RowHeadersVisible = false;
            this.dgv_billadjust.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_billadjust.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_billadjust.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_billadjust.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_billadjust.Size = new System.Drawing.Size(1432, 150);
            this.dgv_billadjust.TabIndex = 124;
            this.dgv_billadjust.TabStop = false;
            this.dgv_billadjust.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_billadjust_CellClick);
            // 
            // frm_billadjust
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1476, 559);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.Name = "frm_billadjust";
            this.Text = "frm_billadjust";
            this.Load += new System.EventHandler(this.frm_billadjust_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_billadjust)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.Panel pnl_buttom;
        private System.Windows.Forms.Label lbl_billadjust;
        public System.Windows.Forms.TextBox txt_refid;
        public System.Windows.Forms.TextBox txt_duedate;
        public System.Windows.Forms.TextBox txt_amount;
        public System.Windows.Forms.TextBox txt_costid;
        public System.Windows.Forms.TextBox txt_accid;
        public System.Windows.Forms.TextBox txt_date;
        private System.Windows.Forms.Label lbl_duedate;
        private System.Windows.Forms.Label lbl_amount;
        private System.Windows.Forms.Label lbl_costid;
        private System.Windows.Forms.Label lbl_accid;
        private System.Windows.Forms.Label lbl_date;
        private System.Windows.Forms.Label lbl_ref;
        private System.Windows.Forms.Label lbl_refid;
        public System.Windows.Forms.TextBox txt_ref;
        private System.Windows.Forms.DataGridView dgv_billadjust;
    }
}