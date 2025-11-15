using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RVM_CMS.Classes;

namespace RVM_CMS
{

    public partial class frm_Cart : Form
    {
        private Person loggedPerson;

        public frm_Cart(Person person)
        {
            InitializeComponent();
            loggedPerson = person; // save it for later
        }
        public event Action OnProductChanged;

        private void frm_Cart_Load(object sender, EventArgs e)
        {
            LoadCartData();
        }
        private void LoadCartData()
        {
            dgv_Cart.Rows.Clear();

            int no = 1;
            foreach (var item in CartStorage.Items)
            {
                // add a blank row and get its index
                int rowIndex = dgv_Cart.Rows.Add();

                // assign by column name (safer than positional Add)
                dgv_Cart.Rows[rowIndex].Cells["Col_No"].Value = no++;
                dgv_Cart.Rows[rowIndex].Cells["Col_ID"].Value = item.ID;
                dgv_Cart.Rows[rowIndex].Cells["Col_Name"].Value = item.Name;
                dgv_Cart.Rows[rowIndex].Cells["Col_Description"].Value = item.Description;
                dgv_Cart.Rows[rowIndex].Cells["Col_CID"].Value = item.CID;
                dgv_Cart.Rows[rowIndex].Cells["Col_Category"].Value = item.Category;
                dgv_Cart.Rows[rowIndex].Cells["Col_Qty"].Value = item.Qty;
                dgv_Cart.Rows[rowIndex].Cells["Col_Price"].Value = item.Price.ToString("N2");

                double total = item.Price * item.Qty;
                dgv_Cart.Rows[rowIndex].Cells["Col_Total"].Value = total.ToString("N2");
            }

            UpdateGrandTotal();
        }

        private void UpdateGrandTotal()
        {
            double grandTotal = 0;

            foreach (DataGridViewRow row in dgv_Cart.Rows)
            {
                if (row.IsNewRow) continue;
                var cell = row.Cells["Col_Total"];
                if (cell != null && cell.Value != null)
                {
                    double value;
                    if (double.TryParse(cell.Value.ToString(), out value))
                        grandTotal += value;
                }
            }

            lbl_Total.Text = "₱ " + grandTotal.ToString("N2");
        }


        private void dgv_Cart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Only react if user clicked + or -
            if (e.ColumnIndex == dgv_Cart.Columns["Col_dec"].Index ||
                e.ColumnIndex == dgv_Cart.Columns["Col_inc"].Index)
            {
                int currentQty = Convert.ToInt32(dgv_Cart.Rows[e.RowIndex].Cells["Col_Qty"].Value);

                // Decrement button clicked
                if (e.ColumnIndex == dgv_Cart.Columns["Col_dec"].Index && currentQty > 0)
                    currentQty--;

                // Increment button clicked
                if (e.ColumnIndex == dgv_Cart.Columns["Col_inc"].Index)
                    currentQty++;

                // Update displayed quantity
                dgv_Cart.Rows[e.RowIndex].Cells["Col_Qty"].Value = currentQty;

                // Get product name to sync CartStorage
                string name = dgv_Cart.Rows[e.RowIndex].Cells["Col_Name"].Value.ToString();
                var item = CartStorage.Items.FirstOrDefault(x => x.Name == name);

                if (item != null)
                {
                    item.Qty = currentQty;

                    // ✅ Remove from cart if qty hits 0
                    if (currentQty == 0)
                    {
                        CartStorage.Items.Remove(item);
                        dgv_Cart.Rows.RemoveAt(e.RowIndex);
                        UpdateGrandTotal(); // update overall total
                        return;
                    }

                    // ✅ Recalculate total for this item
                    double price = 0;
                    double.TryParse(dgv_Cart.Rows[e.RowIndex].Cells["Col_Price"].Value.ToString(), out price);

                    double newTotal = price * currentQty;
                    dgv_Cart.Rows[e.RowIndex].Cells["Col_Total"].Value = newTotal.ToString("N2");
                }

                // ✅ Always refresh grand total after qty changes
                UpdateGrandTotal();
            }
        }

