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
    public partial class frm_PersonnelList : Form
    {
        public frm_PersonnelList()
        {
            InitializeComponent();
        }

        Personnels personnelRepo = new Personnels(); // your class that handles DB operations
        public string id;
        private ContextMenuStrip dgvMenu;

        public void LoadData()
        {
            personnelRepo.LoadPersonnel(dgv_Personnel); // loads all personnel into DataGridView
        }

        private void frm_PersonnelList_Load(object sender, EventArgs e)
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
                if (dgv_Personnel.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a personnel to update.",
                        "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow row = dgv_Personnel.CurrentRow;
                if (row == null) return;

                // Get the personnel ID
                string personnelID = row.Cells["Col_ID"].Value.ToString();

                // Open the frm_Personnel in update mode
                frm_Personnel updateForm = new frm_Personnel();
                updateForm.id = personnelID;
                updateForm.btn_Update.Visible = true;
                updateForm.btn_Save.Visible = false;
                updateForm.OnProductChanged += () =>
                {
                    LoadData(); // Refresh the DataGridView in real time
                };
                updateForm.ShowDialog(); // modal window
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting personnel for update:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteSelected()
        {
            try
            {
                 DataGridViewRow row = dgv_Personnel.CurrentRow;

                 if (dgv_Personnel.SelectedRows.Count > 0)
                 {
                    

                     id = row.Cells["Col_ID"].Value.ToString();
                     if (string.IsNullOrWhiteSpace(id))
                     {
                         MessageBox.Show("Please select a personnel record to delete.");
                         return;
                     }

                     DialogResult res = MessageBox.Show("Are you sure you want to delete this personnel?",
                         "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                     if (res == DialogResult.Yes)
                     {
                         bool result = personnelRepo.DeletePersonnel(id);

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
                MessageBox.Show("Error Deleting data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_Personnel_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_Personnel.ClearSelection();
                dgv_Personnel.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void dgv_Personnel_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            personnelRepo.SearchPersonnel(dgv_Personnel, txt_Search.Text.Trim());
        }

        private void btn_Department_Click(object sender, EventArgs e)
        {
            frm_Department frm = new frm_Department();
            frm.OnProductChanged += () =>
            {
                LoadData(); // Refresh the DataGridView in real time
            };

            frm.Show(); // not ShowDialog — so the user can see both forms
        }

        private void btn_ListPersonnel_Click(object sender, EventArgs e)
        {
            frm_Personnel frm = new frm_Personnel();
            frm.OnProductChanged += () =>
            {
                LoadData(); // Refresh the DataGridView in real time
            };

            frm.Show(); // not ShowDialog — so the user can see both forms
        }
    }
}
