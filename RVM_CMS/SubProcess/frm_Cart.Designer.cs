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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Order = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Total = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Col_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_CID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_QTY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_dec = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Col_inc = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cart)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv_Cart
            // 
            this.dgv_Cart.AllowUserToAddRows = false;
            this.dgv_Cart.AllowUserToDeleteRows = false;
            this.dgv_Cart.AllowUserToResizeColumns = false;
            this.dgv_Cart.AllowUserToResizeRows = false;
            this.dgv_Cart.BackgroundColor = System.Drawing.Color.Bisque;
            this.dgv_Cart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Cart.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgv_Cart.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgv_Cart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Cart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_No,
            this.Col_ID,
            this.Col_Name,
            this.Col_Description,
            this.Col_CID,
            this.Col_Category,
            this.Col_QTY,
            this.Col_Price,
            this.Col_Total,
            this.Col_dec,
            this.Col_inc});
            this.dgv_Cart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Cart.Location = new System.Drawing.Point(0, 0);
            this.dgv_Cart.Name = "dgv_Cart";
            this.dgv_Cart.ReadOnly = true;
            this.dgv_Cart.RowHeadersVisible = false;
            this.dgv_Cart.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgv_Cart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Cart.Size = new System.Drawing.Size(989, 506);
            this.dgv_Cart.TabIndex = 0;
            this.dgv_Cart.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Cart_CellClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_Order);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lbl_Total);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 506);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(989, 109);
            this.panel1.TabIndex = 1;
            // 
            // btn_Order
            // 
            this.btn_Order.BackColor = System.Drawing.Color.Cyan;
            this.btn_Order.FlatAppearance.BorderSize = 0;
            this.btn_Order.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Order.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Order.Location = new System.Drawing.Point(745, 56);
            this.btn_Order.Name = "btn_Order";
            this.btn_Order.Size = new System.Drawing.Size(232, 41);
            this.btn_Order.TabIndex = 6;
            this.btn_Order.Text = "ORDER";
            this.btn_Order.UseVisualStyleBackColor = false;
            this.btn_Order.Click += new System.EventHandler(this.btn_Order_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(671, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 23);
            this.label1.TabIndex = 5;
            this.label1.Text = "Total: ";
            // 
            // lbl_Total
            // 
            this.lbl_Total.BackColor = System.Drawing.Color.White;
            this.lbl_Total.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total.Location = new System.Drawing.Point(741, 12);
            this.lbl_Total.Name = "lbl_Total";
            this.lbl_Total.Size = new System.Drawing.Size(236, 32);
            this.lbl_Total.TabIndex = 4;
            this.lbl_Total.Text = "0.00";
            this.lbl_Total.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgv_Cart);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(989, 506);
            this.panel2.TabIndex = 2;
            // 
            // Col_No
            // 
            this.Col_No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_No.HeaderText = "NO";
            this.Col_No.Name = "Col_No";
            this.Col_No.ReadOnly = true;
            this.Col_No.Width = 61;
            // 
            // Col_ID
            // 
            this.Col_ID.HeaderText = "ID";
            this.Col_ID.Name = "Col_ID";
            this.Col_ID.ReadOnly = true;
            this.Col_ID.Visible = false;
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
            // Col_CID
            // 
            this.Col_CID.HeaderText = "CID";
            this.Col_CID.Name = "Col_CID";
            this.Col_CID.ReadOnly = true;
            this.Col_CID.Visible = false;
            // 
            // Col_Category
            // 
            this.Col_Category.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_Category.HeaderText = "Category";
            this.Col_Category.Name = "Col_Category";
            this.Col_Category.ReadOnly = true;
            this.Col_Category.Visible = false;
            this.Col_Category.Width = 110;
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
            // frm_Cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(989, 615);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Cart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cart";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_Cart_FormClosing);
            this.Load += new System.EventHandler(this.frm_Cart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cart)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Cart;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Order;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Total;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_CID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_QTY;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Total;
        private System.Windows.Forms.DataGridViewButtonColumn Col_dec;
        private System.Windows.Forms.DataGridViewButtonColumn Col_inc;
    }
}