namespace Manishee
{
    partial class frm_accountproperties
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_accountproperties));
            this.pnl_heade = new System.Windows.Forms.Panel();
            this.txt_grpchk = new System.Windows.Forms.TextBox();
            this.txt_mid = new System.Windows.Forms.TextBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_close = new System.Windows.Forms.Button();
            this.lbl_accname = new System.Windows.Forms.Label();
            this.Account_Master = new System.Windows.Forms.Label();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_body = new System.Windows.Forms.Panel();
            this.lbl_inactive = new System.Windows.Forms.Label();
            this.sw_inactive = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.lbl_sort = new System.Windows.Forms.Label();
            this.cmb_sort = new System.Windows.Forms.ComboBox();
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse3 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.txt_masterindex = new System.Windows.Forms.TextBox();
            this.pnl_heade.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_heade
            // 
            this.pnl_heade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_heade.Controls.Add(this.txt_masterindex);
            this.pnl_heade.Controls.Add(this.txt_grpchk);
            this.pnl_heade.Controls.Add(this.txt_mid);
            this.pnl_heade.Controls.Add(this.btn_save);
            this.pnl_heade.Controls.Add(this.btn_close);
            this.pnl_heade.Controls.Add(this.lbl_accname);
            this.pnl_heade.Controls.Add(this.Account_Master);
            this.pnl_heade.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_heade.Location = new System.Drawing.Point(0, 0);
            this.pnl_heade.Name = "pnl_heade";
            this.pnl_heade.Size = new System.Drawing.Size(684, 40);
            this.pnl_heade.TabIndex = 0;
            this.pnl_heade.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_heade_Paint);
            // 
            // txt_grpchk
            // 
            this.txt_grpchk.Enabled = false;
            this.txt_grpchk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_grpchk.Location = new System.Drawing.Point(212, 10);
            this.txt_grpchk.MaxLength = 70;
            this.txt_grpchk.Name = "txt_grpchk";
            this.txt_grpchk.Size = new System.Drawing.Size(57, 23);
            this.txt_grpchk.TabIndex = 63;
            this.txt_grpchk.Visible = false;
            // 
            // txt_mid
            // 
            this.txt_mid.Enabled = false;
            this.txt_mid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_mid.Location = new System.Drawing.Point(139, 10);
            this.txt_mid.MaxLength = 70;
            this.txt_mid.Name = "txt_mid";
            this.txt_mid.Size = new System.Drawing.Size(48, 23);
            this.txt_mid.TabIndex = 62;
            this.txt_mid.Visible = false;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.Color.White;
            this.btn_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_save.Location = new System.Drawing.Point(534, 7);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_save.Size = new System.Drawing.Size(63, 27);
            this.btn_save.TabIndex = 22;
            this.btn_save.TabStop = false;
            this.btn_save.Text = "&Update";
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
            this.btn_close.Location = new System.Drawing.Point(603, 7);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(59, 27);
            this.btn_close.TabIndex = 21;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "&Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // lbl_accname
            // 
            this.lbl_accname.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_accname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_accname.Location = new System.Drawing.Point(365, 12);
            this.lbl_accname.Name = "lbl_accname";
            this.lbl_accname.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_accname.Size = new System.Drawing.Size(112, 17);
            this.lbl_accname.TabIndex = 20;
            // 
            // Account_Master
            // 
            this.Account_Master.AutoSize = true;
            this.Account_Master.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Account_Master.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.Account_Master.Location = new System.Drawing.Point(21, 12);
            this.Account_Master.Name = "Account_Master";
            this.Account_Master.Size = new System.Drawing.Size(112, 17);
            this.Account_Master.TabIndex = 19;
            this.Account_Master.Text = "Account Settings";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // pnl_body
            // 
            this.pnl_body.Controls.Add(this.lbl_inactive);
            this.pnl_body.Controls.Add(this.sw_inactive);
            this.pnl_body.Controls.Add(this.lbl_sort);
            this.pnl_body.Controls.Add(this.cmb_sort);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 40);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(684, 274);
            this.pnl_body.TabIndex = 1;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_body_Paint);
            // 
            // lbl_inactive
            // 
            this.lbl_inactive.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_inactive.AutoSize = true;
            this.lbl_inactive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_inactive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_inactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_inactive.Location = new System.Drawing.Point(21, 44);
            this.lbl_inactive.Name = "lbl_inactive";
            this.lbl_inactive.Size = new System.Drawing.Size(52, 15);
            this.lbl_inactive.TabIndex = 84;
            this.lbl_inactive.Text = "Inactive";
            // 
            // sw_inactive
            // 
            this.sw_inactive.BackColor = System.Drawing.Color.Transparent;
            this.sw_inactive.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("sw_inactive.BackgroundImage")));
            this.sw_inactive.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.sw_inactive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sw_inactive.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sw_inactive.Location = new System.Drawing.Point(187, 39);
            this.sw_inactive.Name = "sw_inactive";
            this.sw_inactive.OffColor = System.Drawing.Color.Gray;
            this.sw_inactive.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.sw_inactive.Size = new System.Drawing.Size(35, 20);
            this.sw_inactive.TabIndex = 83;
            this.sw_inactive.Value = false;
            // 
            // lbl_sort
            // 
            this.lbl_sort.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_sort.AutoSize = true;
            this.lbl_sort.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_sort.Location = new System.Drawing.Point(21, 13);
            this.lbl_sort.Name = "lbl_sort";
            this.lbl_sort.Size = new System.Drawing.Size(80, 13);
            this.lbl_sort.TabIndex = 82;
            this.lbl_sort.Text = "Sort Group By";
            // 
            // cmb_sort
            // 
            this.cmb_sort.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_sort.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_sort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_sort.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_sort.FormattingEnabled = true;
            this.cmb_sort.Items.AddRange(new object[] {
            "None",
            "Name",
            "Code"});
            this.cmb_sort.Location = new System.Drawing.Point(187, 10);
            this.cmb_sort.Name = "cmb_sort";
            this.cmb_sort.Size = new System.Drawing.Size(128, 21);
            this.cmb_sort.TabIndex = 81;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this.btn_save;
            // 
            // bunifuElipse3
            // 
            this.bunifuElipse3.ElipseRadius = 25;
            this.bunifuElipse3.TargetControl = this.btn_close;
            // 
            // txt_masterindex
            // 
            this.txt_masterindex.Enabled = false;
            this.txt_masterindex.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_masterindex.Location = new System.Drawing.Point(289, 11);
            this.txt_masterindex.MaxLength = 70;
            this.txt_masterindex.Name = "txt_masterindex";
            this.txt_masterindex.Size = new System.Drawing.Size(48, 23);
            this.txt_masterindex.TabIndex = 64;
            this.txt_masterindex.Visible = false;
            // 
            // frm_accountproperties
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.ClientSize = new System.Drawing.Size(684, 314);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_heade);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_accountproperties";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frm_accountproperties";
            this.Load += new System.EventHandler(this.frm_accountproperties_Load);
            this.pnl_heade.ResumeLayout(false);
            this.pnl_heade.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_heade;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Label Account_Master;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse3;
        private System.Windows.Forms.Label lbl_sort;
        public System.Windows.Forms.ComboBox cmb_sort;
        public System.Windows.Forms.Label lbl_accname;
        public System.Windows.Forms.TextBox txt_mid;
        private System.Windows.Forms.Label lbl_inactive;
        public Bunifu.Framework.UI.BunifuiOSSwitch sw_inactive;
        public System.Windows.Forms.TextBox txt_grpchk;
        public System.Windows.Forms.TextBox txt_masterindex;
    }
}