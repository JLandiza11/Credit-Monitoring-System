namespace RVM_CMS
{
    partial class frm_Logs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Logs));
            this.dgv_Logs = new System.Windows.Forms.DataGridView();
            this.Col_No = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_TimeStamp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_TID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Personnel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Logs)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_Logs
            // 
            this.dgv_Logs.AllowUserToAddRows = false;
            this.dgv_Logs.AllowUserToDeleteRows = false;
            this.dgv_Logs.AllowUserToResizeColumns = false;
            this.dgv_Logs.AllowUserToResizeRows = false;
            this.dgv_Logs.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Logs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv_Logs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Logs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Logs.ColumnHeadersHeight = 30;
            this.dgv_Logs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Logs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_No,
            this.Col_TimeStamp,
            this.Col_ID,
            this.Col_TID,
            this.Col_Personnel,
            this.Col_Total});
            this.dgv_Logs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Logs.GridColor = System.Drawing.SystemColors.ButtonShadow;
            this.dgv_Logs.Location = new System.Drawing.Point(0, 0);
            this.dgv_Logs.Margin = new System.Windows.Forms.Padding(0);
            this.dgv_Logs.MultiSelect = false;
            this.dgv_Logs.Name = "dgv_Logs";
            this.dgv_Logs.ReadOnly = true;
            this.dgv_Logs.RowHeadersVisible = false;
            this.dgv_Logs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgv_Logs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Logs.Size = new System.Drawing.Size(923, 655);
            this.dgv_Logs.TabIndex = 4;
            this.dgv_Logs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Report_CellContentClick);
            this.dgv_Logs.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgv_Logs_CellMouseClick);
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
            // Col_ID
            // 
            this.Col_ID.HeaderText = "ID";
            this.Col_ID.Name = "Col_ID";
            this.Col_ID.ReadOnly = true;
            this.Col_ID.Visible = false;
            // 
            // Col_TID
            // 
            this.Col_TID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.Col_TID.HeaderText = "T_ID";
            this.Col_TID.Name = "Col_TID";
            this.Col_TID.ReadOnly = true;
            this.Col_TID.Visible = false;
            this.Col_TID.Width = 68;
            // 
            // Col_Personnel
            // 
            this.Col_Personnel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_Personnel.HeaderText = "PERSONNEL";
            this.Col_Personnel.MinimumWidth = 300;
            this.Col_Personnel.Name = "Col_Personnel";
            this.Col_Personnel.ReadOnly = true;
            // 
            // Col_Total
            // 
            this.Col_Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Col_Total.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Total.HeaderText = "TOTAL";
            this.Col_Total.Name = "Col_Total";
            this.Col_Total.ReadOnly = true;
            this.Col_Total.Width = 85;
            // 
            // frm_Logs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 655);
            this.Controls.Add(this.dgv_Logs);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frm_Logs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EXPORT FORM";
            this.Load += new System.EventHandler(this.frm_Logs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Logs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_Logs;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_No;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_TimeStamp;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_TID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Personnel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Total;
    }
}