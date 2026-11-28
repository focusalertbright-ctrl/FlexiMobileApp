namespace Manishee
{
    partial class Frm_billadjustment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_billadjustment));
            this.pnl_top = new System.Windows.Forms.Panel();
            this.txt_decimalpoint = new System.Windows.Forms.TextBox();
            this.lbl_billadjust = new System.Windows.Forms.Label();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.txt_amnt = new System.Windows.Forms.TextBox();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.btn_adjustfifo = new System.Windows.Forms.Button();
            this.btn_pick = new System.Windows.Forms.Button();
            this.txt_drcr = new System.Windows.Forms.TextBox();
            this.dgv_billadjustment = new System.Windows.Forms.DataGridView();
            this.txt_newref = new System.Windows.Forms.TextBox();
            this.txt_onaccnt = new System.Windows.Forms.TextBox();
            this.lbl_onaccnt = new System.Windows.Forms.Label();
            this.lbl_newref = new System.Windows.Forms.Label();
            this.pnl_buttom = new System.Windows.Forms.Panel();
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_billadjustment)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.txt_decimalpoint);
            this.pnl_top.Controls.Add(this.lbl_billadjust);
            this.pnl_top.Controls.Add(this.btn_cancel);
            this.pnl_top.Controls.Add(this.btn_save);
            this.pnl_top.Controls.Add(this.txt_id);
            this.pnl_top.Controls.Add(this.txt_amnt);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1083, 81);
            this.pnl_top.TabIndex = 2;
            // 
            // txt_decimalpoint
            // 
            this.txt_decimalpoint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_decimalpoint.Location = new System.Drawing.Point(602, 28);
            this.txt_decimalpoint.MaxLength = 100;
            this.txt_decimalpoint.Name = "txt_decimalpoint";
            this.txt_decimalpoint.Size = new System.Drawing.Size(74, 23);
            this.txt_decimalpoint.TabIndex = 129;
            this.txt_decimalpoint.Visible = false;
            // 
            // lbl_billadjust
            // 
            this.lbl_billadjust.AutoSize = true;
            this.lbl_billadjust.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_billadjust.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_billadjust.Location = new System.Drawing.Point(20, 24);
            this.lbl_billadjust.Name = "lbl_billadjust";
            this.lbl_billadjust.Size = new System.Drawing.Size(162, 21);
            this.lbl_billadjust.TabIndex = 23;
            this.lbl_billadjust.Text = "Billwise Adjustment";
            // 
            // btn_cancel
            // 
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cancel.Location = new System.Drawing.Point(1001, 27);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(2);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(56, 23);
            this.btn_cancel.TabIndex = 126;
            this.btn_cancel.Text = "&Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Location = new System.Drawing.Point(920, 27);
            this.btn_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(56, 23);
            this.btn_save.TabIndex = 125;
            this.btn_save.Text = "&Ok";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // txt_id
            // 
            this.txt_id.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_id.Location = new System.Drawing.Point(507, 26);
            this.txt_id.MaxLength = 100;
            this.txt_id.Name = "txt_id";
            this.txt_id.Size = new System.Drawing.Size(74, 23);
            this.txt_id.TabIndex = 128;
            this.txt_id.Visible = false;
            // 
            // txt_amnt
            // 
            this.txt_amnt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_amnt.Location = new System.Drawing.Point(206, 26);
            this.txt_amnt.MaxLength = 100;
            this.txt_amnt.Name = "txt_amnt";
            this.txt_amnt.ReadOnly = true;
            this.txt_amnt.Size = new System.Drawing.Size(275, 23);
            this.txt_amnt.TabIndex = 127;
            // 
            // pnl_center
            // 
            this.pnl_center.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_center.Controls.Add(this.btn_adjustfifo);
            this.pnl_center.Controls.Add(this.btn_pick);
            this.pnl_center.Controls.Add(this.txt_drcr);
            this.pnl_center.Controls.Add(this.dgv_billadjustment);
            this.pnl_center.Controls.Add(this.txt_newref);
            this.pnl_center.Controls.Add(this.txt_onaccnt);
            this.pnl_center.Controls.Add(this.lbl_onaccnt);
            this.pnl_center.Controls.Add(this.lbl_newref);
            this.pnl_center.Controls.Add(this.pnl_buttom);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 81);
            this.pnl_center.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1083, 289);
            this.pnl_center.TabIndex = 5;
            // 
            // btn_adjustfifo
            // 
            this.btn_adjustfifo.BackColor = System.Drawing.Color.White;
            this.btn_adjustfifo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_adjustfifo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_adjustfifo.Location = new System.Drawing.Point(982, 31);
            this.btn_adjustfifo.Margin = new System.Windows.Forms.Padding(2);
            this.btn_adjustfifo.Name = "btn_adjustfifo";
            this.btn_adjustfifo.Size = new System.Drawing.Size(90, 23);
            this.btn_adjustfifo.TabIndex = 131;
            this.btn_adjustfifo.Text = "&AdjustFIFO";
            this.btn_adjustfifo.UseVisualStyleBackColor = false;
            this.btn_adjustfifo.Click += new System.EventHandler(this.btn_adjustfifo_Click);
            // 
            // btn_pick
            // 
            this.btn_pick.BackColor = System.Drawing.Color.White;
            this.btn_pick.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_pick.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_pick.Location = new System.Drawing.Point(982, 4);
            this.btn_pick.Margin = new System.Windows.Forms.Padding(2);
            this.btn_pick.Name = "btn_pick";
            this.btn_pick.Size = new System.Drawing.Size(90, 23);
            this.btn_pick.TabIndex = 130;
            this.btn_pick.Text = "&GetAmount";
            this.btn_pick.UseVisualStyleBackColor = false;
            this.btn_pick.Click += new System.EventHandler(this.btn_pick_Click);
            // 
            // txt_drcr
            // 
            this.txt_drcr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_drcr.Location = new System.Drawing.Point(411, 13);
            this.txt_drcr.MaxLength = 100;
            this.txt_drcr.Name = "txt_drcr";
            this.txt_drcr.Size = new System.Drawing.Size(170, 23);
            this.txt_drcr.TabIndex = 129;
            this.txt_drcr.Visible = false;
            // 
            // dgv_billadjustment
            // 
            this.dgv_billadjustment.AllowUserToAddRows = false;
            this.dgv_billadjustment.AllowUserToResizeColumns = false;
            this.dgv_billadjustment.AllowUserToResizeRows = false;
            this.dgv_billadjustment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_billadjustment.BackgroundColor = System.Drawing.Color.White;
            this.dgv_billadjustment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_billadjustment.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_billadjustment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_billadjustment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_billadjustment.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_billadjustment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_billadjustment.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_billadjustment.EnableHeadersVisualStyles = false;
            this.dgv_billadjustment.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_billadjustment.Location = new System.Drawing.Point(0, 59);
            this.dgv_billadjustment.MultiSelect = false;
            this.dgv_billadjustment.Name = "dgv_billadjustment";
            this.dgv_billadjustment.ReadOnly = true;
            this.dgv_billadjustment.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_billadjustment.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_billadjustment.RowHeadersVisible = false;
            this.dgv_billadjustment.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_billadjustment.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_billadjustment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_billadjustment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_billadjustment.Size = new System.Drawing.Size(1083, 204);
            this.dgv_billadjustment.TabIndex = 124;
            this.dgv_billadjustment.TabStop = false;
            this.dgv_billadjustment.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgv_billadjustment_CellBeginEdit);
            this.dgv_billadjustment.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_billadjustment_CellContentDoubleClick);
            this.dgv_billadjustment.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_billadjustment_CellDoubleClick);
            this.dgv_billadjustment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_billadjustment_CellEndEdit);
            this.dgv_billadjustment.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_billadjustment_CellLeave);
            this.dgv_billadjustment.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgv_billadjustment_DataError);
            this.dgv_billadjustment.RowHeaderMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_billadjustment_RowHeaderMouseDoubleClick);
            this.dgv_billadjustment.DoubleClick += new System.EventHandler(this.dgv_billadjustment_DoubleClick);
            // 
            // txt_newref
            // 
            this.txt_newref.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_newref.Location = new System.Drawing.Point(139, 15);
            this.txt_newref.MaxLength = 100;
            this.txt_newref.Name = "txt_newref";
            this.txt_newref.Size = new System.Drawing.Size(170, 23);
            this.txt_newref.TabIndex = 122;
            this.txt_newref.TextChanged += new System.EventHandler(this.txt_refid_TextChanged);
            this.txt_newref.Leave += new System.EventHandler(this.txt_newref_Leave);
            // 
            // txt_onaccnt
            // 
            this.txt_onaccnt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_onaccnt.Location = new System.Drawing.Point(698, 14);
            this.txt_onaccnt.MaxLength = 100;
            this.txt_onaccnt.Name = "txt_onaccnt";
            this.txt_onaccnt.Size = new System.Drawing.Size(275, 23);
            this.txt_onaccnt.TabIndex = 119;
            this.txt_onaccnt.Leave += new System.EventHandler(this.txt_onaccnt_Leave);
            // 
            // lbl_onaccnt
            // 
            this.lbl_onaccnt.AutoSize = true;
            this.lbl_onaccnt.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_onaccnt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_onaccnt.Location = new System.Drawing.Point(587, 13);
            this.lbl_onaccnt.Name = "lbl_onaccnt";
            this.lbl_onaccnt.Size = new System.Drawing.Size(99, 21);
            this.lbl_onaccnt.TabIndex = 111;
            this.lbl_onaccnt.Text = "OnAccount ";
            // 
            // lbl_newref
            // 
            this.lbl_newref.AutoSize = true;
            this.lbl_newref.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_newref.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_newref.Location = new System.Drawing.Point(21, 11);
            this.lbl_newref.Name = "lbl_newref";
            this.lbl_newref.Size = new System.Drawing.Size(112, 21);
            this.lbl_newref.TabIndex = 107;
            this.lbl_newref.Text = "New refrence";
            // 
            // pnl_buttom
            // 
            this.pnl_buttom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_buttom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_buttom.Location = new System.Drawing.Point(0, 263);
            this.pnl_buttom.Margin = new System.Windows.Forms.Padding(2);
            this.pnl_buttom.Name = "pnl_buttom";
            this.pnl_buttom.Size = new System.Drawing.Size(1083, 26);
            this.pnl_buttom.TabIndex = 3;
            // 
            // Frm_billadjustment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 370);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Frm_billadjustment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frm_billadjustment";
            this.Load += new System.EventHandler(this.Frm_billadjustment_Load);
            this.Shown += new System.EventHandler(this.Frm_billadjustment_Shown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.pnl_center.ResumeLayout(false);
            this.pnl_center.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_billadjustment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        protected System.Windows.Forms.Label lbl_billadjust;
        private System.Windows.Forms.Panel pnl_center;
        public System.Windows.Forms.TextBox txt_id;
        public System.Windows.Forms.TextBox txt_amnt;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.DataGridView dgv_billadjustment;
        public System.Windows.Forms.TextBox txt_newref;
        public System.Windows.Forms.TextBox txt_onaccnt;
        private System.Windows.Forms.Label lbl_onaccnt;
        private System.Windows.Forms.Label lbl_newref;
        private System.Windows.Forms.Panel pnl_buttom;
        public System.Windows.Forms.TextBox txt_drcr;
        private System.Windows.Forms.Button btn_pick;
        private System.Windows.Forms.Button btn_adjustfifo;
        public System.Windows.Forms.TextBox txt_decimalpoint;
    }
}