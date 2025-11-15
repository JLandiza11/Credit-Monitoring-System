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
    public partial class frm_MainPage : Form, IFormNavigation
    {
        public Form NextForm { get; private set; }
        private User currentUser;
        public frm_MainPage(User user)
        {
            InitializeComponent();
            currentUser = user;
        }
        private Form activeForm = null;

        private void ConfigureAccessByRole()
        {
            if (currentUser == null || string.IsNullOrEmpty(currentUser.Role))
                return;

            string role = currentUser.Role.ToLower();

            // Default: disable all restricted buttons
            btn_Dashboard.Visible = false;
            btn_Personnel.Visible = false;
            btn_Staff.Visible = false;
            btn_Inventory.Visible = false;
            btn_Report.Visible = false;
            btn_Logs.Visible = false;

            switch (role)
            {
                case "admin":
                    // Admin has access to all
                    btn_Dashboard.Visible = true;
                    btn_Personnel.Visible = true;
                    btn_Staff.Visible = true;
                    btn_Inventory.Visible = true;
                    btn_Report.Visible = true;
                    btn_Logs.Visible = true;
                    break;

                case "staff":
                    // Staff can manage dashboard, profile, personnel, inventory
                    btn_Dashboard.Visible = true;
                    btn_Personnel.Visible = true;
                    btn_Inventory.Visible = true;
                    btn_Profile.Visible = true;
                    break;

                default:
                    // Other users: only profile and inventory
                    btn_Dashboard.Visible = true;
                    btn_Profile.Visible = true;
                    btn_Inventory.Visible = true;
                    break;
            }
        }

        public void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.BackColor = Color.FloralWhite;

            lbl_Title.Text = childForm.Text;
            pnl_Blank.Controls.Add(childForm);
            pnl_Blank.Tag = childForm;
            pnl_Blank.BringToFront();
            childForm.Show();
            
        }

        private void btn_Personnel_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_PersonnelList());
        }

        private void btn_Profile_Click(object sender, EventArgs e)
        {
            frm_User profileForm = new frm_User();
            profileForm.isProfileMode = true;
            profileForm.loggedInUser = currentUser;
            openChildForm(profileForm);
        }

        private void btn_Staff_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_UserList());
        }

        private void btn_Inventory_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_Inventory());
        }

        private void btn_Report_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_Report());
        }

        private void frm_MainPage_Load(object sender, EventArgs e)
        {
            UpdateDateTimeLabels(); // Update immediately
            timer1.Start();

            ConfigureAccessByRole(); // 🔑 Apply role-based access

            openChildForm(new frm_Dashboard());
            
        }


        private void UpdateDateTimeLabels()
        {
            lbl_Time.Text = DateTime.Now.ToString("hh:mm:ss tt");
            lbl_Date.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateDateTimeLabels();
        }

        private void frm_MainPage_FormClosed(object sender, FormClosedEventArgs e)
        {
            NextForm = new frm_UserLogin();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbl_Title_Click(object sender, EventArgs e)
        {

        }

        private void btn_Dashboard_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_Dashboard());
        }

        private void btn_Logs_Click(object sender, EventArgs e)
        {
            openChildForm(new frm_Logs());
        }
    }
}
