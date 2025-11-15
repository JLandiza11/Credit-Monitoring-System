namespace RVM_CMS
{
    partial class uc_ProductItem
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pb_ProductImage = new System.Windows.Forms.PictureBox();
            this.lbl_ProductName = new System.Windows.Forms.Label();
            this.lbl_Description = new System.Windows.Forms.Label();
            this.txt_Qty = new System.Windows.Forms.TextBox();
            this.btn_Increment = new System.Windows.Forms.Button();
            this.btn_Decrement = new System.Windows.Forms.Button();
            this.lbl_Price = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb_ProductImage)).BeginInit();
            this.SuspendLayout();
            // 
            // pb_ProductImage
            // 
            this.pb_ProductImage.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pb_ProductImage.Location = new System.Drawing.Point(16, 16);
            this.pb_ProductImage.Margin = new System.Windows.Forms.Padding(5);
            this.pb_ProductImage.Name = "pb_ProductImage";
            this.pb_ProductImage.Size = new System.Drawing.Size(214, 183);
            this.pb_ProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_ProductImage.TabIndex = 0;
            this.pb_ProductImage.TabStop = false;
            // 
            // lbl_ProductName
            // 
            this.lbl_ProductName.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ProductName.Location = new System.Drawing.Point(16, 204);
            this.lbl_ProductName.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_ProductName.Name = "lbl_ProductName";
            this.lbl_ProductName.Size = new System.Drawing.Size(214, 47);
            this.lbl_ProductName.TabIndex = 1;
            this.lbl_ProductName.Text = "label1";
            this.lbl_ProductName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbl_Description
            // 
            this.lbl_Description.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Description.Location = new System.Drawing.Point(16, 251);
            this.lbl_Description.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_Description.Name = "lbl_Description";
            this.lbl_Description.Size = new System.Drawing.Size(214, 38);
            this.lbl_Description.TabIndex = 1;
            this.lbl_Description.Text = "label1";
            this.lbl_Description.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txt_Qty
            // 
            this.txt_Qty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txt_Qty.Font = new System.Drawing.Font("Century Gothic", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Qty.Location = new System.Drawing.Point(70, 334);
            this.txt_Qty.Name = "txt_Qty";
            this.txt_Qty.Size = new System.Drawing.Size(100, 29);
            this.txt_Qty.TabIndex = 2;
            this.txt_Qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Increment
            // 
            this.btn_Increment.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btn_Increment.FlatAppearance.BorderSize = 0;
            this.btn_Increment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Increment.Location = new System.Drawing.Point(176, 334);
            this.btn_Increment.Name = "btn_Increment";
            this.btn_Increment.Size = new System.Drawing.Size(34, 29);
            this.btn_Increment.TabIndex = 3;
            this.btn_Increment.Text = "+";
            this.btn_Increment.UseVisualStyleBackColor = false;
            this.btn_Increment.Click += new System.EventHandler(this.btn_Increment_Click);
            // 
            // btn_Decrement
            // 
            this.btn_Decrement.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btn_Decrement.FlatAppearance.BorderSize = 0;
            this.btn_Decrement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Decrement.Location = new System.Drawing.Point(30, 334);
            this.btn_Decrement.Name = "btn_Decrement";
            this.btn_Decrement.Size = new System.Drawing.Size(34, 29);
            this.btn_Decrement.TabIndex = 4;
            this.btn_Decrement.Text = "-";
            this.btn_Decrement.UseVisualStyleBackColor = false;
            this.btn_Decrement.Click += new System.EventHandler(this.btn_Decrement_Click);
            // 
            // lbl_Price
            // 
            this.lbl_Price.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Price.Location = new System.Drawing.Point(15, 289);
            this.lbl_Price.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_Price.Name = "lbl_Price";
            this.lbl_Price.Size = new System.Drawing.Size(214, 29);
            this.lbl_Price.TabIndex = 5;
            this.lbl_Price.Text = "0.00";
            this.lbl_Price.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Price.Click += new System.EventHandler(this.lbl_Price_Click);
            // 
            // uc_ProductItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.Controls.Add(this.lbl_Price);
            this.Controls.Add(this.btn_Decrement);
            this.Controls.Add(this.btn_Increment);
            this.Controls.Add(this.txt_Qty);
            this.Controls.Add(this.lbl_Description);
            this.Controls.Add(this.lbl_ProductName);
            this.Controls.Add(this.pb_ProductImage);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "uc_ProductItem";
            this.Size = new System.Drawing.Size(248, 379);
            this.Load += new System.EventHandler(this.uc_ProductItem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_ProductImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_Qty;
        private System.Windows.Forms.Button btn_Increment;
        private System.Windows.Forms.Button btn_Decrement;
        public System.Windows.Forms.PictureBox pb_ProductImage;
        public System.Windows.Forms.Label lbl_ProductName;
        public System.Windows.Forms.Label lbl_Description;
        public System.Windows.Forms.Label lbl_Price;
    }
}
