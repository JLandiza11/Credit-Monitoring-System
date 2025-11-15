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

namespace RVM_CMS
{
    public partial class frm_Product : Form
    {
        public frm_Product()
        {
            InitializeComponent();
            
        }

        public event Action OnProductChanged;
        public string ImgName = "No_Image.jpg";
        public string id;
        public string cid;

        public bool IsUpdateMode = false;
        public string SelectedCategory = "";

        public void Reset()
        {
            cmb_ProductCategory.SelectedIndex = -1;
            np_ProductQty.Value = 1;
            txt_ProductName.Clear();
            txt_ProductPrice.Clear();
            txt_ProductDescription.Clear();
            DefaultIMG(); // 🔑 Reset the picture box to default image
        }


        public void DefaultIMG()
        {
            string defaultImagePath = Path.Combine(Application.StartupPath, "Resources", "No_Image.jpg");

            if (File.Exists(defaultImagePath))
            {
                pbImage.Image = Image.FromFile(defaultImagePath);
                pbImage.SizeMode = PictureBoxSizeMode.Zoom;
                ImgName = "No_Image.jpg"; // keep consistent for saving logic
            }
            else
            {
                pbImage.Image = null; // fallback if missing
                ImgName = "No_Image.jpg";
            }
        }
        private void btn_Upload_Click(object sender, EventArgs e)
        {
            using (Form popup = new Form())
            {
                popup.StartPosition = FormStartPosition.CenterScreen;
                popup.FormBorderStyle = FormBorderStyle.FixedDialog;
                popup.Width = 300; // 👈 Adjust width here
                popup.Height = 130;
                popup.Text = "Choose Image Source";

                //Button btnCamera = new Button
                //{
                //    Text = "📷 Capture from Camera",
                //    Width = 250,
                //    Height = 30,
                //    Top = 20,
                //    Left = 20
                //};
                //btnCamera.Click += (s, ev) =>
                //{
                //    popup.DialogResult = DialogResult.OK;
                //    popup.Tag = "camera";
                //    popup.Close();
                //};

                Button btnFile = new Button
                {
                    Text = "🖼 Upload from File",
                    Width = 250,
                    Height = 60,
                    Top = 15,
                    Left = 20
                };
                btnFile.Click += (s, ev) =>
                {
                    popup.DialogResult = DialogResult.OK;
                    popup.Tag = "file";
                    popup.Close();
                };

                //popup.Controls.Add(btnCamera);
                popup.Controls.Add(btnFile);

                var result = popup.ShowDialog();

                if (result == DialogResult.OK)
                {
                    //if (popup.Tag.ToString() == "camera")
                    //    CaptureFromCamera();
                    //else
                        UploadFromFile();
                }
            }
        }

        //private void CaptureFromCamera()
        //{
        //    try
        //    {
        //        // 👇 You can use AForge or OpenCvSharp later
        //        MessageBox.Show("Camera capture feature coming soon!", "Info");

        //        // Example placeholder:
        //        // var capture = new VideoCaptureDevice(...);
        //        // pictureBox1.Image = capturedFrame;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error accessing camera: " + ex.Message);
        //    }
        //}

        private void UploadFromFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pbImage.Image = Image.FromFile(ofd.FileName);

                    string sourceFile = ofd.FileName;
                    string destFolder = Path.Combine(Application.StartupPath, "Resources", "Products");

                    if (!Directory.Exists(destFolder))
                        Directory.CreateDirectory(destFolder);
                    string destFileName = Path.Combine(destFolder, Path.GetFileName(sourceFile));

                    if (!File.Exists(destFileName))
                        File.Copy(sourceFile, destFileName);


                    pbImage.Image = Image.FromFile(destFileName);
                    pbImage.SizeMode = PictureBoxSizeMode.Zoom;


