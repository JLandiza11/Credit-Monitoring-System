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
    public partial class frm_Dashboard : Form
    {

        Dashboard db = new Dashboard();
        List<CategoryInfo> categories = new List<CategoryInfo>();
     
        public frm_Dashboard()
        {
            InitializeComponent();
           
        }
        
        private void frm_Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            GenerateCategoryPanels();
        }

        private void LoadDashboardData()
        {
            try
            {
                categories = db.GetCategorySummary();

                // Add Personnel + Users
                categories.Add(new CategoryInfo { Category = "Personnel", Count = db.GetPersonnelCount() });
                categories.Add(new CategoryInfo { Category = "Users", Count = db.GetUserCount() });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateCategoryPanels()
        {
            fp_Dashboard.Controls.Clear();

            foreach (var cat in categories)
            {
                Panel panel = new Panel();
                panel.Size = new Size(296, 266);
                panel.BackColor = Color.SkyBlue;
                panel.Margin = new Padding(20, 15, 20, 20);
                panel.BorderStyle = BorderStyle.None;
                panel.Cursor = Cursors.Hand;
                panel.Padding = new Padding(20,15,15,20);

                Label lblHeader = new Label();
                lblHeader.Text = cat.Category.ToUpper();
                lblHeader.Font = new Font("Century Gothic", 30, FontStyle.Bold);
                lblHeader.TextAlign = ContentAlignment.MiddleCenter;
                lblHeader.Dock = DockStyle.Top;
                lblHeader.Height = 60;

                Label lblCount = new Label();
                lblCount.Text = cat.Count.ToString();
                lblCount.Font = new Font("Century Gothic", 40, FontStyle.Bold);
                lblCount.ForeColor = Color.DimGray;
                lblCount.TextAlign = ContentAlignment.MiddleCenter;
                lblCount.Dock = DockStyle.Fill;

                panel.Controls.Add(lblCount);
                panel.Controls.Add(lblHeader);

                // Click event
                panel.Click += (s, e) => PanelClicked(cat);
                lblHeader.Click += (s, e) => PanelClicked(cat);
                lblCount.Click += (s, e) => PanelClicked(cat);

                fp_Dashboard.Controls.Add(panel);
            }
        }

        private void PanelClicked(CategoryInfo cat)
        {
            //// Example behavior: open category form
            //if (cat.Category == "Personnel")
            //{
            //    MessageBox.Show("Open Personnel form");
            //}
            //else if (cat.Category == "Users")
            //{
            //    MessageBox.Show("Open Users form");
            //}
            //else
            //{
            //    MessageBox.Show("Open items in category: " + cat.Category);
            //    // e.g. new frm_Items(cat.CategoryID).Show();
            //    // this.Hide();
            //}
        }



    }

   

    
}
