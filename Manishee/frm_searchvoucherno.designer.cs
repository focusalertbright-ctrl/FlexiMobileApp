namespace Manishee
{
    partial class frm_searchvoucherno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_searchvoucherno));
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.txt_costcenter = new System.Windows.Forms.TextBox();
            this.cmb_customer = new System.Windows.Forms.ComboBox();
            this.lbl_customer = new System.Windows.Forms.Label();
            this.dgv_vouchersearch = new System.Windows.Forms.DataGridView();
            this.lbl_invoiceno = new System.Windows.Forms.Label();
            this.txt_invoiceno = new System.Windows.Forms.TextBox();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_vouchersearch)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(340, 26);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(61, 22);
            this.btn_save.TabIndex = 41;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "&Ok";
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
            this.btn_close.Location = new System.Drawing.Point(407, 26);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(61, 22);
            this.btn_close.TabIndex = 40;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pnl_body.Controls.Add(this.txt_costcenter);
            this.pnl_body.Controls.Add(this.btn_close);
            this.pnl_body.Controls.Add(this.btn_save);
            this.pnl_body.Controls.Add(this.cmb_customer);
            this.pnl_body.Controls.Add(this.lbl_customer);
            this.pnl_body.Controls.Add(this.dgv_vouchersearch);
            this.pnl_body.Controls.Add(this.lbl_invoiceno);
            this.pnl_body.Controls.Add(this.txt_invoiceno);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnl_body.Location = new System.Drawing.Point(0, 0);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(471, 397);
            this.pnl_body.TabIndex = 1;
            // 
            // txt_costcenter
            // 
            this.txt_costcenter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_costcenter.Location = new System.Drawing.Point(372, 60);
            this.txt_costcenter.Name = "txt_costcenter";
            this.txt_costcenter.Size = new System.Drawing.Size(96, 23);
            this.txt_costcenter.TabIndex = 150;
            // 
            // cmb_customer
            // 
            this.cmb_customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_customer.DropDownWidth = 350;
            this.cmb_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_customer.FormattingEnabled = true;
            this.cmb_customer.Location = new System.Drawing.Point(100, 60);
            this.cmb_customer.Name = "cmb_customer";
            this.cmb_customer.Size = new System.Drawing.Size(234, 23);
            this.cmb_customer.TabIndex = 148;
            this.cmb_customer.SelectedIndexChanged += new System.EventHandler(this.cmb_customer_SelectedIndexChanged);
            // 
            // lbl_customer
            // 
            this.lbl_customer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_customer.AutoSize = true;
            this.lbl_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_customer.ForeColor = System.Drawing.Color.Black;
            this.lbl_customer.Location = new System.Drawing.Point(12, 63);
            this.lbl_customer.Name = "lbl_customer";
            this.lbl_customer.Size = new System.Drawing.Size(61, 15);
            this.lbl_customer.TabIndex = 149;
            this.lbl_customer.Text = "Customer";
            // 
            // dgv_vouchersearch
            // 
            this.dgv_vouchersearch.AllowUserToAddRows = false;
            this.dgv_vouchersearch.AllowUserToResizeColumns = false;
            this.dgv_vouchersearch.AllowUserToResizeRows = false;
            this.dgv_vouchersearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_vouchersearch.BackgroundColor = System.Drawing.Color.White;
            this.dgv_vouchersearch.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_vouchersearch.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_vouchersearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_vouchersearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_vouchersearch.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_vouchersearch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgv_vouchersearch.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_vouchersearch.EnableHeadersVisualStyles = false;
            this.dgv_vouchersearch.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_vouchersearch.Location = new System.Drawing.Point(0, 89);
            this.dgv_vouchersearch.MultiSelect = false;
            this.dgv_vouchersearch.Name = "dgv_vouchersearch";
            this.dgv_vouchersearch.ReadOnly = true;
            this.dgv_vouchersearch.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_vouchersearch.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_vouchersearch.RowHeadersVisible = false;
            this.dgv_vouchersearch.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_vouchersearch.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_vouchersearch.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_vouchersearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_vouchersearch.Size = new System.Drawing.Size(471, 308);
            this.dgv_vouchersearch.TabIndex = 147;
            this.dgv_vouchersearch.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_vouchersearch_CellClick);
            // 
            // lbl_invoiceno
            // 
            this.lbl_invoiceno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_invoiceno.AutoSize = true;
            this.lbl_invoiceno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lbl_invoiceno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_invoiceno.ForeColor = System.Drawing.Color.Black;
            this.lbl_invoiceno.Location = new System.Drawing.Point(12, 29);
            this.lbl_invoiceno.Name = "lbl_invoiceno";
            this.lbl_invoiceno.Size = new System.Drawing.Size(65, 15);
            this.lbl_invoiceno.TabIndex = 76;
            this.lbl_invoiceno.Text = "Invoice no";
            // 
            // txt_invoiceno
            // 
            this.txt_invoiceno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_invoiceno.Location = new System.Drawing.Point(100, 26);
            this.txt_invoiceno.Name = "txt_invoiceno";
            this.txt_invoiceno.Size = new System.Drawing.Size(234, 23);
            this.txt_invoiceno.TabIndex = 77;
            this.txt_invoiceno.TextChanged += new System.EventHandler(this.txt_invoiceno_TextChanged);
            this.txt_invoiceno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_invoiceno_KeyPress);
            this.txt_invoiceno.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_invoiceno_KeyUp);
            // 
            // frm_searchvoucherno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(471, 397);
            this.Controls.Add(this.pnl_body);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_searchvoucherno";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search";
            this.Load += new System.EventHandler(this.frm_custommaster_Load);
            this.Shown += new System.EventHandler(this.frm_searchvoucherno_Shown);
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_vouchersearch)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Label lbl_invoiceno;
        private System.Windows.Forms.TextBox txt_invoiceno;
        private System.Windows.Forms.DataGridView dgv_vouchersearch;
        private System.Windows.Forms.ComboBox cmb_customer;
        private System.Windows.Forms.Label lbl_customer;
        public System.Windows.Forms.TextBox txt_costcenter;
    }
}