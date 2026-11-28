namespace Manishee
{
    partial class frm_customization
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.btn_close = new System.Windows.Forms.Button();
            this.pnl_bottom = new System.Windows.Forms.Panel();
            this.pnl_center = new System.Windows.Forms.Panel();
            this.tab_master = new System.Windows.Forms.TabControl();
            this.tab_attachments = new System.Windows.Forms.TabPage();
            this.tab_custom1 = new System.Windows.Forms.TabPage();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.bunifuElipse2 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_top.SuspendLayout();
            this.pnl_center.SuspendLayout();
            this.tab_master.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Controls.Add(this.btn_close);
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1036, 53);
            this.pnl_top.TabIndex = 0;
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
            this.btn_close.Location = new System.Drawing.Point(773, 12);
            this.btn_close.Name = "btn_close";
            this.btn_close.Padding = new System.Windows.Forms.Padding(1, 0, 5, 0);
            this.btn_close.Size = new System.Drawing.Size(85, 29);
            this.btn_close.TabIndex = 59;
            this.btn_close.TabStop = false;
            this.btn_close.Text = "      &Close";
            this.btn_close.UseVisualStyleBackColor = false;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // pnl_bottom
            // 
            this.pnl_bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_bottom.Location = new System.Drawing.Point(0, 530);
            this.pnl_bottom.Name = "pnl_bottom";
            this.pnl_bottom.Size = new System.Drawing.Size(1036, 120);
            this.pnl_bottom.TabIndex = 1;
            // 
            // pnl_center
            // 
            this.pnl_center.Controls.Add(this.tab_master);
            this.pnl_center.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_center.Location = new System.Drawing.Point(0, 53);
            this.pnl_center.Name = "pnl_center";
            this.pnl_center.Size = new System.Drawing.Size(1036, 477);
            this.pnl_center.TabIndex = 2;
            // 
            // tab_master
            // 
            this.tab_master.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.tab_master.Controls.Add(this.tab_attachments);
            this.tab_master.Controls.Add(this.tab_custom1);
            this.tab_master.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_master.Location = new System.Drawing.Point(0, 0);
            this.tab_master.Name = "tab_master";
            this.tab_master.SelectedIndex = 0;
            this.tab_master.Size = new System.Drawing.Size(1036, 477);
            this.tab_master.TabIndex = 0;
            // 
            // tab_attachments
            // 
            this.tab_attachments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_attachments.Location = new System.Drawing.Point(4, 4);
            this.tab_attachments.Name = "tab_attachments";
            this.tab_attachments.Padding = new System.Windows.Forms.Padding(3);
            this.tab_attachments.Size = new System.Drawing.Size(1028, 451);
            this.tab_attachments.TabIndex = 0;
            this.tab_attachments.Text = "Attachments";
            // 
            // tab_custom1
            // 
            this.tab_custom1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.tab_custom1.Location = new System.Drawing.Point(4, 4);
            this.tab_custom1.Name = "tab_custom1";
            this.tab_custom1.Padding = new System.Windows.Forms.Padding(3);
            this.tab_custom1.Size = new System.Drawing.Size(1028, 451);
            this.tab_custom1.TabIndex = 1;
            this.tab_custom1.Text = "Custom";
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this.btn_close;
            // 
            // bunifuElipse2
            // 
            this.bunifuElipse2.ElipseRadius = 25;
            this.bunifuElipse2.TargetControl = this;
            // 
            // frm_customization
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1036, 650);
            this.Controls.Add(this.pnl_center);
            this.Controls.Add(this.pnl_bottom);
            this.Controls.Add(this.pnl_top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_customization";
            this.Text = "frm_customization";
            this.Load += new System.EventHandler(this.frm_customization_Load);
            this.pnl_top.ResumeLayout(false);
            this.pnl_center.ResumeLayout(false);
            this.tab_master.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Panel pnl_bottom;
        private System.Windows.Forms.Panel pnl_center;
        private System.Windows.Forms.TabControl tab_master;
        private System.Windows.Forms.TabPage tab_attachments;
        private System.Windows.Forms.TabPage tab_custom1;
        private System.Windows.Forms.Button btn_close;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse2;
    }
}