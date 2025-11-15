using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Imaging;


namespace RVM_CMS
{
    public partial class frm_Personnel : Form
    {
        public frm_Personnel()
        {
            InitializeComponent();
        }

        private void LoadDepartmentCombo()
        {
            try
            {
                Department  db = new Department();
                var categories = db.GetActiveCategories();

                if (categories != null && categories.Count > 0)
                {
                    cmb_Department.DataSource = categories;
                    cmb_Department.DisplayMember = "Name";
                    cmb_Department.ValueMember = "ID";
                    cmb_Department.SelectedIndex = -1;
                }
                else
                {
                    cmb_Department.DataSource = null;
                    cmb_Department.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Classification: " + ex.Message,
                                "Load Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
        public string id;
        public event Action OnProductChanged;

        private void LoadPersonnelData(string generatedId)
        {
            ShowFirstRow();
            Personnels personnels = new Personnels();
            Person person = personnels.GetPersonnelById(generatedId); // search by GeneratedID

            if (person != null)
            {
                txt_SchoolID.Text = person.SchoolID;
                txt_FName.Text = person.FName;
                txt_MI.Text = person.MName;
                txt_LName.Text = person.LName;
                txt_Contact.Text = person.Contact;
                CurrentDept= person.Department;
                int deptIndex = cmb_Department.FindStringExact(person.Department);
                if (deptIndex >= 0) cmb_Department.SelectedIndex = deptIndex;

                txt_GeneratedID.Text = person.GeneratedID;

                // Load QR image
                try
                {
                    // folder path
                    string resourcePath = Path.Combine(Application.StartupPath, "Resources", "Generated_ID", person.Department);

                    // filename is just the GeneratedID
                    string safeEncryptedId = string.Join("_", person.GeneratedID.Split(Path.GetInvalidFileNameChars()));
                    string fullPath = Path.Combine(resourcePath, safeEncryptedId + ".png");

                    if (System.IO.File.Exists(fullPath))
                    {
                        using (Bitmap bmpTemp = new Bitmap(fullPath))
                        {
                            pb_QR.Image = new Bitmap(bmpTemp);
                        }

                        pb_QR.SizeMode = PictureBoxSizeMode.Zoom;
                        pb_QR.Visible = true;
                        txt_GeneratedID.Visible = true;
                      txt_GeneratedID.Enabled = false;
                    }
                    else
                    {
                        pb_QR.Image = null;
                        MessageBox.Show("QR image not found for this personnel.\nExpected at:\n" + fullPath,
                                        "QR Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading QR code image:\n" + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Personnel not found.",
                                "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void GenerateQR()
        {
            txt_GeneratedID.Visible = true;
            pb_QR.Visible = true;

            if (cmb_Department.SelectedItem == null)
            {
                MessageBox.Show("Please select a department first.");
                return;
            }

            Dept selectedDept = cmb_Department.SelectedItem as Dept;
            if (selectedDept == null)
            {
                MessageBox.Show("Please select a department first.");
                return;
            }

            // 1️⃣ Generate a unique ID
            string id = Guid.NewGuid().ToString();

            // 2️⃣ Encrypt the ID
            string passphrase = "SOME_SECRET";
            string encryptedId = RVM_CMS.Classes.CryptoHelpers.EncryptStringToBase64_Aes(id, passphrase);

            // 3️⃣ Display in TextBox
            txt_GeneratedID.Text = encryptedId;

            // 4️⃣ Generate QR bitmap in memory (DO NOT save here)
            scannedQRImage = RVM_CMS.Classes.CryptoHelpers.GenerateQrBitmap(encryptedId);
            pb_QR.Image = scannedQRImage;
            pb_QR.SizeMode = PictureBoxSizeMode.Zoom;

            // ✅ Now it’s only in memory, will save later on Save button
        }

        private void HideFirstRow()
        {
            // 1️⃣ Hide controls inside first row
            foreach (Control ctrl in tableLayoutPanel3.Controls)
            {
                if (tableLayoutPanel3.GetRow(ctrl) == 0)
                    ctrl.Visible = false;
            }

            // 2️⃣ Collapse that row
            tableLayoutPanel3.RowStyles[0].Height = 0;
            tableLayoutPanel3.RowStyles[0].SizeType = SizeType.Absolute;

            // 3️⃣ Make sure pb_QR row auto-expands
            if (tableLayoutPanel3.RowStyles.Count > 1)
            {
                tableLayoutPanel3.RowStyles[1].SizeType = SizeType.AutoSize;
            }

            // 4️⃣ Ensure the layout panels auto-resize
            tableLayoutPanel3.AutoSize = true;
            tableLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            // 5️⃣ Force layout update
            tableLayoutPanel9.PerformLayout();
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel1.PerformLayout();

            AdjustFormHeight();
        }

        private void ShowFirstRow()
        {
            // 1️⃣ Restore row
            tableLayoutPanel3.RowStyles[0].Height = 100; // or whatever it was originally
            tableLayoutPanel3.RowStyles[0].SizeType = SizeType.Absolute;

            // 2️⃣ Show controls again
            foreach (Control ctrl in tableLayoutPanel3.Controls)
            {
                if (tableLayoutPanel3.GetRow(ctrl) == 0)
                    ctrl.Visible = true;
            }

            // 3️⃣ Recalculate layouts
            tableLayoutPanel9.PerformLayout();
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel1.PerformLayout();

            AdjustFormHeight();
        }

        private void AdjustFormHeight()
        {
            // 🔄 Force full layout update
            this.PerformLayout();
            tableLayoutPanel1.PerformLayout();

            // 📏 Recalculate based on the main layout
            int totalHeight = tableLayoutPanel1.PreferredSize.Height;

            // add title bar and borders
            int chrome = this.Height - this.ClientSize.Height;

            // apply
            this.Height = totalHeight + chrome;
        }

        private void frm_Personnel_Load(object sender, EventArgs e)
        {
            HideFirstRow(); // hide first row
            txt_Contact.KeyPress += CommonInstruction.PhoneNumber_KeyPress;
            txt_Contact.TextChanged += CommonInstruction.PhoneNumber_TextChanged;
            LoadDepartmentCombo();
            CommonInstruction.EnableCtrlBackspace(txt_FName);
            CommonInstruction.EnableCtrlBackspace(txt_MI);
            CommonInstruction.EnableCtrlBackspace(txt_LName);
            CommonInstruction.EnableCtrlBackspace(txt_Contact);
            CommonInstruction.EnableCtrlBackspace(txt_SchoolID);
            if (!string.IsNullOrEmpty(id))
            {
                LoadPersonnelData(id);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Basic validations
                if (txt_SchoolID.Text == "")
                {
                    MessageBox.Show("Please Enter Your School ID");
                    return;
                }

                if (txt_FName.Text == "" || txt_LName.Text == "")
                {
                    MessageBox.Show("Please Enter Data on Names");
                    return;
                }

                Dept selectedCategory = cmb_Department.SelectedItem as Dept;
                if (selectedCategory == null)
                {
                    MessageBox.Show("Please select a Department.");
                    return;
                }

                if (txt_Contact.Text == "")
                {
                    MessageBox.Show("Please Enter your Mobile Number");
                    return;
                }

                // 2️⃣ Check if QR was already scanned or tapped
                if (string.IsNullOrEmpty(txt_GeneratedID.Text.Trim()))
                {
                    MessageBox.Show("Please scan/tap the QR code first before saving.");
                    txt_GeneratedID.Visible = true;
                    txt_GeneratedID.Enabled = true;
                    return;
                }

                // 3️⃣ Build Personnel object
                Person data = new Person();
                data.SchoolID = txt_SchoolID.Text.Trim();
                data.FName = txt_FName.Text.Trim();
                data.MName = txt_MI.Text.Trim();
                data.LName = txt_LName.Text.Trim();
                data.Contact = txt_Contact.Text.Trim();
                data.CreatedAt = System.DateTime.Now;
                data.GeneratedID = txt_GeneratedID.Text.Trim();
                data.d_ID = selectedCategory.ID;
                data.Department = selectedCategory.Name;
                // 4️⃣ Generate QR image from txt_GeneratedID and save/display
                if (!string.IsNullOrEmpty(txt_GeneratedID.Text.Trim()))
                {
                    // Generate QR bitmap from the GeneratedID
                    Bitmap qrImage = RVM_CMS.Classes.CryptoHelpers.GenerateQrBitmap(txt_GeneratedID.Text.Trim());

                    // Display in PictureBox
                    pb_QR.Image = qrImage;
                    pb_QR.SizeMode = PictureBoxSizeMode.Zoom;
                    pb_QR.Visible = true;

                    // Save to department folder
                    string resourcePath = Path.Combine(Application.StartupPath, "Resources", "Generated_ID", data.Department);
                    if (!Directory.Exists(resourcePath))
                        Directory.CreateDirectory(resourcePath);

                    string safeEncryptedId = string.Join("_", txt_GeneratedID.Text.Trim().Split(Path.GetInvalidFileNameChars()));
                    string savePath = Path.Combine(resourcePath, safeEncryptedId + ".png");

                    qrImage.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                }

                // 5️⃣ Save to DB
                Personnels Insert = new Personnels();
                bool result = Insert.InsertPersonnel(data);

                if (result)
                {
                    MessageBox.Show("Personnel Saved!");
                    if (OnProductChanged != null)
                        OnProductChanged();

                    CommonInstruction.ResetForm(this);
                    txt_GeneratedID.Visible = false;
                    txt_GeneratedID.Clear();
                    HideFirstRow();
                }
                else
                {
                    MessageBox.Show("Failed to save.");
                    HideFirstRow();
                    txt_GeneratedID.Visible = false;
                    txt_GeneratedID.Clear();
                    label7.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ShowQrChoicePopup()
        {
            string result = null;
            Form popup = new Form();
            popup.StartPosition = FormStartPosition.CenterScreen;
            popup.FormBorderStyle = FormBorderStyle.FixedDialog;
            popup.Width = 300;
            popup.Height = 150;
            popup.Text = "QR Code Options";
            popup.MaximizeBox = false;
            popup.MinimizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "Select QR Code Option:";
            lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Top = 15;
            lblTitle.Left = 40;

            //Button btnGenerate = new Button();
            //btnGenerate.Text = "Generate New QR Code";
            //btnGenerate.Width = 250;
            //btnGenerate.Height = 40;
            //btnGenerate.Top = 50;
            //btnGenerate.Left = 20;
            //btnGenerate.Click += delegate
            //{
            //    result = "generate";
            //    popup.Close();
            //};

            Button btnScan = new Button();
            btnScan.Text = "Scan/Upload Existing QR Code";
            btnScan.Width = 250;
            btnScan.Height = 40;
            btnScan.Top = 40;
            btnScan.Left = 20;
            btnScan.Click += delegate
            {
                result = "scan";
                popup.Close();
            };

            popup.Controls.Add(lblTitle);
            //popup.Controls.Add(btnGenerate);
            popup.Controls.Add(btnScan);

            popup.ShowDialog();
            return result;
        }

        private Bitmap scannedQRImage; // store in memory

        private bool ScanExistingQR()
        {
            try
            {
                txt_GeneratedID.Visible = true;
                txt_GeneratedID.Enabled = true;
                txt_GeneratedID.Focus();
                pb_QR.Visible = false; // hide previous QR

                MessageBox.Show("Please tap the QR code within 10 seconds...",
                    "Awaiting Scan", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int elapsed = 0;
                int timeout = 10000; // 10 seconds
                int interval = 200;
                string scannedText = "";

                while (elapsed < timeout)
                {
                    Application.DoEvents();
                    scannedText = txt_GeneratedID.Text.Trim();
                    if (!string.IsNullOrEmpty(scannedText))
                        break;

                    System.Threading.Thread.Sleep(interval);
                    elapsed += interval;
                }

                if (string.IsNullOrEmpty(scannedText))
                {
                    MessageBox.Show("Timeout: No QR code scanned.",
                        "Scan Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    CommonInstruction.ResetForm(this);
                    return false;
                }

                // Generate QR bitmap in memory (no auto-save)
                scannedQRImage = RVM_CMS.Classes.CryptoHelpers.GenerateQrBitmap(scannedText);
                pb_QR.Image = scannedQRImage;
                pb_QR.SizeMode = PictureBoxSizeMode.Zoom;
                pb_QR.Visible = true;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating QR image from scanned code:\n" + ex.Message,
                    "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        string CurrentDept = "";
        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Please select a personnel record to update.");
                return;
            }

            // Prepare updated data
            Person data = new Person();
            data.SchoolID = txt_SchoolID.Text.Trim();
            data.FName = txt_FName.Text.Trim();
            data.MName = txt_MI.Text.Trim();
            data.LName = txt_LName.Text.Trim();
            data.Contact = txt_Contact.Text.Trim();
            data.GeneratedID = txt_GeneratedID.Text.Trim();

            Dept selectedDept = cmb_Department.SelectedItem as Dept;
            if (selectedDept != null)
            {
                data.d_ID = selectedDept.ID;
            }

            string oldDeptName = CurrentDept;
            string newDeptName = (selectedDept != null) ? selectedDept.Name : "";

            Personnels person = new Personnels();
            bool result = person.UpdatePersonnel(id, data);

            if (result)
            {
                string projectFolder = Application.StartupPath;
                string oldFolderPath = Path.Combine(projectFolder, "Resources", "Generated_ID", oldDeptName);
                string newFolderPath = Path.Combine(projectFolder, "Resources", "Generated_ID", newDeptName);

                string passphrase = "SOME_SECRET";
                string encryptedId = txt_GeneratedID.Text.Trim();

                // If no QR code exists, generate one
                if (string.IsNullOrEmpty(encryptedId))
                {
                    string guid = Guid.NewGuid().ToString();
                    encryptedId = RVM_CMS.Classes.CryptoHelpers.EncryptStringToBase64_Aes(guid, passphrase);
                    txt_GeneratedID.Text = encryptedId;

                    Bitmap qr = RVM_CMS.Classes.CryptoHelpers.GenerateQrBitmap(encryptedId);

                    if (!Directory.Exists(newFolderPath))
                        Directory.CreateDirectory(newFolderPath);

                    string safeEncryptedId = string.Join("_", encryptedId.Split(Path.GetInvalidFileNameChars()));
                    string newSavePath = Path.Combine(newFolderPath, safeEncryptedId + ".png");
                    qr.Save(newSavePath, System.Drawing.Imaging.ImageFormat.Png);

                    pb_QR.Image = qr;
                }
                else
                {
                    // QR exists, check if department changed
                    string safeEncryptedId = string.Join("_", encryptedId.Split(Path.GetInvalidFileNameChars()));
                    string oldFile = Path.Combine(oldFolderPath, safeEncryptedId + ".png");
                    string newFile = Path.Combine(newFolderPath, safeEncryptedId + ".png");

                    if (!Directory.Exists(newFolderPath))
                        Directory.CreateDirectory(newFolderPath);

                    // Move file if department changed and both names valid
                    if (!string.Equals(oldDeptName, newDeptName, StringComparison.OrdinalIgnoreCase)
                        && !string.IsNullOrEmpty(oldDeptName)
                        && !string.IsNullOrEmpty(newDeptName))
                    {
                        try
                        {
                            if (File.Exists(oldFile))
                            {
                                File.Move(oldFile, newFile);
                                MessageBox.Show("QR code moved to new department folder:\n" + newDeptName);
                            }
                            else
                            {
                                MessageBox.Show("Old QR code not found. A new one will be generated.");
                                Bitmap qr = RVM_CMS.Classes.CryptoHelpers.GenerateQrBitmap(encryptedId);
                                qr.Save(newFile, System.Drawing.Imaging.ImageFormat.Png);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error moving QR code: " + ex.Message);
                        }
                    }
                }

                MessageBox.Show("Personnel updated successfully!");

                if (OnProductChanged != null)
                    OnProductChanged();

                this.Close();
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            if (txt_SchoolID.Text != ""||txt_FName.Text != ""||txt_MI.Text != ""||txt_LName.Text != "")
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

        private void tableLayoutPanel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txt_GeneratedID_TextChanged(object sender, EventArgs e)
        {

        }

   }
}
