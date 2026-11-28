namespace Manishee
{
    partial class frm_message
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
            this.pnl_head = new System.Windows.Forms.Panel();
            this.lbl_heading = new System.Windows.Forms.Label();
            this.pnl_body = new System.Windows.Forms.Panel();
            this.btn_testconnection = new System.Windows.Forms.Button();
            this.lbl_message = new System.Windows.Forms.Label();
            this.pic_save = new System.Windows.Forms.PictureBox();
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnl_head.SuspendLayout();
            this.pnl_body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_save)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_head
            // 
            this.pnl_head.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(95)))), ((int)(((byte)(216)))));
            this.pnl_head.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_head.Controls.Add(this.lbl_heading);
            this.pnl_head.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_head.Location = new System.Drawing.Point(0, 0);
            this.pnl_head.Name = "pnl_head";
            this.pnl_head.Size = new System.Drawing.Size(431, 44);
            this.pnl_head.TabIndex = 0;
            // 
            // lbl_heading
            // 
            this.lbl_heading.AutoSize = true;
            this.lbl_heading.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_heading.Location = new System.Drawing.Point(11, 7);
            this.lbl_heading.Name = "lbl_heading";
            this.lbl_heading.Size = new System.Drawing.Size(46, 21);
            this.lbl_heading.TabIndex = 20;
            this.lbl_heading.Text = "Manishee";
            // 
            // pnl_body
            // 
            this.pnl_body.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnl_body.Controls.Add(this.btn_testconnection);
            this.pnl_body.Controls.Add(this.lbl_message);
            this.pnl_body.Controls.Add(this.pic_save);
            this.pnl_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_body.Location = new System.Drawing.Point(0, 44);
            this.pnl_body.Name = "pnl_body";
            this.pnl_body.Size = new System.Drawing.Size(431, 185);
            this.pnl_body.TabIndex = 1;
            // 
            // btn_testconnection
            // 
            this.btn_testconnection.BackColor = System.Drawing.Color.Lime;
            this.btn_testconnection.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_testconnection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.btn_testconnection.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_testconnection.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_testconnection.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btn_testconnection.Location = new System.Drawing.Point(146, 125);
            this.btn_testconnection.Name = "btn_testconnection";
            this.btn_testconnection.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btn_testconnection.Size = new System.Drawing.Size(123, 30);
            this.btn_testconnection.TabIndex = 22;
            this.btn_testconnection.Text = "OK";
            this.btn_testconnection.UseVisualStyleBackColor = false;
            this.btn_testconnection.Click += new System.EventHandler(this.btn_testconnection_Click);
            // 
            // lbl_message
            // 
            this.lbl_message.AutoSize = true;
            this.lbl_message.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_message.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(239)))), ((int)(((byte)(239)))));
            this.lbl_message.Location = new System.Drawing.Point(140, 87);
            this.lbl_message.Name = "lbl_message";
            this.lbl_message.Size = new System.Drawing.Size(145, 21);
            this.lbl_message.TabIndex = 21;
            this.lbl_message.Text = "Saved Sucessfully";
            // 
            // pic_save
            // 
            this.pic_save.BackgroundImage = global::Manishee.Properties.Resources.checked__1_;
            this.pic_save.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic_save.Location = new System.Drawing.Point(130, 11);
            this.pic_save.Name = "pic_save";
            this.pic_save.Size = new System.Drawing.Size(158, 69);
            this.pic_save.TabIndex = 0;
            this.pic_save.TabStop = false;
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 25;
            this.bunifuElipse1.TargetControl = this;
            // 
            // frm_message
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(140)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(431, 229);
            this.Controls.Add(this.pnl_body);
            this.Controls.Add(this.pnl_head);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_message";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Message - Manishee";
            this.Load += new System.EventHandler(this.frm_message_Load);
            this.pnl_head.ResumeLayout(false);
            this.pnl_head.PerformLayout();
            this.pnl_body.ResumeLayout(false);
            this.pnl_body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_save)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_head;
        private System.Windows.Forms.Panel pnl_body;
        private System.Windows.Forms.PictureBox pic_save;
        private System.Windows.Forms.Label lbl_message;
        private System.Windows.Forms.Button btn_testconnection;
        private System.Windows.Forms.Label lbl_heading;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
    }
}