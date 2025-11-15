namespace RVM_CMS
{
    partial class frm_Report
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Report));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dgv_Report = new System.Windows.Forms.DataGridView();
            this.Col_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_TimeStamp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_OrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_PersonnelID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Personnel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Items = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.dtp_Date2 = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_Date1 = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Print = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Report)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 8F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1067, 570);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.dgv_Report, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(18, 36);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.31412F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 85.68588F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1032, 523);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // dgv_Report
            // 
            this.dgv_Report.AllowUserToAddRows = false;
            this.dgv_Report.AllowUserToDeleteRows = false;
            this.dgv_Report.AllowUserToResizeColumns = false;
            this.dgv_Report.AllowUserToResizeRows = false;
            this.dgv_Report.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Report.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Report.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Report.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Report.ColumnHeadersHeight = 30;
            this.dgv_Report.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Report.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_No,
            this.Col_TimeStamp,
            this.Col_OrderID,
            this.Col_PersonnelID,
            this.Col_Personnel,
            this.Col_Items,
            this.Col_Total,
            this.Col_Category});
            this.dgv_Report.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Report.GridColor = System.Drawing.SystemColors.ButtonShadow;
            this.dgv_Report.Location = new System.Drawing.Point(0, 74);
            this.dgv_Report.Margin = new System.Windows.Forms.Padding(0);
            this.dgv_Report.MultiSelect = false;
            this.dgv_Report.Name = "dgv_Report";
            this.dgv_Report.ReadOnly = true;
            this.dgv_Report.RowHeadersVisible = false;
            this.dgv_Report.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgv_Report.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Report.Size = new System.Drawing.Size(1032, 449);
            this.dgv_Report.TabIndex = 3;
            this.dgv_Report.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Category_CellContentClick);
            // 
            // Col_No
            // 
            this.Col_No.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Col_No.DefaultCellStyle = dataGridViewCellStyle2;
            this.Col_No.HeaderText = "NO";
            this.Col_No.Name = "Col_No";
            this.Col_No.ReadOnly = true;
            this.Col_No.Width = 61;
            // 
            // Col_TimeStamp
            // 
            this.Col_TimeStamp.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_TimeStamp.HeaderText = "DATE";
            this.Col_TimeStamp.Name = "Col_TimeStamp";
            this.Col_TimeStamp.ReadOnly = true;
            this.Col_TimeStamp.Width = 77;
            // 
            // Col_OrderID
            // 
            this.Col_OrderID.HeaderText = "Order ID";
            this.Col_OrderID.Name = "Col_OrderID";
            this.Col_OrderID.ReadOnly = true;
            this.Col_OrderID.Visible = false;
            // 
            // Col_PersonnelID
            // 
            this.Col_PersonnelID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_PersonnelID.HeaderText = "ID";
            this.Col_PersonnelID.Name = "Col_PersonnelID";
            this.Col_PersonnelID.ReadOnly = true;
            this.Col_PersonnelID.Width = 52;
            // 
            // Col_Personnel
            // 
            this.Col_Personnel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_Personnel.HeaderText = "PERSONNEL";
            this.Col_Personnel.MinimumWidth = 300;
            this.Col_Personnel.Name = "Col_Personnel";
            this.Col_Personnel.ReadOnly = true;
            this.Col_Personnel.Width = 300;
            // 
            // Col_Items
            // 
            this.Col_Items.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Col_Items.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Items.HeaderText = "ITEMS";
            this.Col_Items.MinimumWidth = 300;
            this.Col_Items.Name = "Col_Items";
            this.Col_Items.ReadOnly = true;
            // 
            // Col_Total
            // 
            this.Col_Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Col_Total.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_Total.HeaderText = "TOTAL";
            this.Col_Total.Name = "Col_Total";
            this.Col_Total.ReadOnly = true;
            this.Col_Total.Width = 85;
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
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.2381F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.95238F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.54762F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.2619F));
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel5, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel1, 3, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.MaximumSize = new System.Drawing.Size(0, 68);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1026, 68);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Controls.Add(this.dtp_Date2, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(261, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 2;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.77419F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53.22581F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(260, 62);
            this.tableLayoutPanel5.TabIndex = 1;
            // 
            // dtp_Date2
            // 
            this.dtp_Date2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtp_Date2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_Date2.Location = new System.Drawing.Point(3, 31);
            this.dtp_Date2.Name = "dtp_Date2";
            this.dtp_Date2.RightToLeftLayout = true;
            this.dtp_Date2.Size = new System.Drawing.Size(254, 27);
            this.dtp_Date2.TabIndex = 2;
            this.dtp_Date2.CloseUp += new System.EventHandler(this.dtp_Date2_CloseUp);
            this.dtp_Date2.ValueChanged += new System.EventHandler(this.dtp_Date2_ValueChanged);
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(254, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "Date 2";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.dtp_Date1, 0, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.77419F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53.22581F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(252, 62);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Date 1";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtp_Date1
            // 
            this.dtp_Date1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtp_Date1.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtp_Date1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_Date1.Location = new System.Drawing.Point(3, 31);
            this.dtp_Date1.Name = "dtp_Date1";
            this.dtp_Date1.Size = new System.Drawing.Size(246, 27);
            this.dtp_Date1.TabIndex = 1;
            this.dtp_Date1.CloseUp += new System.EventHandler(this.dtp_Date1_CloseUp);
            this.dtp_Date1.ValueChanged += new System.EventHandler(this.dtp_Date1_ValueChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_Print);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(799, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(224, 62);
            this.panel1.TabIndex = 2;
            // 
            // btn_Print
            // 
            this.btn_Print.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btn_Print.BackColor = System.Drawing.Color.Cyan;
            this.btn_Print.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_Print.FlatAppearance.BorderSize = 0;
            this.btn_Print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Print.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Print.Image = global::RVM_CMS.Properties.Resources.icons8_print_50png;
            this.btn_Print.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Print.Location = new System.Drawing.Point(0, 0);
            this.btn_Print.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Print.MaximumSize = new System.Drawing.Size(230, 68);
            this.btn_Print.Name = "btn_Print";
            this.btn_Print.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.btn_Print.Size = new System.Drawing.Size(224, 62);
            this.btn_Print.TabIndex = 6;
            this.btn_Print.Text = "PRINT";
            this.btn_Print.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Print.UseVisualStyleBackColor = false;
            this.btn_Print.Click += new System.EventHandler(this.btn_Print_Click);
            // 
            // frm_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1067, 570);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frm_Report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report";
            this.Load += new System.EventHandler(this.frm_Report_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Report)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.DateTimePicker dtp_Date2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtp_Date1;
        private System.Windows.Forms.DataGridView dgv_Report;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Print;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_TimeStamp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_OrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_PersonnelID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Personnel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Items;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Category;
    }
}