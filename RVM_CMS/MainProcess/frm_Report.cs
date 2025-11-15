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
    public partial class frm_Report : Form
    {

        //private DBconn db;
        //private List<ReportRow> currentReportRows;
        //private DateTime reportStartDate;
        //private DateTime reportEndDate;

        public frm_Report()
        {
            InitializeComponent();
        }

        private void dgv_Category_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frm_Report_Load(object sender, EventArgs e)
        {
            
            LoadSampleData();
            ApplyDateFilter();
        }

        Transaction report = new Transaction();
        private void LoadSampleData()
        {
            dgv_Report.Rows.Clear();
            
            report.LoadReport(dgv_Report, dtp_Date1.Value, dtp_Date2.Value);
          
        }


        private class PersonnelTotal
        {
            public decimal TotalSum { get; set; }
            public int FirstRowIndex { get; set; }
        }

        private void FilterSumAndCollapse(DateTime date1, DateTime date2)
        {
            // Ensure TotalReport column exists
            if (!dgv_Report.Columns.Contains("TotalReport"))
                dgv_Report.Columns.Add("TotalReport", "TotalReport");

            // Dictionary to store sum per PersonnelID and first row index
            Dictionary<string, PersonnelTotal> totals = new Dictionary<string, PersonnelTotal>();

            // Loop through rows to calculate totals and hide duplicates
            for (int i = 0; i < dgv_Report.Rows.Count; i++)
            {
                DataGridViewRow row = dgv_Report.Rows[i];
                if (row.IsNewRow) continue;

                // Parse values
                DateTime rowDate;
                decimal rowTotal;

                if (!DateTime.TryParse(row.Cells["Timestamp"].Value.ToString(), out rowDate)) continue;
                if (!decimal.TryParse(row.Cells["Total"].Value.ToString(), out rowTotal)) continue;

                // Skip rows with Total <= 0 or outside date range
                if (rowTotal <= 0 || rowDate < date1 || rowDate > date2)
                {
                    row.Visible = false;
                    continue;
                }

                string personnelID = row.Cells["PersonnelID"].Value.ToString();

                if (totals.ContainsKey(personnelID))
                {
                    // Add total to the first row
                    totals[personnelID].TotalSum += rowTotal;

                    // Merge data into first row
                    int firstIndex = totals[personnelID].FirstRowIndex;
                    DataGridViewRow firstRow = dgv_Report.Rows[firstIndex];

                    firstRow.Cells["OrderID"].Value += ", " + row.Cells["OrderID"].Value.ToString();
                    firstRow.Cells["ItemNames"].Value += ", " + row.Cells["ItemNames"].Value.ToString();
                    firstRow.Cells["Total"].Value = Convert.ToDecimal(firstRow.Cells["Total"].Value) + rowTotal;
                    firstRow.Cells["Timestamp"].Value += ", " + row.Cells["Timestamp"].Value.ToString();

                    // Hide the duplicate row
                    row.Visible = false;
                }
                else
                {
                    // First occurrence
                    totals[personnelID] = new PersonnelTotal { TotalSum = rowTotal, FirstRowIndex = i };
                    row.Visible = true;
                }
            }

            // Fill TotalReport in the first row of each personnel
            foreach (KeyValuePair<string, PersonnelTotal> kvp in totals)
            {
                int rowIndex = kvp.Value.FirstRowIndex;
                dgv_Report.Rows[rowIndex].Cells["TotalReport"].Value = kvp.Value.TotalSum;
            }
        }



        private void ApplyDateFilter()
        {
            // Get start date
            DateTime date1 = dtp_Date1.Checked ? dtp_Date1.Value.Date : DateTime.Today;
            DateTime date2 = dtp_Date2.Checked ? dtp_Date2.Value.Date.AddDays(1) : DateTime.Today.AddDays(1);


            // Ensure date1 <= date2
            if (date1 > date2)
            {
                DateTime temp = date1;
                date1 = date2;
                date2 = temp;
            }

            // ✅ Pass DateTime values (not DateTimePicker controls)
            report.LoadReport(dgv_Report, date1, date2);
        }


        private void dtp_Date2_ValueChanged(object sender, EventArgs e)
        {
            ApplyDateFilter();
        }

        private void dtp_Date1_ValueChanged(object sender, EventArgs e)
        {
            ApplyDateFilter();
        }

        private void dtp_Date2_CloseUp(object sender, EventArgs e)
        {
            ApplyDateFilter();
        }

        private void dtp_Date1_CloseUp(object sender, EventArgs e)
        {
            ApplyDateFilter();
        }
        private void btn_Print_Click(object sender, EventArgs e)
        {
            if (dgv_Report == null || dgv_Report.Rows.Count == 0)
            {
                MessageBox.Show("No data available to print!", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ----------- DATE RANGE -----------
            DateTime reportStartDate = dtp_Date1.Checked ? dtp_Date1.Value.Date : DateTime.Today;
            DateTime reportEndDate = dtp_Date2.Checked ? dtp_Date2.Value.Date : DateTime.Today;

            if (reportStartDate > reportEndDate)
            {
                DateTime temp = reportStartDate;
                reportStartDate = reportEndDate;
                reportEndDate = temp;
            }

            try
            {
                DataSet ds = new DataSet();

                // ----------- TABLE STRUCTURE -----------
                DataTable dt = new DataTable("TransactionReport");
                dt.Columns.Add("No", typeof(string));
                dt.Columns.Add("OrderID", typeof(string));
                dt.Columns.Add("PersonnelID", typeof(string));
                dt.Columns.Add("PersonnelName", typeof(string));
                dt.Columns.Add("ItemName", typeof(string));
                dt.Columns.Add("Qty", typeof(int));
                dt.Columns.Add("Price", typeof(decimal));
                dt.Columns.Add("Total", typeof(decimal));
                dt.Columns.Add("DatePrinted", typeof(string));
                dt.Columns.Add("Category", typeof(string));

                string dateRangeStr = reportStartDate.ToString("MMMM dd, yyyy") +
                                      " → " +
                                      reportEndDate.ToString("MMMM dd, yyyy");

                int globalNo = 1;

                // ----------- DETAIL ROWS -----------
                for (int i = 0; i < dgv_Report.Rows.Count; i++)
                {
                    DataGridViewRow row = dgv_Report.Rows[i];
                    if (row.IsNewRow) continue;

                    string orderId = Convert.ToString(row.Cells["Col_OrderID"].Value);
                    string personnelId = Convert.ToString(row.Cells["Col_PersonnelID"].Value);
                    string personnelName = Convert.ToString(row.Cells["Col_Personnel"].Value);

                    decimal rowTotal = 0m;
                    decimal.TryParse(Convert.ToString(row.Cells["Col_Total"].Value), out rowTotal);

                    string itemsStr = Convert.ToString(row.Cells["Col_Items"].Value);
                    if (string.IsNullOrEmpty(itemsStr)) continue;

                    string categoryName = Convert.ToString(row.Cells["Col_Category"].Value);
                    if (string.IsNullOrEmpty(categoryName))
                        categoryName = "Uncategorized";

                    string[] items = itemsStr.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);

                    int totalRowQty = 0;

                    foreach (string item in items)
                    {
                        string[] parts = item.Split('-');
                        if (parts.Length != 2) continue;

                        int tempQty;
                        int.TryParse(parts[0].Trim(), out tempQty);
                        totalRowQty += tempQty;
                    }

                    if (totalRowQty == 0) continue;

                    foreach (string item in items)
                    {
                        string[] parts = item.Split('-');
                        if (parts.Length != 2) continue;

                        int qty = 0;
                        int.TryParse(parts[0].Trim(), out qty);

                        string itemName = parts[1].Trim();
                        if (qty <= 0) continue;

                        decimal total = (rowTotal * qty) / totalRowQty;
                        decimal price = qty > 0 ? total / qty : 0;

                        dt.Rows.Add(globalNo.ToString(), orderId, personnelId, personnelName,
                                    itemName, qty, price, total, dateRangeStr, categoryName);

                        globalNo++;
                    }
                }

                // ----------- CATEGORY SUMMARY -----------
                Transaction trans = new Transaction();
                Dictionary<string, int> categoryTotals =
                    trans.CountCategoryItemTable(reportStartDate, reportEndDate);

                if (categoryTotals.Count > 0)
                {
                    // Separator row
                    dt.Rows.Add("", "", "", "", "----- CATEGORY SUMMARY -----",
                                 0, 0m, 0m, dateRangeStr, "");

                    foreach (var kvp in categoryTotals)
                    {
                        string category = kvp.Key;
                        int totalQty = kvp.Value;

                        string formatted = category + " = " + totalQty.ToString();

                        dt.Rows.Add(
                            "",                 // No
                            "",                 // OrderID
                            "",                 // PersonnelName
                            "",
                            category,           // ItemName column prints category name
                            totalQty,           // Qty column prints the quantity!
                            0m,                 // Price
                            0m,                 // Total
                            dateRangeStr,       // DatePrinted
                            formatted           // Category column prints: "Fruits = 5"
                        );
                    }
                }

                ds.Tables.Add(dt);

                // ----------- CRYSTAL REPORT -----------
                cr_Report report = new cr_Report();
                report.SetDataSource(ds);

                frm_ReportViewer viewer = new frm_ReportViewer(ds, "Report", null);
                viewer.cr_DocViewer.ReportSource = report;
                viewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing report:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
