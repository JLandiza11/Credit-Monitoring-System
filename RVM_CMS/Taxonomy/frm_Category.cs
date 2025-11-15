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
    public partial class frm_Classification : Form
    {
        public frm_Classification()
        {
            InitializeComponent();
        }
        private string id;
        private ContextMenuStrip dgvMenu;

        private void LoadData()
        {
            CommonInstruction.ResetForm(this);
            Classification load = new Classification();
            load.LoadClass(dgv_Class);
            btn_Update.Visible = false;
            btn_Save.Visible = true;
        }

        private void UpdateSelected()
        {
            try
            {
                if (dgv_Class.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Class.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString();
                    txt_ClassName.Text = row.Cells["Col_Class"].Value.ToString();
                    btn_Update.Visible = true;
                    btn_Save.Visible = false;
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
                if (dgv_Class.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Class.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString(); // ensure id is set

                    if (MessageBox.Show("Are you sure you want to delete this classification?",
                                        "Confirm Delete",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        Classification Class = new Classification();
                        if (Class.DeleteClass(id))
                        {
                            MessageBox.Show("Deleted successfully!");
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

        private void frm_Category_Load(object sender, EventArgs e)
        {
            dgvMenu = new ContextMenuStrip();
            dgvMenu.Items.Add("Update", null, (s, ev) => UpdateSelected());
            dgvMenu.Items.Add("Delete", null, (s, ev) => DeleteSelected());

            LoadData();

            //CommonInstruction.EnableCtrlBackspace(txt_ClassDesc);
            //CommonInstruction.EnableCtrlBackspace(txt_ClassID);
            CommonInstruction.EnableCtrlBackspace(txt_ClassName);
        }

        private void txt_CategoryName_TextChanged(object sender, EventArgs e)
        {
            //txt_ClassID.Text = CommonInstruction.GenerateIDFromName(txt_ClassName.Text);
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel?",
                                          "Confirm Cancel",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }


        private void dgv_Category_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_Class.ClearSelection();
                dgv_Class.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Entities data = new Entities();
            data.Name = txt_ClassName.Text;

            Classification Insert = new Classification();
            bool result = Insert.InsertClass(data);

            if (result)
            {
                MessageBox.Show("Classification Saved!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Failed to save.");
                LoadData();
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (txt_ClassName.Text == null || txt_ClassName.Text == "")
            {
                MessageBox.Show("Please insert proper data for the Class Name.", "Incorrect Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                Entities E = new Entities()
                {
                    ID = id,
                    Name = txt_ClassName.Text
                };

                Classification update = new Classification();
                if (update.UpdateClass(id, E))
                {
                    MessageBox.Show("Classification Name updated!");
                    LoadData();
                }
            }
        }

        
    }
}
