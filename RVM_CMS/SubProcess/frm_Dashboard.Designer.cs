namespace RVM_CMS
{
    partial class frm_Dashboard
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
            this.fp_Dashboard = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // fp_Dashboard
            // 
            this.fp_Dashboard.AutoScroll = true;
            this.fp_Dashboard.BackColor = System.Drawing.Color.FloralWhite;
            this.fp_Dashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fp_Dashboard.Location = new System.Drawing.Point(0, 0);
            this.fp_Dashboard.Name = "fp_Dashboard";
            this.fp_Dashboard.Size = new System.Drawing.Size(1060, 623);
            this.fp_Dashboard.TabIndex = 0;
            // 
            // frm_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 623);
            this.Controls.Add(this.fp_Dashboard);
            this.Name = "frm_Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.frm_Dashboard_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel fp_Dashboard;
    }
}