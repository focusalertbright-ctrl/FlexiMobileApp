namespace Manishee
{
    partial class frm_pending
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_pending));
            this.pnl_body = new System.Windows.Forms.Panel();
            this.btn_search = new System.Windows.Forms.Button();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.tab_main = new System.Windows.Forms.TabControl();
            this.tab_link1 = new System.Windows.Forms.TabPage();
            this.dgv_searchorder = new System.Windows.Forms.DataGridView();
            this.tab_link2 = new System.Windows.Forms.TabPage();
            this.dgv_searchorder1 = new System.Windows.Forms.DataGridView();
            this.btn_Selectall = new System.Windows.Forms.Button();
            this.lbl_invoiceno = new System.Windows.Forms.Label();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.txt_invoiceno = new System.Windows.Forms.TextBox();
            this.pnl_body.SuspendLayout();
            this.pnl_bottom.SuspendLayout();
            this.tab_main.SuspendLayout();
            this.tab_link1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_searchorder)).BeginInit();
            this.tab_link2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_searchorder1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pnl_body.Controls.Add(this.btn_search);
            this.pnl_body.Controls.Add(this.pnl_bottom);
            this.pnl_body.Controls.Add(this.btn_Selectall);
            this.pnl_body.Controls.Add(this.lbl_invoiceno);
            this.pnl_body.Controls.Add(this.btn_close);
            this.pnl_body.Controls.Add(this.btn_save);
            this.pnl_body.Controls.Add(this.txt_invoiceno);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnl_body.Location = new System.Drawing.Point(0, 0);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(986, 484);
            this.pnl_body.TabIndex = 2;
            // 
            // btn_search
            // 
            this.btn_search.BackColor = System.Drawing.Color.White;
            this.btn_search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_search.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_search.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_search.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_search.Location = new System.Drawing.Point(380, 26);
            this.btn_search.Name = "btn_search";
            this.btn_search.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_search.Size = new System.Drawing.Size(98, 22);
            this.btn_search.TabIndex = 156;
            this.btn_search.TabStop = false;
            this.btn_search.Text = "S&earch";
            this.btn_search.UseVisualStyleBackColor = false;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.Controls.Add(this.tab_main);
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 100);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(986, 384);
            this.pnl_bottom.TabIndex = 155;
            // 
            // tab_main
            // 
            this.tab_main.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_main.Controls.Add(this.tab_link1);
            this.tab_main.Controls.Add(this.tab_link2);
            this.tab_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_main.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tab_main.Location = new System.Drawing.Point(0, 0);
            this.tab_main.Name = "tab_main";
            this.tab_main.SelectedIndex = 0;
            this.tab_main.Size = new System.Drawing.Size(986, 384);
            this.tab_main.TabIndex = 0;
            this.tab_main.SelectedIndexChanged += new System.EventHandler(this.tab_main_SelectedIndexChanged);
            // 
            // tab_link1
            // 
            this.tab_link1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.tab_link1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tab_link1.Controls.Add(this.dgv_searchorder);
            this.tab_link1.Location = new System.Drawing.Point(4, 4);
            this.tab_link1.Name = "tab_link1";
            this.tab_link1.Padding = new System.Windows.Forms.Padding(3);
            this.tab_link1.Size = new System.Drawing.Size(978, 356);
            this.tab_link1.TabIndex = 0;
            this.tab_link1.Text = "Link";
            // 
            // dgv_searchorder
            // 
            this.dgv_searchorder.AllowUserToAddRows = false;
            this.dgv_searchorder.AllowUserToResizeColumns = false;
            this.dgv_searchorder.AllowUserToResizeRows = false;
            this.dgv_searchorder.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_searchorder.BackgroundColor = System.Drawing.Color.White;
            this.dgv_searchorder.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_searchorder.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_searchorder.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_searchorder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_searchorder.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_searchorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_searchorder.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_searchorder.EnableHeadersVisualStyles = false;
            this.dgv_searchorder.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_searchorder.Location = new System.Drawing.Point(3, 3);
            this.dgv_searchorder.Name = "dgv_searchorder";
            this.dgv_searchorder.ReadOnly = true;
            this.dgv_searchorder.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_searchorder.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_searchorder.RowHeadersVisible = false;
            this.dgv_searchorder.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_searchorder.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_searchorder.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_searchorder.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_searchorder.Size = new System.Drawing.Size(970, 348);
            this.dgv_searchorder.TabIndex = 147;
            this.dgv_searchorder.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_searchorder_CellClick);
            this.dgv_searchorder.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_searchorder_KeyDown);
            this.dgv_searchorder.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgv_searchorder_KeyPress);
            this.dgv_searchorder.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dgv_searchorder_MouseClick);
            // 
            // tab_link2
            // 
            this.tab_link2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.tab_link2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tab_link2.Controls.Add(this.dgv_searchorder1);
            this.tab_link2.Location = new System.Drawing.Point(4, 4);
            this.tab_link2.Name = "tab_link2";
            this.tab_link2.Padding = new System.Windows.Forms.Padding(3);
            this.tab_link2.Size = new System.Drawing.Size(978, 356);
            this.tab_link2.TabIndex = 1;
            this.tab_link2.Text = "Link";
            // 
            // dgv_searchorder1
            // 
            this.dgv_searchorder1.AllowUserToAddRows = false;
            this.dgv_searchorder1.AllowUserToResizeColumns = false;
            this.dgv_searchorder1.AllowUserToResizeRows = false;
            this.dgv_searchorder1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_searchorder1.BackgroundColor = System.Drawing.Color.White;
            this.dgv_searchorder1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_searchorder1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_searchorder1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_searchorder1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_searchorder1.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_searchorder1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_searchorder1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_searchorder1.EnableHeadersVisualStyles = false;
            this.dgv_searchorder1.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_searchorder1.Location = new System.Drawing.Point(3, 3);
            this.dgv_searchorder1.Name = "dgv_searchorder1";
            this.dgv_searchorder1.ReadOnly = true;
            this.dgv_searchorder1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_searchorder1.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgv_searchorder1.RowHeadersVisible = false;
            this.dgv_searchorder1.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_searchorder1.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_searchorder1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_searchorder1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_searchorder1.Size = new System.Drawing.Size(970, 348);
            this.dgv_searchorder1.TabIndex = 148;
            this.dgv_searchorder1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_searchorder1_CellClick);
            this.dgv_searchorder1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.dgv_searchorder1_MouseClick);
            // 
            // btn_Selectall
            // 
            this.btn_Selectall.BackColor = System.Drawing.Color.White;
            this.btn_Selectall.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_Selectall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_Selectall.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Selectall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Selectall.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_Selectall.Location = new System.Drawing.Point(783, 54);
            this.btn_Selectall.Name = "btn_Selectall";
            this.btn_Selectall.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_Selectall.Size = new System.Drawing.Size(98, 22);
            this.btn_Selectall.TabIndex = 154;
            this.btn_Selectall.TabStop = false;
            this.btn_Selectall.Text = "&Selectall";
            this.btn_Selectall.UseVisualStyleBackColor = false;
            this.btn_Selectall.Click += new System.EventHandler(this.btn_Selectall_Click);
            // 
            // lbl_invoiceno
            // 
            this.lbl_invoiceno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_invoiceno.AutoSize = true;
            this.lbl_invoiceno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lbl_invoiceno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_invoiceno.ForeColor = System.Drawing.Color.Black;
            this.lbl_invoiceno.Location = new System.Drawing.Point(31, 26);
            this.lbl_invoiceno.Name = "lbl_invoiceno";
            this.lbl_invoiceno.Size = new System.Drawing.Size(65, 15);
            this.lbl_invoiceno.TabIndex = 151;
            this.lbl_invoiceno.Text = "Invoice no";
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(887, 26);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(91, 23);
            this.btn_close.TabIndex = 40;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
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
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(783, 26);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(98, 22);
            this.btn_save.TabIndex = 41;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "&Ok";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click_1);
            // 
            // txt_invoiceno
            // 
            this.txt_invoiceno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_invoiceno.Location = new System.Drawing.Point(112, 25);
            this.txt_invoiceno.Name = "txt_invoiceno";
            this.txt_invoiceno.Size = new System.Drawing.Size(247, 23);
            this.txt_invoiceno.TabIndex = 77;
            this.txt_invoiceno.TextChanged += new System.EventHandler(this.txt_invoiceno_TextChanged);
            this.txt_invoiceno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_invoiceno_KeyPress);
            this.txt_invoiceno.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_invoiceno_KeyUp);
            // 
            // frm_pending
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(986, 484);
            this.Controls.Add(this.pnl_body);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_pending";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pending";
            this.Load += new System.EventHandler(this.frm_searchorder_Load);
            this.Shown += new System.EventHandler(this.frm_searchorder_Shown);
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.pnl_bottom.ResumeLayout(false);
            this.tab_main.ResumeLayout(false);
            this.tab_link1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_searchorder)).EndInit();
            this.tab_link2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_searchorder1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.TextBox txt_invoiceno;
        private System.Windows.Forms.Label lbl_invoiceno;
        private System.Windows.Forms.Button btn_Selectall;
        public System.Windows.Forms.DataGridView dgv_searchorder;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.TabControl tab_main;
        private System.Windows.Forms.TabPage tab_link1;
        private System.Windows.Forms.TabPage tab_link2;
        public System.Windows.Forms.DataGridView dgv_searchorder1;
        private System.Windows.Forms.Button btn_search;

    }
}