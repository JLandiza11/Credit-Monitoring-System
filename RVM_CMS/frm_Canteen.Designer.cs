namespace RVM_CMS
{
    partial class frm_Canteen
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
            this.fp_Products = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Cart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // fp_Products
            // 
            this.fp_Products.AutoScroll = true;
            this.fp_Products.Location = new System.Drawing.Point(371, 79);
            this.fp_Products.Name = "fp_Products";
            this.fp_Products.Size = new System.Drawing.Size(892, 590);
            this.fp_Products.TabIndex = 0;
            // 
            // btn_Cart
            // 
            this.btn_Cart.Location = new System.Drawing.Point(989, 15);
            this.btn_Cart.Name = "btn_Cart";
            this.btn_Cart.Size = new System.Drawing.Size(186, 40);
            this.btn_Cart.TabIndex = 1;
            this.btn_Cart.Text = "Cart";
            this.btn_Cart.UseVisualStyleBackColor = true;
            this.btn_Cart.Click += new System.EventHandler(this.btn_Cart_Click);
            // 
            // frm_Canteen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.btn_Cart);
            this.Controls.Add(this.fp_Products);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frm_Canteen";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frm_Canteen_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel fp_Products;
        private System.Windows.Forms.Button btn_Cart;
    }
}

