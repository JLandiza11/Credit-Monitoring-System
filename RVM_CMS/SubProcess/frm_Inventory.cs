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
    public partial class frm_Inventory : Form
    {
        public frm_Inventory()
        {
            InitializeComponent();
        }
        
        private string id;
        private ContextMenuStrip dgvMenu;

        private void LoadData()
        {
            CommonInstruction.ResetForm(this);
            Product load = new Product();
            load.LoadProduct(dgv_Inventory);
        }

        private void btn_Products_Click(object sender, EventArgs e)
        {
            frm_Product frm = new frm_Product();

            // Subscribe to the OnProductChanged event
            frm.OnProductChanged += () =>
            {
                LoadData(); // Refresh the DataGridView in real time
            };

            frm.Show(); // not ShowDialog — so the user can see both forms
        }

        private void btn_Category_Click(object sender, EventArgs e)
        {
            frm_Classification frm = new frm_Classification();
            frm.ShowDialog();
        }

        private void frm_Inventory_Load(object sender, EventArgs e)
        {
            dgvMenu = new ContextMenuStrip();
            dgvMenu.Items.Add("Update", null, (s, ev) => UpdateSelected());
            dgvMenu.Items.Add("Delete", null, (s, ev) => DeleteSelected());
            LoadData(); 
            CommonInstruction.EnableCtrlBackspace(txt_Search);
        }

        private void UpdateSelected()
        {
           
            try
            {
                DataGridViewRow row = dgv_Inventory.CurrentRow;
                if (dgv_Inventory.SelectedRows.Count > 0)
                {
                    frm_Product update = new frm_Product();

                    update.id = row.Cells["Col_ID"].Value.ToString();
                    update.cid = row.Cells["Col_CID"].Value.ToString();
                    update.txt_ProductName.Text = row.Cells["Col_Name"].Value.ToString();
                    update.np_ProductQty.Text = row.Cells["Col_Qty"].Value.ToString();
                    update.txt_ProductPrice.Text = row.Cells["Col_Price"].Value.ToString();
                    update.ImgName = row.Cells["Col_IMG"].Value.ToString();
                    update.txt_ProductDescription.Text = row.Cells["Col_Desc"].Value.ToString();

                    update.IsUpdateMode = true;
                    update.SelectedCategory = row.Cells["Col_CID"].Value.ToString();

                    update.btn_Update.Visible = true;
                    update.btn_Save.Visible = false;
                    update.Show();
                    update.OnProductChanged += () =>
                    {
                        LoadData(); // Refresh the DataGridView in real time
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Importing data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void DeleteSelected()
        {
            try
            {
                if (dgv_Inventory.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Inventory.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString(); // ensure id is set

                    if (MessageBox.Show("Are you sure you want to delete this classification?",
                                        "Confirm Delete",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        Product Class = new Product();
                        if (Class.DeleteProduct(id))
                        {
                            LoadData();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Importing data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgv_Inventory_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_Inventory.ClearSelection();
                dgv_Inventory.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            Product p = new Product();
            p.SearchProduct(dgv_Inventory, txt_Search.Text.Trim());
        }
    }
}
