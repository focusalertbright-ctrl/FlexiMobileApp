namespace Manishee
{
    partial class frm_inventorysettings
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
            Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_inventorysettings));
            this.btn_update = new System.Windows.Forms.Button();
            this.pnl_hd = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_close = new System.Windows.Forms.Button();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.txt_decimal = new System.Windows.Forms.TextBox();
            this.lbl_decimal = new System.Windows.Forms.Label();
            this.lbl_disablestockcheck = new System.Windows.Forms.Label();
            this.lbl_enablewarehousestock = new System.Windows.Forms.Label();
            this.lbl_enableserialno = new System.Windows.Forms.Label();
            this.lbl_enablebatch = new System.Windows.Forms.Label();
            this.lbl_disablexpirydate = new System.Windows.Forms.Label();
            this.lbl_exipirymmdd = new System.Windows.Forms.Label();
            this.lbl_showalterunit = new System.Windows.Forms.Label();
            this.btn_disablestockcheck = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.btn_fenablewarehousestock = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.btn_fenableserialno = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.btn_fenablebatch = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.btn_fdisablexpirydate = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.btn_fexipirymmdd = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.btn_fshowalterunit = new Bunifu.Framework.UI.BunifuiOSSwitch();
            this.bunifuElipse4 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse5 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_hd.SuspendLayout();
            this.pnl_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            bunifuElipse1.ElipseRadius = 25;
            bunifuElipse1.TargetControl = this.btn_update;
            // 
            // btn_update
            // 
            this.btn_update.BackColor = System.Drawing.Color.White;
            this.btn_update.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_update.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_update.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_update.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update.Image = global::Manishee.Properties.Resources.Savefl5;
            this.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_update.Location = new System.Drawing.Point(882, 12);
            this.btn_update.Name = "btn_update";
            this.btn_update.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_update.Size = new System.Drawing.Size(91, 29);
            this.btn_update.TabIndex = 93;
            this.btn_update.TabStop = false;
            this.btn_update.Text = "         &Update";
            this.btn_update.UseVisualStyleBackColor = false;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // pnl_hd
            // 
            this.pnl_hd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.pnl_hd.Controls.Add(this.btn_update);
            this.pnl_hd.Controls.Add(this.label1);
            this.pnl_hd.Controls.Add(this.btn_close);
            this.pnl_hd.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_hd.Location = new System.Drawing.Point(0, 0);
            this.pnl_hd.Name = "pnl_hd";
            this.pnl_hd.Size = new System.Drawing.Size(1115, 44);
            this.pnl_hd.TabIndex = 0;
            this.pnl_hd.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_hd_Paint);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.label1.Location = new System.Drawing.Point(61, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 15);
            this.label1.TabIndex = 92;
            this.label1.Text = "Inventorysettings";
            // 
            // btn_close
            // 
            this.btn_close.BackColor = System.Drawing.Color.White;
            this.btn_close.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_close.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_close.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_close.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_close.Image = global::Manishee.Properties.Resources.CloseManishee;
            this.btn_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_close.Location = new System.Drawing.Point(1003, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 27;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // pnl_body
            // 
            this.pnl_body.BackColor = System.Drawing.SystemColors.Highlight;
            this.pnl_body.Controls.Add(this.txt_decimal);
            this.pnl_body.Controls.Add(this.lbl_decimal);
            this.pnl_body.Controls.Add(this.lbl_disablestockcheck);
            this.pnl_body.Controls.Add(this.lbl_enablewarehousestock);
            this.pnl_body.Controls.Add(this.lbl_enableserialno);
            this.pnl_body.Controls.Add(this.lbl_enablebatch);
            this.pnl_body.Controls.Add(this.lbl_disablexpirydate);
            this.pnl_body.Controls.Add(this.lbl_exipirymmdd);
            this.pnl_body.Controls.Add(this.lbl_showalterunit);
            this.pnl_body.Controls.Add(this.btn_disablestockcheck);
            this.pnl_body.Controls.Add(this.btn_fenablewarehousestock);
            this.pnl_body.Controls.Add(this.btn_fenableserialno);
            this.pnl_body.Controls.Add(this.btn_fenablebatch);
            this.pnl_body.Controls.Add(this.btn_fdisablexpirydate);
            this.pnl_body.Controls.Add(this.btn_fexipirymmdd);
            this.pnl_body.Controls.Add(this.btn_fshowalterunit);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 44);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(1115, 576);
            this.pnl_body.TabIndex = 1;
            this.pnl_body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txt_decimal
            // 
            this.txt_decimal.Location = new System.Drawing.Point(104, 34);
            this.txt_decimal.Name = "txt_decimal";
            this.txt_decimal.Size = new System.Drawing.Size(100, 20);
            this.txt_decimal.TabIndex = 100;
            this.txt_decimal.Leave += new System.EventHandler(this.txt_decimal_Leave);
            // 
            // lbl_decimal
            // 
            this.lbl_decimal.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_decimal.AutoSize = true;
            this.lbl_decimal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_decimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_decimal.Location = new System.Drawing.Point(34, 36);
            this.lbl_decimal.Name = "lbl_decimal";
            this.lbl_decimal.Size = new System.Drawing.Size(52, 15);
            this.lbl_decimal.TabIndex = 99;
            this.lbl_decimal.Text = "Decimal";
            this.lbl_decimal.Click += new System.EventHandler(this.lbl_decimal_Click);
            // 
            // lbl_disablestockcheck
            // 
            this.lbl_disablestockcheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_disablestockcheck.AutoSize = true;
            this.lbl_disablestockcheck.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_disablestockcheck.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_disablestockcheck.Location = new System.Drawing.Point(101, 92);
            this.lbl_disablestockcheck.Name = "lbl_disablestockcheck";
            this.lbl_disablestockcheck.Size = new System.Drawing.Size(115, 15);
            this.lbl_disablestockcheck.TabIndex = 98;
            this.lbl_disablestockcheck.Text = "Enable Stock Check";
            // 
            // lbl_enablewarehousestock
            // 
            this.lbl_enablewarehousestock.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_enablewarehousestock.AutoSize = true;
            this.lbl_enablewarehousestock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_enablewarehousestock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_enablewarehousestock.Location = new System.Drawing.Point(101, 151);
            this.lbl_enablewarehousestock.Name = "lbl_enablewarehousestock";
            this.lbl_enablewarehousestock.Size = new System.Drawing.Size(144, 15);
            this.lbl_enablewarehousestock.TabIndex = 97;
            this.lbl_enablewarehousestock.Text = "Enable Warehouse Stock";
            // 
            // lbl_enableserialno
            // 
            this.lbl_enableserialno.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_enableserialno.AutoSize = true;
            this.lbl_enableserialno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_enableserialno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_enableserialno.Location = new System.Drawing.Point(101, 215);
            this.lbl_enableserialno.Name = "lbl_enableserialno";
            this.lbl_enableserialno.Size = new System.Drawing.Size(96, 15);
            this.lbl_enableserialno.TabIndex = 96;
            this.lbl_enableserialno.Text = "Enable Serial No";
            // 
            // lbl_enablebatch
            // 
            this.lbl_enablebatch.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_enablebatch.AutoSize = true;
            this.lbl_enablebatch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_enablebatch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_enablebatch.Location = new System.Drawing.Point(101, 283);
            this.lbl_enablebatch.Name = "lbl_enablebatch";
            this.lbl_enablebatch.Size = new System.Drawing.Size(78, 15);
            this.lbl_enablebatch.TabIndex = 95;
            this.lbl_enablebatch.Text = "Enable Batch";
            this.lbl_enablebatch.Click += new System.EventHandler(this.lbl_enablebatch_Click);
            // 
            // lbl_disablexpirydate
            // 
            this.lbl_disablexpirydate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_disablexpirydate.AutoSize = true;
            this.lbl_disablexpirydate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_disablexpirydate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_disablexpirydate.Location = new System.Drawing.Point(101, 354);
            this.lbl_disablexpirydate.Name = "lbl_disablexpirydate";
            this.lbl_disablexpirydate.Size = new System.Drawing.Size(108, 15);
            this.lbl_disablexpirydate.TabIndex = 94;
            this.lbl_disablexpirydate.Text = "Disablexpiry Date ";
            // 
            // lbl_exipirymmdd
            // 
            this.lbl_exipirymmdd.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_exipirymmdd.AutoSize = true;
            this.lbl_exipirymmdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_exipirymmdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_exipirymmdd.Location = new System.Drawing.Point(101, 430);
            this.lbl_exipirymmdd.Name = "lbl_exipirymmdd";
            this.lbl_exipirymmdd.Size = new System.Drawing.Size(90, 15);
            this.lbl_exipirymmdd.TabIndex = 93;
            this.lbl_exipirymmdd.Text = "Exipiry MM DD";
            // 
            // lbl_showalterunit
            // 
            this.lbl_showalterunit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_showalterunit.AutoSize = true;
            this.lbl_showalterunit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_showalterunit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_showalterunit.Location = new System.Drawing.Point(101, 506);
            this.lbl_showalterunit.Name = "lbl_showalterunit";
            this.lbl_showalterunit.Size = new System.Drawing.Size(91, 15);
            this.lbl_showalterunit.TabIndex = 92;
            this.lbl_showalterunit.Text = "Showalter Unit";
            // 
            // btn_disablestockcheck
            // 
            this.btn_disablestockcheck.BackColor = System.Drawing.Color.Transparent;
            this.btn_disablestockcheck.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_disablestockcheck.BackgroundImage")));
            this.btn_disablestockcheck.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_disablestockcheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_disablestockcheck.Location = new System.Drawing.Point(37, 87);
            this.btn_disablestockcheck.Name = "btn_disablestockcheck";
            this.btn_disablestockcheck.OffColor = System.Drawing.Color.Gray;
            this.btn_disablestockcheck.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_disablestockcheck.Size = new System.Drawing.Size(35, 20);
            this.btn_disablestockcheck.TabIndex = 88;
            this.btn_disablestockcheck.Value = false;
            // 
            // btn_fenablewarehousestock
            // 
            this.btn_fenablewarehousestock.BackColor = System.Drawing.Color.Transparent;
            this.btn_fenablewarehousestock.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_fenablewarehousestock.BackgroundImage")));
            this.btn_fenablewarehousestock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_fenablewarehousestock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fenablewarehousestock.Location = new System.Drawing.Point(37, 146);
            this.btn_fenablewarehousestock.Name = "btn_fenablewarehousestock";
            this.btn_fenablewarehousestock.OffColor = System.Drawing.Color.Gray;
            this.btn_fenablewarehousestock.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_fenablewarehousestock.Size = new System.Drawing.Size(35, 20);
            this.btn_fenablewarehousestock.TabIndex = 87;
            this.btn_fenablewarehousestock.Value = false;
            // 
            // btn_fenableserialno
            // 
            this.btn_fenableserialno.BackColor = System.Drawing.Color.Transparent;
            this.btn_fenableserialno.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_fenableserialno.BackgroundImage")));
            this.btn_fenableserialno.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_fenableserialno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fenableserialno.Location = new System.Drawing.Point(37, 210);
            this.btn_fenableserialno.Name = "btn_fenableserialno";
            this.btn_fenableserialno.OffColor = System.Drawing.Color.Gray;
            this.btn_fenableserialno.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_fenableserialno.Size = new System.Drawing.Size(35, 20);
            this.btn_fenableserialno.TabIndex = 86;
            this.btn_fenableserialno.Value = false;
            // 
            // btn_fenablebatch
            // 
            this.btn_fenablebatch.BackColor = System.Drawing.Color.Transparent;
            this.btn_fenablebatch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_fenablebatch.BackgroundImage")));
            this.btn_fenablebatch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_fenablebatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fenablebatch.Location = new System.Drawing.Point(37, 278);
            this.btn_fenablebatch.Name = "btn_fenablebatch";
            this.btn_fenablebatch.OffColor = System.Drawing.Color.Gray;
            this.btn_fenablebatch.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_fenablebatch.Size = new System.Drawing.Size(35, 20);
            this.btn_fenablebatch.TabIndex = 85;
            this.btn_fenablebatch.Value = false;
            this.btn_fenablebatch.OnValueChange += new System.EventHandler(this.bunifuiOSSwitch3_OnValueChange);
            // 
            // btn_fdisablexpirydate
            // 
            this.btn_fdisablexpirydate.BackColor = System.Drawing.Color.Transparent;
            this.btn_fdisablexpirydate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_fdisablexpirydate.BackgroundImage")));
            this.btn_fdisablexpirydate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_fdisablexpirydate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fdisablexpirydate.Location = new System.Drawing.Point(37, 349);
            this.btn_fdisablexpirydate.Name = "btn_fdisablexpirydate";
            this.btn_fdisablexpirydate.OffColor = System.Drawing.Color.Gray;
            this.btn_fdisablexpirydate.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_fdisablexpirydate.Size = new System.Drawing.Size(35, 20);
            this.btn_fdisablexpirydate.TabIndex = 84;
            this.btn_fdisablexpirydate.Value = false;
            // 
            // btn_fexipirymmdd
            // 
            this.btn_fexipirymmdd.BackColor = System.Drawing.Color.Transparent;
            this.btn_fexipirymmdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_fexipirymmdd.BackgroundImage")));
            this.btn_fexipirymmdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_fexipirymmdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fexipirymmdd.Location = new System.Drawing.Point(37, 425);
            this.btn_fexipirymmdd.Name = "btn_fexipirymmdd";
            this.btn_fexipirymmdd.OffColor = System.Drawing.Color.Gray;
            this.btn_fexipirymmdd.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_fexipirymmdd.Size = new System.Drawing.Size(35, 20);
            this.btn_fexipirymmdd.TabIndex = 83;
            this.btn_fexipirymmdd.Value = false;
            // 
            // btn_fshowalterunit
            // 
            this.btn_fshowalterunit.BackColor = System.Drawing.Color.Transparent;
            this.btn_fshowalterunit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_fshowalterunit.BackgroundImage")));
            this.btn_fshowalterunit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_fshowalterunit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fshowalterunit.Location = new System.Drawing.Point(37, 501);
            this.btn_fshowalterunit.Name = "btn_fshowalterunit";
            this.btn_fshowalterunit.OffColor = System.Drawing.Color.Gray;
            this.btn_fshowalterunit.OnColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(202)))), ((int)(((byte)(94)))));
            this.btn_fshowalterunit.Size = new System.Drawing.Size(35, 20);
            this.btn_fshowalterunit.TabIndex = 82;
            this.btn_fshowalterunit.Value = false;
            // 
            // bunifuElipse4
            // 
            this.bunifuElipse4.ElipseRadius = 25;
            this.bunifuElipse4.TargetControl = this.btn_close;
            // 
            // bunifuElipse5
            // 
            this.bunifuElipse5.ElipseRadius = 25;
            this.bunifuElipse5.TargetControl = this;
            // 
            // frm_inventorysettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.ClientSize = new System.Drawing.Size(1115, 620);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_hd);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_inventorysettings";
            this.Text = "frm_inventorysettings";
            this.Load += new System.EventHandler(this.frm_inventorysettings_Load);
            this.pnl_hd.ResumeLayout(false);
            this.pnl_hd.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_hd;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse4;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_disablestockcheck;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_fenablewarehousestock;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_fenableserialno;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_fenablebatch;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_fdisablexpirydate;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_fexipirymmdd;
        private Bunifu.Framework.UI.BunifuiOSSwitch btn_fshowalterunit;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse5;
        private System.Windows.Forms.Label lbl_decimal;
        private System.Windows.Forms.Label lbl_disablestockcheck;
        private System.Windows.Forms.Label lbl_enablewarehousestock;
        private System.Windows.Forms.Label lbl_enableserialno;
        private System.Windows.Forms.Label lbl_enablebatch;
        private System.Windows.Forms.Label lbl_disablexpirydate;
        private System.Windows.Forms.Label lbl_exipirymmdd;
        private System.Windows.Forms.Label lbl_showalterunit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.TextBox txt_decimal;
    }
}