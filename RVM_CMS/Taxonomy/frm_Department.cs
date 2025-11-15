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
    public partial class frm_Department : Form
    {
        public frm_Department()
        {
            InitializeComponent();
        }

        private string id;
        public event Action OnProductChanged;
        private ContextMenuStrip dgvMenu;

        private void LoadData()
        {
            CommonInstruction.ResetForm(this);
            Department load = new Department();
            load.LoadDepartment(dgv_Department);
            btn_Update.Visible = false;
            btn_Save.Visible = true;
            txt_DepartmentID.Enabled = true;
        }

        private void UpdateSelected()
        {
            try
            {
                if (dgv_Department.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Department.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString();
                    txt_DepartmentID.Text = row.Cells["Col_ID"].Value.ToString();
                    txt_DepartmentName.Text = row.Cells["Col_Department"].Value.ToString();
                    btn_Update.Visible = true;
                    btn_Save.Visible = false;
                    txt_DepartmentID.Enabled = false;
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
                if (dgv_Department.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgv_Department.SelectedRows[0];
                    id = row.Cells["Col_ID"].Value.ToString(); // ensure id is set

                    if (MessageBox.Show("Are you sure you want to delete this classification?",
                                        "Confirm Delete",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        Department Class = new Department();
                        if (Class.DeleteDepartment(id))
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


        private void frm_Department_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvMenu = new ContextMenuStrip();
            dgvMenu.Items.Add("Update", null, (s, ev) => UpdateSelected());
            dgvMenu.Items.Add("Delete", null, (s, ev) => DeleteSelected());

            CommonInstruction.EnableCtrlBackspace(txt_DepartmentID);
            CommonInstruction.EnableCtrlBackspace(txt_DepartmentName);
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            if (txt_DepartmentName.Text != "")
            {
                DialogResult result = MessageBox.Show("Are you sure you want to cancel?",
                                              "Confirm Cancel",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    LoadData();
                }
            }
            else
            {
                LoadData();
                this.Close();
            }
        }

        private void dgv_Department_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_Department.ClearSelection();
                dgv_Department.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void txt_CategoryName_TextChanged(object sender, EventArgs e)
        {
            txt_DepartmentID.Text = CommonInstruction.GenerateIDFromName(txt_DepartmentName.Text);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Entities data = new Entities();
            data.Name = txt_DepartmentName.Text;

            Department Insert = new Department();
            bool result = Insert.InsertDepartment(data);

            if (result)
            {
                MessageBox.Show("Department Saved!");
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
            if (txt_DepartmentName.Text == null || txt_DepartmentName.Text == "")
            {
                MessageBox.Show("Please insert proper data for the Department Name.", "Incorrect Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                Entities E = new Entities()
                {
                    ID = id,
                    Name = txt_DepartmentName.Text
                };

                Department update = new Department();
                if (update.UpdateDepartment(id, E))
                {
                    if (OnProductChanged != null)
                        OnProductChanged();
                    MessageBox.Show("Department Name updated!");
                    LoadData();
                }
            }
        }
    }
}
