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
    public partial class frm_Cart : Form
    {
        public frm_Cart()
        {
            InitializeComponent();
        }

        private void frm_Cart_Load(object sender, EventArgs e)
        {
            LoadCartData();

            this.FormClosing += new FormClosingEventHandler(frm_Cart_FormClosing);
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
                dgv_Cart.Rows[rowIndex].Cells["Col_Name"].Value = item.Name;
                dgv_Cart.Rows[rowIndex].Cells["Col_Description"].Value = item.Description;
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
                    break;
                }
            }
        }
    }
}