                    ImgName = Path.GetFileName(destFileName);
                }
            }
        }

        private void LoadData()
        {
            Reset();
            CommonInstruction.ResetForm(this);
            btn_Update.Visible = false;
            btn_Save.Visible = true;
            LoadCategoryCombo();
            
        }

        private void LoadCategoryCombo()
        {
            try
            {
                Classification db = new Classification();
                var categories = db.GetActiveCategories();

                if (categories != null && categories.Count > 0)
                {
                    cmb_ProductCategory.DataSource = categories;
                    cmb_ProductCategory.DisplayMember = "Name";
                    cmb_ProductCategory.ValueMember = "ID";
                    cmb_ProductCategory.SelectedIndex = -1;
                }
                else
                {
                    cmb_ProductCategory.DataSource = null;
                    cmb_ProductCategory.Items.Clear();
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

        private void frm_Food_Load(object sender, EventArgs e)
        {
            CommonInstruction.EnableCtrlBackspace(txt_ProductDescription);
            CommonInstruction.EnableCtrlBackspace(txt_ProductName);
            CommonInstruction.EnableCtrlBackspace(txt_ProductPrice);
            LoadCategoryCombo();

            if (IsUpdateMode)
            {
                // Try to select the category if available
                if (!string.IsNullOrEmpty(SelectedCategory))
                {
                    try
                    {
                        cmb_ProductCategory.SelectedValue = SelectedCategory;
                    }
                    catch
                    {
                        cmb_ProductCategory.SelectedIndex = -1;
                    }
                }

                // ✅ Load the product image if available
                try
                {
                    string imgPath = Path.Combine(Application.StartupPath, "Resources", "Products", ImgName);

                    if (File.Exists(imgPath))
                    {
                        pbImage.Image = Image.FromFile(imgPath);
                        pbImage.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else
                    {
                        // fallback if image is missing
                        DefaultIMG();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product image: " + ex.Message);
                    DefaultIMG();
                }
            }
            else
            {
                // For new product
                DefaultIMG();
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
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

        private void txt_ProductPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            CommonInstruction.AllowNumbersAndDecimal(e, txt_ProductPrice);
        }

        private void txt_ProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                Item data = new Item();
                //data.ID = lbl_ProductID.Text;
                data.Name = txt_ProductName.Text.Trim();
                 
                    Category selectedCategory = cmb_ProductCategory.SelectedItem as Category;
                    if (selectedCategory != null)
                    {
                        data.c_ID = selectedCategory.ID;
                        data.Category = selectedCategory.Name;
                    }
                    else
                    {
                        MessageBox.Show("Please select a classification.");
                        return; // stop insert if no classification selected
                    }

                data.Stocks = (int)np_ProductQty.Value;
                data.Price = Convert.ToDouble(txt_ProductPrice.Text);
                data.Purchased_At = System.DateTime.Now;
                data.ImgPath = ImgName;
                data.Description = txt_ProductDescription.Text.Trim();

                Product Insert = new Product();
                bool result = Insert.InsertProduct(data);

                if (result)
                {
                    MessageBox.Show("Product Saved!");
                    if (OnProductChanged != null)
                        OnProductChanged();
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Failed to save.");
                    LoadData();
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
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    MessageBox.Show("No product selected to update.",
                        "Missing Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Item data = new Item();
                data.Name = txt_ProductName.Text.Trim();

                // Get selected category
                Category selectedCategory = cmb_ProductCategory.SelectedItem as Category;
                if (selectedCategory != null)
                {
                    data.c_ID = selectedCategory.ID;
                    data.Category = selectedCategory.Name;
                }
                else
                {
                    MessageBox.Show("Please select a classification.");
                    return;
                }

                // Other fields
                data.Stocks = (int)np_ProductQty.Value;
                data.Price = Convert.ToDouble(txt_ProductPrice.Text);
                data.Purchased_At = System.DateTime.Now;
                data.ImgPath = ImgName;
                data.Description = txt_ProductDescription.Text.Trim();

                // Perform update
                Product prod = new Product();
                bool result = prod.UpdateProduct(id, data);

                if (result)
                {
                    if (OnProductChanged != null)
                        OnProductChanged();

                    LoadData(); // refresh DataGridView
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update product.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
