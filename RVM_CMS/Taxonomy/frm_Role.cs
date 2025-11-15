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
    public partial class frm_Role : Form
    {
        public frm_Role()
        {
            InitializeComponent();
        }

        private string id;
        private ContextMenuStrip dgvMenu;
        //public event Action OnProductChanged;

        private void LoadData()
        {
            CommonInstruction.ResetForm(this);
            Role load = new Role();
            load.LoadRole(dgv_Role);
            btn_Update.Visible = false;
            btn_Save.Visible = true;
        }

        private void UpdateSelected()
        {
            try
            {
                if (dgv_Role.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Role.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString();
                    txt_RoleName.Text = row.Cells["Col_Role"].Value.ToString();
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
                if (dgv_Role.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Role.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString(); // ensure id is set

                    if (MessageBox.Show("Are you sure you want to delete this classification?",
                                        "Confirm Delete",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        Role role = new Role();
                        if (role.DeleteRole(id))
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


        private void frm_Role_Load(object sender, EventArgs e)
        {
            
            dgvMenu = new ContextMenuStrip();
            dgvMenu.Items.Add("Update", null, (s, ev) => UpdateSelected());
            dgvMenu.Items.Add("Delete", null, (s, ev) => DeleteSelected());

            CommonInstruction.EnableCtrlBackspace(txt_RoleName);
            LoadData();
        }

        private void dgv_Role_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_Role.ClearSelection();
                dgv_Role.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            if (txt_RoleName.Text != "")
            {
                DialogResult result = MessageBox.Show("Are you sure you want to cancel?",
                                              "Confirm Cancel",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LoadData();
                    this.Close();
                }
            }
            else
            {
                LoadData();
                this.Close();
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Entities data = new Entities();
            data.Name = txt_RoleName.Text;

            Role Insert = new Role();
            bool result = Insert.InsertRole(data);

            if (result)
            {
                MessageBox.Show("Role Saved!");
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
            if (txt_RoleName.Text == null || txt_RoleName.Text == "")
            {
                MessageBox.Show("Please insert proper data for the Class Name.", "Incorrect Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                Entities E = new Entities()
                {
                    ID = id,
                    Name = txt_RoleName.Text
                };

                Role update = new Role();
                if (update.UpdateRole(id, E))
                {
                    MessageBox.Show("Role Name updated!");
                    LoadData();
                }
            }
        }
    }
}
