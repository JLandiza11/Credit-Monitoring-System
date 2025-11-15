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
    public partial class frm_User : Form
    {
        public frm_User()
        {
            InitializeComponent();
        }

        public string id;
        public event Action OnProductChanged;
        public bool isProfileMode = false;
        public User loggedInUser;
        User user = new User();
        private void LoadRoleCombo()
        {
            try
            {
                Role db = new Role();
                var categories = db.GetActiveRoles();

                if (categories != null && categories.Count > 0)
                {
                    cmb_Role.DataSource = categories;
                    cmb_Role.DisplayMember = "Name";
                    cmb_Role.ValueMember = "ID";
                    cmb_Role.SelectedIndex = -1;
                }
                else
                {
                    cmb_Role.DataSource = null;
                    cmb_Role.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Roles: " + ex.Message,
                                "Load Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void LoadUserData(string id)
        {
            Users users = new Users();
            user = users.GetUserId(id); // changed from GetUserId to match Personnel pattern

            if (user != null)
            {
                txt_Username.Text = user.Username;
                txt_FName.Text = user.FName;
                txt_MI.Text = user.MName;
                txt_LName.Text = user.LName;
                txt_Contact.Text = user.Contact;
                txt_Pass.Text = user.Password;
                txt_ConfirmPass.Text = user.Password;
                // Match Role ComboBox
                cmb_Role.SelectedValue = user.r_ID;

                // 👇 Update label name
                lbl_Welcome.Text ="Welcome "+ user.FName + " " + user.LName+" !";
                lbl_Welcome.Visible = true;
                btn_Update.Visible = true;
            }
            else
            {
                MessageBox.Show("User not found.",
                                "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frm_Personnel_Load(object sender, EventArgs e)
        {
            txt_Contact.KeyPress += CommonInstruction.PhoneNumber_KeyPress;
            txt_Contact.TextChanged += CommonInstruction.PhoneNumber_TextChanged;
            LoadRoleCombo();

            CommonInstruction.EnableCtrlBackspace(txt_Username);
            CommonInstruction.EnableCtrlBackspace(txt_FName);
            CommonInstruction.EnableCtrlBackspace(txt_MI);
            CommonInstruction.EnableCtrlBackspace(txt_LName);
            CommonInstruction.EnableCtrlBackspace(txt_Contact);
            CommonInstruction.EnableCtrlBackspace(txt_Pass);
            CommonInstruction.EnableCtrlBackspace(txt_ConfirmPass);

            // 👇 Check if opened in profile mode
            if (isProfileMode && loggedInUser != null)
            {
                id = loggedInUser.ID.ToString();
                LoadUserData(id);

                // Disable Role for profile
                cmb_Role.Enabled = false;

                // Hide Save button (only Update allowed)
                btn_Save.Visible = false;

                // Show user's name in label
                lbl_Welcome.Text = "Welcome " + user.FName + " " + user.LName + " !";
            }
            else
            {
                if (!string.IsNullOrEmpty(id))
                {
                    LoadUserData(id);
                }
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔐 Password match validation
                if (txt_Pass.Text.Trim() != txt_ConfirmPass.Text.Trim())
                {
                    MessageBox.Show("Passwords do not match. Please confirm your password correctly.",
                                    "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txt_ConfirmPass.Focus();
                    return; // ⛔ stop save process
                }

                if (txt_ConfirmPass.Text == "" || txt_Pass.Text == "")
                {
                    MessageBox.Show("Please Enter a Password.");
                    return;
                }

                if (txt_Contact.Text == "")
                {
                    MessageBox.Show("Please Enter a Mobile Number.");
                    return;
                }
                User data = new User();
                data.Username = txt_Username.Text.Trim();
                data.FName = txt_FName.Text.Trim();
                data.MName = txt_MI.Text.Trim();
                data.LName = txt_LName.Text.Trim();
                data.Contact = txt_Contact.Text.Trim();
                data.Password = txt_Pass.Text.Trim();
                data.CreatedAt = System.DateTime.Now;

                role selectedRole = cmb_Role.SelectedItem as role;
                if (selectedRole != null)
                {
                    data.r_ID = selectedRole.ID;
                    data.Role = selectedRole.Name;
                }
                else
                {
                    MessageBox.Show("Please select a Role.");
                    return;
                }

                Users Insert = new Users();
                bool result = Insert.InsertUser(data);

                if (result)
                {
                    MessageBox.Show("User Saved!");
                    if (OnProductChanged != null)
                        OnProductChanged();
                    CommonInstruction.ResetForm(this);
                }
                else
                {
                    MessageBox.Show("Failed to save user.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Please select a user record to update.");
                return;
            }
            if (txt_ConfirmPass.Text == "" || txt_Pass.Text == "")
            {
                MessageBox.Show("Please Enter a Password.");
                return;
            }
            if (txt_Pass.Text.Trim() != txt_ConfirmPass.Text.Trim())
            {
                MessageBox.Show("Passwords do not match. Please confirm your password correctly.",
                                "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_ConfirmPass.Focus();
                return;
            }
            if (txt_Contact.Text == "")
            {
                MessageBox.Show("Please Enter a Mobile Number.");
                return;
            }

            // Prepare updated user data
            User data = new User();
            data.Username = txt_Username.Text.Trim();
            data.FName = txt_FName.Text.Trim();
            data.MName = txt_MI.Text.Trim();
            data.LName = txt_LName.Text.Trim();
            data.Contact = txt_Contact.Text.Trim();
            data.Password = txt_Pass.Text.Trim();

            role selectedRole = cmb_Role.SelectedItem as role;
            if (!isProfileMode && selectedRole != null)
            {
                data.r_ID = selectedRole.ID; // Only assign Role for admin
            }
            else if (isProfileMode && loggedInUser != null)
            {
                data.r_ID = loggedInUser.r_ID; // Keep same role
            }

            Users user = new Users();
            bool result = user.UpdateUser(id, data);

            if (result)
            {
                MessageBox.Show("Profile updated successfully!");

                // Fire the change event
                if (OnProductChanged != null)
                    OnProductChanged();

                // Refresh label name if profile mode
                if (isProfileMode)
                    lbl_Welcome.Text = data.FName + " " + data.LName;

                // Reload updated data into form controls
                LoadUserData(id);

                

                // ✅ Close only if NOT profile mode
                if (!isProfileMode)
                    this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update profile.");
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            if (txt_Username.Text != "" || txt_FName.Text != "" || txt_MI.Text != "" || txt_LName.Text != "")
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
            else
            {
                this.Close();
            }
        }
    }
}
