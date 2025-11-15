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
    public partial class frm_UserList : Form
    {
        public frm_UserList()
        {
            InitializeComponent();
        }
        Users userRepo = new Users(); // Handles DB operations
        public string id;
        private ContextMenuStrip dgvMenu;

        public void LoadData()
        {
            userRepo.LoadUser(dgv_User); // Loads all users into DataGridView
        }

        private void frm_UserList_Load(object sender, EventArgs e)
        {
            dgvMenu = new ContextMenuStrip();
            dgvMenu.Items.Add("Update", null, (s, ev) => UpdateSelected());
            dgvMenu.Items.Add("Delete", null, (s, ev) => DeleteSelected());

            LoadData();
            CommonInstruction.EnableCtrlBackspace(txt_Search);
        }

        private void ClearFields()
        {
            CommonInstruction.ResetForm(this);
        }

        private void UpdateSelected()
        {
            try
            {
                if (dgv_User.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to update.",
                        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow row = dgv_User.CurrentRow;
                if (row == null) return;

                // Get the user ID
                string userID = row.Cells["Col_ID"].Value.ToString();

                // Open the frm_User in update mode
                frm_User updateForm = new frm_User();
                updateForm.id = userID;
                updateForm.btn_Update.Visible = true;
                updateForm.btn_Save.Visible = false;

                updateForm.OnProductChanged += () =>
                {
                    LoadData(); // Refresh the DataGridView after update
                };

                updateForm.ShowDialog(); // Modal window
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting user for update:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSelected()
        {
            try
            {
                DataGridViewRow row = dgv_User.CurrentRow;

                if (dgv_User.SelectedRows.Count > 0)
                {
                    id = row.Cells["Col_ID"].Value.ToString();
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        MessageBox.Show("Please select a user record to delete.");
                        return;
                    }

                    DialogResult res = MessageBox.Show("Are you sure you want to delete this user?",
                        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (res == DialogResult.Yes)
                    {
                        bool result = userRepo.DeleteUser(id);

                        if (result)
                        {
                            LoadData();
                            ClearFields();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting user:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgv_User_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_User.ClearSelection();
                dgv_User.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void btn_User_Click(object sender, EventArgs e)
        {
            frm_User frm = new frm_User();
            frm.OnProductChanged += () =>
            {
                LoadData(); // Refresh list after user added
            };

            frm.Show(); // not modal, same style as frm_PersonnelList
        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            userRepo.SearchUser(dgv_User, txt_Search.Text.Trim());
        }

        private void btn_Role_Click(object sender, EventArgs e)
        {
            frm_Role frm = new frm_Role();
            frm.ShowDialog(); // open non-modal
        }
    }
}