        private void frm_Cart_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is frm_Canteen)
                {
                    ((frm_Canteen)f).UpdateProductQuantitiesFromCart();
                    if (OnProductChanged != null)
                        OnProductChanged();
                    break;
                }
            }
        }

        private void btn_Order_Click(object sender, EventArgs e)
        {
            Transaction db = new Transaction();
            int savedCount = 0;

            for (int i = 0; i < dgv_Cart.Rows.Count; i++)
            {
                DataGridViewRow row = dgv_Cart.Rows[i];
                if (row.IsNewRow) continue;

                int pID = Convert.ToInt32(loggedPerson.ID);
                int iID = Convert.ToInt32(row.Cells["Col_ID"].Value);
                int qty = Convert.ToInt32(row.Cells["Col_Qty"].Value);
                decimal amount = Convert.ToDecimal(row.Cells["Col_Total"].Value);

                bool success = db.InsertTransaction(pID, iID, qty, amount, DateTime.Now);
                if (success) savedCount++;
            }

            if (savedCount > 0)
            {
                PrintReceiptDirect();  // MUST BE FIRST
            }

            // THEN clear cart
            CartStorage.Items.Clear();
            dgv_Cart.Rows.Clear();
            lbl_Total.Text = "₱ 0.00";

            // Reset canteen quantities
            foreach (Form f in Application.OpenForms)
            {
                if (f is frm_Canteen)
                {
                    frm_Canteen canteenForm = (frm_Canteen)f;
                    canteenForm.UpdateProductQuantitiesFromCart(); // resets uc_ProductItem quantities to 0
                }
            }

            // Reset login if open
            frm_PersonnelLogin login = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is frm_PersonnelLogin)
                {
                    login = (frm_PersonnelLogin)f;
                    break;
                }
            }
            if (login != null)
            {
                login.ResetLogin();
            }

            this.Close();
        }

        //private void PrintReceipt()
        //{
        //    if (dgv_Cart == null)
        //    {
        //        MessageBox.Show("Error: Cart DataGridView not initialized!", "Print Error",
        //            MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    if (dgv_Cart.Rows.Count == 0)
        //    {
        //        MessageBox.Show("No items in the cart to print!", "Print Error",
        //            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        string reportType = "Receipt";
        //        DataSet ds = new DataSet();
        //        DataTable dt = new DataTable("Receipt");

        //        // 🔹 Add all columns, including personnel details
        //        dt.Columns.Add("No", typeof(string));
        //        dt.Columns.Add("ItemID", typeof(string));
        //        dt.Columns.Add("ItemName", typeof(string));
        //        dt.Columns.Add("Description", typeof(string));
        //        dt.Columns.Add("Category", typeof(string));
        //        dt.Columns.Add("Qty", typeof(int));
        //        dt.Columns.Add("Price", typeof(decimal));
        //        dt.Columns.Add("Total", typeof(decimal));
        //        dt.Columns.Add("PersonnelID", typeof(string));
        //        dt.Columns.Add("PersonnelName", typeof(string));
        //        dt.Columns.Add("GrandTotal", typeof(string));
        //        dt.Columns.Add("DateNow", typeof(string));

        //        int no = 1;
        //        string personnelId = loggedPerson.ID.ToString();
        //        string personnelName = loggedPerson.FName + " " + loggedPerson.LName;
        //        string grandTotal = lbl_Total.Text.Replace("₱ ", "").Trim();
        //        string dateNow = DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");

        //        // 🔹 Fill DataTable from dgv_Cart
        //        foreach (DataGridViewRow row in dgv_Cart.Rows)
        //        {
        //            if (!row.IsNewRow)
        //            {
        //                string itemId = row.Cells["Col_ID"].Value != null ? row.Cells["Col_ID"].Value.ToString() : "";
        //                string itemName = row.Cells["Col_Name"].Value != null ? row.Cells["Col_Name"].Value.ToString() : "";
        //                string desc = row.Cells["Col_Description"].Value != null ? row.Cells["Col_Description"].Value.ToString() : "";
        //                string category = row.Cells["Col_Category"].Value != null ? row.Cells["Col_Category"].Value.ToString() : "";
        //                int qty = Convert.ToInt32(row.Cells["Col_Qty"].Value);
        //                decimal price = Convert.ToDecimal(row.Cells["Col_Price"].Value);
        //                decimal total = Convert.ToDecimal(row.Cells["Col_Total"].Value);

        //                dt.Rows.Add(
        //                    no.ToString(),
        //                    itemId,
        //                    itemName,
        //                    desc,
        //                    category,
        //                    qty,
        //                    price,
        //                    total,
        //                    personnelId,
        //                    personnelName,
        //                    grandTotal,
        //                    dateNow
        //                );
        //                no++;
        //            }
        //        }

        //        ds.Tables.Add(dt);

        //        // 🔹 Save schema once for Crystal Report design
        //        ds.WriteXmlSchema("ReceiptSchema.xml");

        //        // 🔹 Show the report
        //        frm_ReportViewer reportForm = new frm_ReportViewer(ds, reportType);
        //        reportForm.ShowDialog();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error printing receipt:\n" + ex.Message,
        //            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void PrintReceiptDirect()
        {
            if (dgv_Cart == null || dgv_Cart.Rows.Count == 0)
            {
                MessageBox.Show("No items in the cart to print!", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Small modal wait form
            Form waitForm = new Form();
            waitForm.StartPosition = FormStartPosition.CenterScreen;
            waitForm.FormBorderStyle = FormBorderStyle.None;
            waitForm.BackColor = Color.LightGreen;
            waitForm.ControlBox = false;
            waitForm.TopMost = true;
            waitForm.Width = 300;
            waitForm.Height = 100;

            Label lbl = new Label();
            lbl.Text = "Please wait, printing receipt...";
            lbl.AutoSize = false;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Century Gothic", 12, FontStyle.Bold);
            waitForm.Controls.Add(lbl);

            waitForm.Show();
            waitForm.Refresh();

            // --------------------------------------------
            // 1) COPY DATA FIRST (UI THREAD)
            // --------------------------------------------
            DataTable dt = new DataTable("Receipt");
            dt.Columns.Add("No", typeof(string));
            dt.Columns.Add("ItemID", typeof(string));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("Qty", typeof(int));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("Total", typeof(decimal));
            dt.Columns.Add("PersonnelID", typeof(string));
            dt.Columns.Add("PersonnelName", typeof(string));
            dt.Columns.Add("GrandTotal", typeof(string));
            dt.Columns.Add("DateNow", typeof(string));

            int no = 1;
            string personnelId = loggedPerson.ID.ToString();
            string personnelName = loggedPerson.FName + " " + loggedPerson.LName;
            string grandTotal = lbl_Total.Text.Replace("₱ ", "").Trim();
            string dateNow = DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt");

            // SAFE COPY OF UI DATA
            foreach (DataGridViewRow row in dgv_Cart.Rows)
            {
                if (!row.IsNewRow)
                {
                    dt.Rows.Add(
                        no++,
                        row.Cells["Col_ID"].Value ?? "",
                        row.Cells["Col_Name"].Value ?? "",
                        row.Cells["Col_Description"].Value ?? "",
                        row.Cells["Col_Category"].Value ?? "",
                        Convert.ToInt32(row.Cells["Col_Qty"].Value),
                        Convert.ToDecimal(row.Cells["Col_Price"].Value),
                        Convert.ToDecimal(row.Cells["Col_Total"].Value),
                        personnelId,
                        personnelName,
                        grandTotal,
                        dateNow
                    );
                }
            }

            // NO MORE ACCESSES TO dgv_Cart AFTER THIS POINT

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);

            // --------------------------------------------
            // 2) NOW PRINT IN BACKGROUND (SAFE)
            // --------------------------------------------
            Task.Factory.StartNew(() =>
            {
                try
                {
                    cr_Receipt rpt = new cr_Receipt();
                    rpt.Load(Application.StartupPath + @"\rpt_Receipt.rpt");

                    rpt.SetDataSource(dt);

                    rpt.PrintOptions.PrinterName = "Microsoft Print to PDF";
                    rpt.PrintToPrinter(1, false, 0, 0);
                    rpt.Dispose();
                }
                catch (Exception ex)
                {
                    waitForm.Invoke(new Action(() =>
                    {
                        MessageBox.Show("Error printing receipt:\n" + ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
                finally
                {
                    waitForm.Invoke(new Action(() => waitForm.Close()));
                }
            });
        }

    }
}
