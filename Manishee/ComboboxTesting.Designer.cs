namespace Manishee
{
    partial class ComboboxTesting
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
            this.cmb_customer = new System.Windows.Forms.ComboBox();
            this.btn_SendPdf = new System.Windows.Forms.Button();
            this.txt_txtPhone = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // cmb_customer
            // 
            this.cmb_customer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_customer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_customer.DropDownWidth = 350;
            this.cmb_customer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_customer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_customer.FormattingEnabled = true;
            this.cmb_customer.Location = new System.Drawing.Point(162, 64);
            this.cmb_customer.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_customer.Name = "cmb_customer";
            this.cmb_customer.Size = new System.Drawing.Size(252, 28);
            this.cmb_customer.TabIndex = 6;
            this.cmb_customer.SelectionChangeCommitted += new System.EventHandler(this.cmb_customer_SelectionChangeCommitted);
            this.cmb_customer.TextChanged += new System.EventHandler(this.cmb_customer_TextChanged);
            this.cmb_customer.DragDrop += new System.Windows.Forms.DragEventHandler(this.cmb_customer_DragDrop);
            // 
            // btn_SendPdf
            // 
            this.btn_SendPdf.Location = new System.Drawing.Point(448, 147);
            this.btn_SendPdf.Name = "btn_SendPdf";
            this.btn_SendPdf.Size = new System.Drawing.Size(128, 77);
            this.btn_SendPdf.TabIndex = 7;
            this.btn_SendPdf.Text = "button1";
            this.btn_SendPdf.UseVisualStyleBackColor = true;
            this.btn_SendPdf.Click += new System.EventHandler(this.btn_SendPdf_Click);
            // 
            // txt_txtPhone
            // 
            this.txt_txtPhone.Location = new System.Drawing.Point(152, 246);
            this.txt_txtPhone.Name = "txt_txtPhone";
            this.txt_txtPhone.Size = new System.Drawing.Size(311, 22);
            this.txt_txtPhone.TabIndex = 8;
            // 
            // ComboboxTesting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txt_txtPhone);
            this.Controls.Add(this.btn_SendPdf);
            this.Controls.Add(this.cmb_customer);
            this.Name = "ComboboxTesting";
            this.Text = "ComboboxTesting";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmb_customer;
        private System.Windows.Forms.Button btn_SendPdf;
        private System.Windows.Forms.TextBox txt_txtPhone;
    }
}