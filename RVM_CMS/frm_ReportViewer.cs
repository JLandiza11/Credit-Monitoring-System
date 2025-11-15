using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RVM_CMS
{
    public partial class frm_ReportViewer : Form
    {
        // Explicitly initialize dictionary for VS2012 safety
        public Dictionary<string, object> ReportParameters { get; set; }

        DataSet localDS;
        string reportType;

        public frm_ReportViewer(DataSet ds, string type, Dictionary<string, object> parameters)
        {
            InitializeComponent();
            localDS = ds;
            reportType = type;

            if (parameters != null)
                ReportParameters = parameters;
            else
                ReportParameters = new Dictionary<string, object>();
        }

        private void frm_ReportViewer_Load(object sender, EventArgs e)
        {
            if (reportType == "Receipt")
            {
                cr_Receipt report = new cr_Receipt();
                report.SetDataSource(localDS);
                cr_DocViewer.ReportSource = report;
            }
            else if (reportType == "FinalReport")
            {
                cr_SumReport report = new cr_SumReport();
                report.SetDataSource(localDS);
                cr_DocViewer.ReportSource = report;
            }
            else if (reportType == "Report")
            {
                cr_Report report = new cr_Report();

                //// Pass parameters
                //if (ReportParameters != null)
                //{
                //    foreach (KeyValuePair<string, object> param in ReportParameters)
                //    {
                //        report.SetParameterValue(param.Key, param.Value);
                //    }
                //}

                // Set dataset
                report.SetDataSource(localDS);

                // Show in CrystalReportViewer
                cr_DocViewer.ReportSource = report;
                cr_DocViewer.Refresh();
            }
        }
    }
}
