namespace Manishee
{
    partial class frm_financesearch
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
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_dsearch = new System.Windows.Forms.Button();
            this.grp_search = new System.Windows.Forms.GroupBox();
            this.txt_financyrname = new System.Windows.Forms.TextBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.lbl_name = new System.Windows.Forms.Label();
            this.txt_fincode = new System.Windows.Forms.TextBox();
            this.grp_action = new System.Windows.Forms.GroupBox();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.dgv_finance = new System.Windows.Forms.DataGridView();
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse6 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse7 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.grp_search.SuspendLayout();
            this.grp_action.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_finance)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_top.Controls.Add(this.label1);
            this.pnl_top.Controls.Add(this.btn_dsearch);
            this.pnl_top.Controls.Add(this.grp_search);
            this.pnl_top.Controls.Add(this.grp_action);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1115, 100);
            this.pnl_top.TabIndex = 1;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(543, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 80;
            this.label1.Text = "Alt + S";
            // 
            // btn_dsearch
            // 
            this.btn_dsearch.BackColor = System.Drawing.Color.White;
            this.btn_dsearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_dsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_dsearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_dsearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_dsearch.Location = new System.Drawing.Point(518, 48);
            this.btn_dsearch.Name = "btn_dsearch";
            this.btn_dsearch.Size = new System.Drawing.Size(99, 23);
            this.btn_dsearch.TabIndex = 3;
            this.btn_dsearch.TabStop = false;
            this.btn_dsearch.Text = "Detailed &Search";
            this.btn_dsearch.UseVisualStyleBackColor = false;
            this.btn_dsearch.Click += new System.EventHandler(this.cmb_button_sales_ac_Click);
            // 
            // grp_search
            // 
            this.grp_search.Controls.Add(this.txt_financyrname);
            this.grp_search.Controls.Add(this.lbl_code);
            this.grp_search.Controls.Add(this.lbl_name);
            this.grp_search.Controls.Add(this.txt_fincode);
            this.grp_search.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_search.Location = new System.Drawing.Point(19, 7);
            this.grp_search.Name = "grp_search";
            this.grp_search.Size = new System.Drawing.Size(473, 84);
            this.grp_search.TabIndex = 79;
            this.grp_search.TabStop = false;
            this.grp_search.Text = "&Quick Search";
            this.grp_search.Enter += new System.EventHandler(this.grp_search_Enter);
            // 
            // txt_financyrname
            // 
            this.txt_financyrname.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_financyrname.Location = new System.Drawing.Point(16, 41);
            this.txt_financyrname.Name = "txt_financyrname";
            this.txt_financyrname.Size = new System.Drawing.Size(246, 23);
            this.txt_financyrname.TabIndex = 1;
            this.txt_financyrname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_financyrname_KeyPress);
            this.txt_financyrname.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_financyrname_KeyUp);
            this.txt_financyrname.Leave += new System.EventHandler(this.txt_financyrname_Leave);
            this.txt_financyrname.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txt_financyrname_PreviewKeyDown);
            // 
            // lbl_code
            // 
            this.lbl_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code.AutoSize = true;
            this.lbl_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code.Location = new System.Drawing.Point(347, 19);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(35, 15);
            this.lbl_code.TabIndex = 44;
            this.lbl_code.Text = "Code";
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(117, 19);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(40, 15);
            this.lbl_name.TabIndex = 43;
            this.lbl_name.Text = "Name";
            // 
            // txt_fincode
            // 
            this.txt_fincode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_fincode.Location = new System.Drawing.Point(280, 41);
            this.txt_fincode.Name = "txt_fincode";
            this.txt_fincode.Size = new System.Drawing.Size(173, 23);
            this.txt_fincode.TabIndex = 2;
            this.txt_fincode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_fincode_KeyPress);
            this.txt_fincode.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_fincode_KeyUp);
            this.txt_fincode.Leave += new System.EventHandler(this.txt_fincode_Leave);
            // 
            // grp_action
            // 
            this.grp_action.Controls.Add(this.btn_delete);
            this.grp_action.Controls.Add(this.btn_add);
            this.grp_action.Controls.Add(this.btn_close);
            this.grp_action.Controls.Add(this.btn_edit);
            this.grp_action.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_action.Location = new System.Drawing.Point(640, 7);
            this.grp_action.Name = "grp_action";
            this.grp_action.Size = new System.Drawing.Size(454, 84);
            this.grp_action.TabIndex = 78;
            this.grp_action.TabStop = false;
            this.grp_action.Text = "Action";
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.White;
            this.btn_delete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_delete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_delete.Location = new System.Drawing.Point(236, 17);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_delete.Size = new System.Drawing.Size(98, 29);
            this.btn_delete.TabIndex = 6;
            this.btn_delete.TabStop = false;
            this.btn_delete.Text = "&Delete";
            this.btn_delete.UseVisualStyleBackColor = false;
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.Color.White;
            this.btn_add.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_add.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_add.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_add.Location = new System.Drawing.Point(6, 17);
            this.btn_add.Name = "btn_add";
            this.btn_add.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_add.Size = new System.Drawing.Size(98, 29);
            this.btn_add.TabIndex = 4;
            this.btn_add.TabStop = false;
            this.btn_add.Text = "&Add";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(350, 17);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(98, 29);
            this.btn_close.TabIndex = 7;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_edit
            // 
            this.btn_edit.BackColor = System.Drawing.Color.White;
            this.btn_edit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_edit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_edit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_edit.Location = new System.Drawing.Point(122, 17);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_edit.Size = new System.Drawing.Size(98, 29);
            this.btn_edit.TabIndex = 5;
            this.btn_edit.TabStop = false;
            this.btn_edit.Text = "&Edit";
            this.btn_edit.UseVisualStyleBackColor = false;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pnl_bottom);
            this.panel1.Controls.Add(this.dgv_finance);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 100);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1115, 562);
            this.panel1.TabIndex = 2;
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 532);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1115, 30);
            this.pnl_bottom.TabIndex = 18;
            // 
            // dgv_finance
            // 
            this.dgv_finance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_finance.BackgroundColor = System.Drawing.Color.White;
            this.dgv_finance.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_finance.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_finance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_finance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_finance.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_finance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_finance.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_finance.EnableHeadersVisualStyles = false;
            this.dgv_finance.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_finance.Location = new System.Drawing.Point(0, 0);
            this.dgv_finance.MultiSelect = false;
            this.dgv_finance.Name = "dgv_finance";
            this.dgv_finance.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_finance.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_finance.RowHeadersVisible = false;
            this.dgv_finance.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_finance.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_finance.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_finance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_finance.Size = new System.Drawing.Size(1115, 562);
            this.dgv_finance.TabIndex = 17;
            this.dgv_finance.TabStop = false;
            this.dgv_finance.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_finance_CellContentClick);
            this.dgv_finance.Scroll += new System.Windows.Forms.ScrollEventHandler(this.dgv_finance_Scroll);
            this.dgv_finance.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_finance_KeyDown);
            this.dgv_finance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgv_finance_KeyPress);
            this.dgv_finance.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgv_finance_KeyUp);
            this.dgv_finance.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgv_finance_MouseDoubleClick);
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 15;
            this.bunifuElipse2.TargetControl = this.dgv_finance;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_add;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_close;
            // 
            // bunifuElipse5
            // 
            this.bunifuElipse5.ElipseRadius = 25;
            this.bunifuElipse5.TargetControl = this.btn_edit;
            // 
            // bunifuElipse6
            // 
            this.bunifuElipse6.ElipseRadius = 25;
            this.bunifuElipse6.TargetControl = this.btn_delete;
            // 
            // bunifuElipse7
            // 
            this.bunifuElipse7.ElipseRadius = 25;
            this.bunifuElipse7.TargetControl = this.btn_dsearch;
            // 
            // frm_financesearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 662);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_financesearch";
            this.Text = "Finance Master";
            this.Load += new System.EventHandler(this.frm_financesearch_Load);
            this.Shown += new System.EventHandler(this.frm_financesearch_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_financesearch_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.frm_financesearch_KeyUp);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.grp_search.ResumeLayout(false);
            this.grp_search.PerformLayout();
            this.grp_action.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_finance)).EndInit();
            this.ResumeLayout(false);

        }

        

        #endregion

        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.DataGridView dgv_finance;
        private System.Windows.Forms.Panel pnl_bottom;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private System.Windows.Forms.Button btn_add;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private System.Windows.Forms.Button btn_edit;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.GroupBox grp_search;
        private System.Windows.Forms.GroupBox grp_action;
        private System.Windows.Forms.TextBox txt_fincode;
        private System.Windows.Forms.TextBox txt_financyrname;
        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Button btn_delete;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse6;
        private System.Windows.Forms.Button btn_dsearch;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse7;
        private System.Windows.Forms.Label label1;
    }
}