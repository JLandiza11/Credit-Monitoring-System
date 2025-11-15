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
    public partial class frm_Logs : Form
    {
        public frm_Logs()
        {
            InitializeComponent();
        }
        //private string id;
        private ContextMenuStrip dgvMenu;
        private Transaction transaction = new Transaction();

        private void dgv_Report_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frm_Logs_Load(object sender, EventArgs e)
        {
            transaction.LoadFinalReportLogs(dgv_Logs);
            dgvMenu = new ContextMenuStrip();
            dgvMenu.Items.Add("View Logs", null, (s, ev) => ViewLogs());
        }

        private void dgv_Logs_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.Button == MouseButtons.Right)
            {
                dgv_Logs.ClearSelection();
                dgv_Logs.Rows[e.RowIndex].Selected = true;
                dgvMenu.Show(Cursor.Position);
            }
        }

        private void ViewLogs()
        {

            try
            {
                DataGridViewRow row = dgv_Logs.CurrentRow;
                if (dgv_Logs.SelectedRows.Count > 0)
                {
                    frm_ViewLogs update = new frm_ViewLogs();

                    update.id = row.Cells["Col_ID"].Value.ToString();
                    update.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Importing data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
