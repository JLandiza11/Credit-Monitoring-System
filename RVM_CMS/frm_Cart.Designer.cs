namespace RVM_CMS
{
    partial class frm_Cart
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
            this.dgv_Cart = new System.Windows.Forms.DataGridView();
            this.lbl_Total = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Col_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_QTY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_dec = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Col_inc = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_Order = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cart)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Cart
            // 
            this.dgv_Cart.AllowUserToAddRows = false;
            this.dgv_Cart.AllowUserToDeleteRows = false;
            this.dgv_Cart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Cart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_No,
            this.Col_Name,
            this.Col_Description,
            this.Col_QTY,
            this.Col_Price,
            this.Col_Total,
            this.Col_dec,
            this.Col_inc});
            this.dgv_Cart.Location = new System.Drawing.Point(91, 57);
            this.dgv_Cart.Name = "dgv_Cart";
            this.dgv_Cart.ReadOnly = true;
            this.dgv_Cart.RowHeadersVisible = false;
            this.dgv_Cart.Size = new System.Drawing.Size(859, 471);
            this.dgv_Cart.TabIndex = 0;
            this.dgv_Cart.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Cart_CellClick);
            // 
            // lbl_Total
            // 
            this.lbl_Total.BackColor = System.Drawing.Color.White;
            this.lbl_Total.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total.Location = new System.Drawing.Point(714, 545);
            this.lbl_Total.Name = "lbl_Total";
            this.lbl_Total.Size = new System.Drawing.Size(236, 32);
            this.lbl_Total.TabIndex = 1;
            this.lbl_Total.Text = "0.00";
            this.lbl_Total.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(644, 549);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Total: ";
            // 
            // Col_No
            // 
            this.Col_No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_No.HeaderText = "NO";
            this.Col_No.Name = "Col_No";
            this.Col_No.ReadOnly = true;
            this.Col_No.Width = 61;
            // 
            // Col_Name
            // 
            this.Col_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_Name.HeaderText = "NAME";
            this.Col_Name.Name = "Col_Name";
            this.Col_Name.ReadOnly = true;
            // 
            // Col_Description
            // 
            this.Col_Description.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_Description.HeaderText = "DESCRIPTION";
            this.Col_Description.Name = "Col_Description";
            this.Col_Description.ReadOnly = true;
            this.Col_Description.Width = 140;
            // 
            // Col_QTY
            // 
            this.Col_QTY.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_QTY.HeaderText = "QTY";
            this.Col_QTY.Name = "Col_QTY";
            this.Col_QTY.ReadOnly = true;
            this.Col_QTY.Width = 68;
            // 
            // Col_Price
            // 
            this.Col_Price.HeaderText = "Price";
            this.Col_Price.Name = "Col_Price";
            this.Col_Price.ReadOnly = true;
            this.Col_Price.Visible = false;
            // 
            // Col_Total
            // 
            this.Col_Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_Total.HeaderText = "Total";
            this.Col_Total.Name = "Col_Total";
            this.Col_Total.ReadOnly = true;
            this.Col_Total.Width = 74;
            // 
            // Col_dec
            // 
            this.Col_dec.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_dec.HeaderText = "";
            this.Col_dec.Name = "Col_dec";
            this.Col_dec.ReadOnly = true;
            this.Col_dec.Text = "-";
            this.Col_dec.UseColumnTextForButtonValue = true;
            this.Col_dec.Width = 5;
            // 
            // Col_inc
            // 
            this.Col_inc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_inc.HeaderText = "";
            this.Col_inc.Name = "Col_inc";
            this.Col_inc.ReadOnly = true;
            this.Col_inc.Text = "+";
            this.Col_inc.UseColumnTextForButtonValue = true;
            this.Col_inc.Width = 5;
            // 
            // btn_Order
            // 
            this.btn_Order.Location = new System.Drawing.Point(718, 600);
            this.btn_Order.Name = "btn_Order";
            this.btn_Order.Size = new System.Drawing.Size(232, 37);
            this.btn_Order.TabIndex = 3;
            this.btn_Order.Text = "ORDER";
            this.btn_Order.UseVisualStyleBackColor = true;
            // 
            // frm_Cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 681);
            this.Controls.Add(this.btn_Order);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_Total);
            this.Controls.Add(this.dgv_Cart);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frm_Cart";
            this.Text = "Cart";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_Cart_FormClosing);
            this.Load += new System.EventHandler(this.frm_Cart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Cart;
        private System.Windows.Forms.Label lbl_Total;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_QTY;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Total;
        private System.Windows.Forms.DataGridViewButtonColumn Col_dec;
        private System.Windows.Forms.DataGridViewButtonColumn Col_inc;
        private System.Windows.Forms.Button btn_Order;
    }
}