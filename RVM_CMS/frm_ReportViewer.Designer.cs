namespace RVM_CMS
{
    partial class frm_ReportViewer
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
            this.cr_DocViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.SuspendLayout();
            // 
            // cr_DocViewer
            // 
            this.cr_DocViewer.ActiveViewIndex = -1;
            this.cr_DocViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cr_DocViewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.cr_DocViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cr_DocViewer.Location = new System.Drawing.Point(0, 0);
            this.cr_DocViewer.Name = "cr_DocViewer";
            this.cr_DocViewer.ShowCloseButton = false;
            this.cr_DocViewer.ShowCopyButton = false;
            this.cr_DocViewer.ShowExportButton = false;
            this.cr_DocViewer.ShowLogo = false;
            this.cr_DocViewer.ShowParameterPanelButton = false;
            this.cr_DocViewer.ShowRefreshButton = false;
            this.cr_DocViewer.Size = new System.Drawing.Size(1117, 619);
            this.cr_DocViewer.TabIndex = 0;
            this.cr_DocViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // frm_ReportViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1117, 619);
            this.Controls.Add(this.cr_DocViewer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frm_ReportViewer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report Viewer";
            this.Load += new System.EventHandler(this.frm_ReportViewer_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public CrystalDecisions.Windows.Forms.CrystalReportViewer cr_DocViewer;

    }
}