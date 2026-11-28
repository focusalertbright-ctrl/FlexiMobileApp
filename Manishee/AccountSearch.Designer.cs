namespace Manishee
{
    partial class AccountSearch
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_ok = new System.Windows.Forms.Button();
            this.txt_srchtype = new System.Windows.Forms.TextBox();
            this.btn_close = new System.Windows.Forms.Button();
            this.grp_active = new System.Windows.Forms.GroupBox();
            this.rbtn_both = new System.Windows.Forms.RadioButton();
            this.rbtn_inactive = new System.Windows.Forms.RadioButton();
            this.rbtn_active = new System.Windows.Forms.RadioButton();
            this.grp_srch = new System.Windows.Forms.GroupBox();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.lbl_name = new System.Windows.Forms.Label();
            this.txt_code = new System.Windows.Forms.TextBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.txt_hint = new System.Windows.Forms.Label();
            this.pnl_botom = new System.Windows.Forms.Panel();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.dgv_search = new System.Windows.Forms.DataGridView();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.grp_active.SuspendLayout();
            this.grp_srch.SuspendLayout();
            this.pnl_botom.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_search)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_top.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_top.Controls.Add(this.btn_ok);
            this.pnl_top.Controls.Add(this.txt_srchtype);
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Controls.Add(this.grp_active);
            this.pnl_top.Controls.Add(this.grp_srch);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1085, 99);
            this.pnl_top.TabIndex = 0;
            this.pnl_top.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_top_Paint);
            // 
            // btn_ok
            // 
            this.btn_ok.BackColor = System.Drawing.Color.White;
            this.btn_ok.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_ok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_ok.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_ok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ok.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_ok.Location = new System.Drawing.Point(858, 36);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_ok.Size = new System.Drawing.Size(98, 29);
            this.btn_ok.TabIndex = 80;
            this.btn_ok.TabStop = false;
            this.btn_ok.Text = "&OK";
            this.btn_ok.UseVisualStyleBackColor = false;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // txt_srchtype
            // 
            this.txt_srchtype.Enabled = false;
            this.txt_srchtype.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_srchtype.Location = new System.Drawing.Point(858, 69);
            this.txt_srchtype.MaxLength = 70;
            this.txt_srchtype.Name = "txt_srchtype";
            this.txt_srchtype.Size = new System.Drawing.Size(148, 23);
            this.txt_srchtype.TabIndex = 79;
            this.txt_srchtype.Visible = false;
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_close.Location = new System.Drawing.Point(975, 36);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(98, 29);
            this.btn_close.TabIndex = 77;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // grp_active
            // 
            this.grp_active.Controls.Add(this.rbtn_both);
            this.grp_active.Controls.Add(this.rbtn_inactive);
            this.grp_active.Controls.Add(this.rbtn_active);
            this.grp_active.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_active.Location = new System.Drawing.Point(543, 2);
            this.grp_active.Name = "grp_active";
            this.grp_active.Size = new System.Drawing.Size(247, 88);
            this.grp_active.TabIndex = 2;
            this.grp_active.TabStop = false;
            this.grp_active.Text = "Active / Inactive";
            // 
            // rbtn_both
            // 
            this.rbtn_both.AutoSize = true;
            this.rbtn_both.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.rbtn_both.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.rbtn_both.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_both.ForeColor = System.Drawing.Color.White;
            this.rbtn_both.Location = new System.Drawing.Point(166, 39);
            this.rbtn_both.Name = "rbtn_both";
            this.rbtn_both.Size = new System.Drawing.Size(50, 19);
            this.rbtn_both.TabIndex = 16;
            this.rbtn_both.TabStop = true;
            this.rbtn_both.Text = "Both";
            this.rbtn_both.UseVisualStyleBackColor = true;
            this.rbtn_both.CheckedChanged += new System.EventHandler(this.rbtn_both_CheckedChanged);
            // 
            // rbtn_inactive
            // 
            this.rbtn_inactive.AutoSize = true;
            this.rbtn_inactive.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.rbtn_inactive.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.rbtn_inactive.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_inactive.ForeColor = System.Drawing.Color.White;
            this.rbtn_inactive.Location = new System.Drawing.Point(89, 39);
            this.rbtn_inactive.Name = "rbtn_inactive";
            this.rbtn_inactive.Size = new System.Drawing.Size(67, 19);
            this.rbtn_inactive.TabIndex = 15;
            this.rbtn_inactive.TabStop = true;
            this.rbtn_inactive.Text = "Inactive";
            this.rbtn_inactive.UseVisualStyleBackColor = true;
            this.rbtn_inactive.CheckedChanged += new System.EventHandler(this.rbtn_inactive_CheckedChanged);
            // 
            // rbtn_active
            // 
            this.rbtn_active.AutoSize = true;
            this.rbtn_active.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.rbtn_active.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.rbtn_active.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtn_active.ForeColor = System.Drawing.Color.White;
            this.rbtn_active.Location = new System.Drawing.Point(14, 39);
            this.rbtn_active.Name = "rbtn_active";
            this.rbtn_active.Size = new System.Drawing.Size(58, 19);
            this.rbtn_active.TabIndex = 14;
            this.rbtn_active.TabStop = true;
            this.rbtn_active.Text = "Active";
            this.rbtn_active.UseVisualStyleBackColor = true;
            this.rbtn_active.CheckedChanged += new System.EventHandler(this.rbtn_active_CheckedChanged);
            // 
            // grp_srch
            // 
            this.grp_srch.Controls.Add(this.txt_name);
            this.grp_srch.Controls.Add(this.lbl_name);
            this.grp_srch.Controls.Add(this.txt_code);
            this.grp_srch.Controls.Add(this.lbl_code);
            this.grp_srch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_srch.Location = new System.Drawing.Point(20, 2);
            this.grp_srch.Name = "grp_srch";
            this.grp_srch.Size = new System.Drawing.Size(449, 88);
            this.grp_srch.TabIndex = 1;
            this.grp_srch.TabStop = false;
            this.grp_srch.Text = "Search";
            // 
            // txt_name
            // 
            this.txt_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_name.Location = new System.Drawing.Point(20, 50);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(234, 23);
            this.txt_name.TabIndex = 1;
            this.txt_name.TextChanged += new System.EventHandler(this.txt_financyrname_TextChanged);
            this.txt_name.Enter += new System.EventHandler(this.txt_financyrname_Enter);
            this.txt_name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_financyrname_KeyPress);
            this.txt_name.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_financyrname_KeyUp);
            // 
            // lbl_name
            // 
            this.lbl_name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_name.AutoSize = true;
            this.lbl_name.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_name.Location = new System.Drawing.Point(115, 24);
            this.lbl_name.Name = "lbl_name";
            this.lbl_name.Size = new System.Drawing.Size(40, 15);
            this.lbl_name.TabIndex = 45;
            this.lbl_name.Text = "Name";
            // 
            // txt_code
            // 
            this.txt_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_code.Location = new System.Drawing.Point(276, 50);
            this.txt_code.Name = "txt_code";
            this.txt_code.Size = new System.Drawing.Size(156, 23);
            this.txt_code.TabIndex = 2;
            this.txt_code.TextChanged += new System.EventHandler(this.txt_fincode_TextChanged);
            this.txt_code.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_fincode_KeyDown);
            this.txt_code.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_fincode_KeyPress);
            this.txt_code.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txt_fincode_KeyUp);
            // 
            // lbl_code
            // 
            this.lbl_code.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_code.AutoSize = true;
            this.lbl_code.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_code.Location = new System.Drawing.Point(337, 24);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(35, 15);
            this.lbl_code.TabIndex = 46;
            this.lbl_code.Text = "Code";
            // 
            // txt_hint
            // 
            this.txt_hint.AutoSize = true;
            this.txt_hint.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_hint.ForeColor = System.Drawing.Color.Yellow;
            this.txt_hint.Location = new System.Drawing.Point(17, 7);
            this.txt_hint.Name = "txt_hint";
            this.txt_hint.Size = new System.Drawing.Size(133, 17);
            this.txt_hint.TabIndex = 78;
            this.txt_hint.Text = "Enter Text To Search";
            // 
            // pnl_botom
            // 
            this.pnl_botom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_botom.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_botom.Controls.Add(this.txt_hint);
            this.pnl_botom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_botom.Location = new System.Drawing.Point(0, 340);
            this.pnl_botom.Name = "pnl_botom";
            this.pnl_botom.Size = new System.Drawing.Size(1085, 35);
            this.pnl_botom.TabIndex = 1;
            // 
            // pnl_body
            // 
            this.pnl_body.Controls.Add(this.dgv_search);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 99);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1085, 241);
            this.pnl_body.TabIndex = 2;
            // 
            // dgv_search
            // 
            this.dgv_search.AllowUserToAddRows = false;
            this.dgv_search.AllowUserToResizeColumns = false;
            this.dgv_search.AllowUserToResizeRows = false;
            this.dgv_search.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_search.BackgroundColor = System.Drawing.Color.White;
            this.dgv_search.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_search.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SunkenVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_search.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_search.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_search.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_search.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgv_search.EnableHeadersVisualStyles = false;
            this.dgv_search.GridColor = System.Drawing.SystemColors.Control;
            this.dgv_search.Location = new System.Drawing.Point(0, 0);
            this.dgv_search.MultiSelect = false;
            this.dgv_search.Name = "dgv_search";
            this.dgv_search.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_search.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_search.RowHeadersVisible = false;
            this.dgv_search.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv_search.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_search.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_search.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_search.Size = new System.Drawing.Size(1085, 241);
            this.dgv_search.TabIndex = 18;
            this.dgv_search.TabStop = false;
            this.dgv_search.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_search_CellDoubleClick);
            this.dgv_search.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_finance_KeyDown);
            this.dgv_search.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgv_finance_KeyPress);
            this.dgv_search.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgv_finance_KeyUp);
            this.dgv_search.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgv_finance_MouseDoubleClick);
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_close;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_ok;
            // 
            // AccountSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1085, 375);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_botom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AccountSearch";
            this.Text = "Account Search";
            this.Load += new System.EventHandler(this.frm_Search_Load);
            this.Shown += new System.EventHandler(this.frm_Search_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_Search_KeyDown);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.grp_active.ResumeLayout(false);
            this.grp_active.PerformLayout();
            this.grp_srch.ResumeLayout(false);
            this.grp_srch.PerformLayout();
            this.pnl_botom.ResumeLayout(false);
            this.pnl_botom.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_search)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_botom;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.DataGridView dgv_search;
        private System.Windows.Forms.TextBox txt_code;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.Label lbl_name;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Label txt_hint;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private System.Windows.Forms.GroupBox grp_srch;
        private System.Windows.Forms.GroupBox grp_active;
        private System.Windows.Forms.RadioButton rbtn_inactive;
        private System.Windows.Forms.RadioButton rbtn_active;
        private System.Windows.Forms.RadioButton rbtn_both;
        private System.Windows.Forms.TextBox txt_srchtype;
        private System.Windows.Forms.Button btn_ok;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
    }
}