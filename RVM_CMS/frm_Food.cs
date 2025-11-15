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
    public partial class frm_Food : Form
    {
        public frm_Food()
        {
            InitializeComponent();
        }

        private void btn_Upload_Click(object sender, EventArgs e)
        {
            using (Form popup = new Form())
            {
                popup.StartPosition = FormStartPosition.CenterScreen;
                popup.FormBorderStyle = FormBorderStyle.FixedDialog;
                popup.Width = 300; // 👈 Adjust width here
                popup.Height = 150;
                popup.Text = "Choose Image Source";

                Button btnCamera = new Button
                {
                    Text = "📷 Capture from Camera",
                    Width = 250,
                    Height = 30,
                    Top = 20,
                    Left = 20
                };
                btnCamera.Click += (s, ev) =>
                {
                    popup.DialogResult = DialogResult.OK;
                    popup.Tag = "camera";
                    popup.Close();
                };

                Button btnFile = new Button
                {
                    Text = "🖼 Upload from File",
                    Width = 250,
                    Height = 30,
                    Top = 60,
                    Left = 20
                };
                btnFile.Click += (s, ev) =>
                {
                    popup.DialogResult = DialogResult.OK;
                    popup.Tag = "file";
                    popup.Close();
                };

                popup.Controls.Add(btnCamera);
                popup.Controls.Add(btnFile);

                var result = popup.ShowDialog();

                if (result == DialogResult.OK)
                {
                    if (popup.Tag.ToString() == "camera")
                        CaptureFromCamera();
                    else
                        UploadFromFile();
                }
            }
        }
        private void CaptureFromCamera()
        {
            try
            {
                // 👇 You can use AForge or OpenCvSharp later
                MessageBox.Show("Camera capture feature coming soon!", "Info");

                // Example placeholder:
                // var capture = new VideoCaptureDevice(...);
                // pictureBox1.Image = capturedFrame;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error accessing camera: " + ex.Message);
            }
        }

        private void UploadFromFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(ofd.FileName);
                }
            }
        }
    }
}
