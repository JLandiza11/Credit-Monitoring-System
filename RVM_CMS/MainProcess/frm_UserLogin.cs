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
    public partial class frm_UserLogin : Form, IFormNavigation
    {
        public Form NextForm { get; private set; }

        public frm_UserLogin()
        {
            InitializeComponent();
        }

        private void frm_UserLogin_Load(object sender, EventArgs e)
        {
            txt_Password.UseSystemPasswordChar = !passwordVisible;
        }

        private bool passwordVisible = false;
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            passwordVisible = !passwordVisible;
            txt_Password.UseSystemPasswordChar = !passwordVisible;

            pictureBox3.Image = passwordVisible
              ? Properties.Resources.icons8_unlock_24
              : Properties.Resources.icons8_lock_24;

            // keep caret at end so user can continue typing
            txt_Password.Focus();
            txt_Password.SelectionStart = txt_Password.Text.Length;
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_Password.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            Users loginHelper = new Users();
            User user = loginHelper.ValidateLogin(username, password);

            if (user != null)
            {
                MessageBox.Show("Welcome, " + user.FullName + "!");

                NextForm = new frm_MainPage(user);
                Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            NextForm = new frm_LandPage();
            Close(); // not Hide()
        }

        private void frm_UserLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
          
        }
    }
}
