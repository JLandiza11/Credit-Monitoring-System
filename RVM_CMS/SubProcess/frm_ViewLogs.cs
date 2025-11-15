using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RVM_CMS
{
    public partial class frm_ViewLogs : Form
    {
        public frm_ViewLogs()
        {
            InitializeComponent();
        }
        public string id;
        private void frm_ViewLogs_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(id))
            {
                LoadExportDetails(Convert.ToInt32(id));
            }
        }
        private void LoadExportDetails(int fID)
        {
            dgv_ViewLogs.Rows.Clear();

            Transaction t = new Transaction();
            List<FinalReportLog> details = t.GetFinalReportDetailsByID(fID);

            int no = 1;
            foreach (var log in details)
            {
                dgv_ViewLogs.Rows.Add(
                    no++,
                    log.TransactionIDs,
                    log.PersonnelName,
                    log.CreditedAmount.ToString("N2")
                );
            }
        }

        private void btn_Print_Click(object sender, EventArgs e)
        {
            if (dgv_ViewLogs == null || dgv_ViewLogs.Rows.Count == 0)
            {
                MessageBox.Show("No data available to print!", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataSet ds = new DataSet();
                DataTable dt = new DataTable("LogsReport");

                // Define columns (adjust these to match your dgv_ViewLogs columns)
                dt.Columns.Add("No", typeof(string));
                dt.Columns.Add("PersonnelName", typeof(string));
                dt.Columns.Add("Total", typeof(decimal));

                int no = 1;

                foreach (DataGridViewRow row in dgv_ViewLogs.Rows)
                {
                    if (row.IsNewRow) continue;

                    string personnelName = "";
                    decimal total = 0;



                    if (row.Cells["Col_Personnel"].Value != null)
                        personnelName = row.Cells["Col_Personnel"].Value.ToString();

                    if (row.Cells["Col_Total"].Value != null)
                        decimal.TryParse(row.Cells["Col_Total"].Value.ToString(), out total);

                    dt.Rows.Add(no.ToString(), personnelName, total);
                    no++;
                }

                ds.Tables.Add(dt);
                ds.WriteXmlSchema("LogsReportSchema.xml");

                // Load Crystal Report
                cr_Report report = new cr_Report();
                report.SetDataSource(ds);

                frm_ReportViewer reportViewer = new frm_ReportViewer(ds, "FinalReport", null);
                reportViewer.cr_DocViewer.ReportSource = report;
                reportViewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing report:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
