using System;
using System.Drawing;
using System.Windows.Forms;
using RVM_CMS.Classes;

namespace RVM_CMS
{
    public partial class frm_PersonnelLogin : Form, IFormNavigation
    {
        public Form NextForm { get; private set; }

        private Person currentPerson;
        private Timer scanTimer = new Timer();
        private string scannedData = "";

        public frm_PersonnelLogin()
        {
            InitializeComponent();
        }

        private void frm_PersonnelLogin_Load(object sender, EventArgs e)
        {
            txtQRScan.Focus();
            txtQRScan.TextChanged += txtQRScan_TextChanged;
            txtQRScan.KeyDown += txtQRScan_KeyDown;

            // Wait 200ms after last character before processing
            scanTimer.Interval = 200;
            scanTimer.Tick += ScanTimer_Tick;
        }

        private void txtQRScan_TextChanged(object sender, EventArgs e)
        {
            // Reset timer on every new character input
            scannedData = txtQRScan.Text;
            scanTimer.Stop();
            scanTimer.Start();
        }

        private void ScanTimer_Tick(object sender, EventArgs e)
        {
            scanTimer.Stop();

            if (!string.IsNullOrWhiteSpace(scannedData))
            {
                HandleQRLogin(scannedData.Trim());
                txtQRScan.Clear();
                txtQRScan.Focus();
            }
        }

        private void txtQRScan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Stop timer to avoid double processing
                scanTimer.Stop();

                if (!string.IsNullOrWhiteSpace(txtQRScan.Text))
                {
                    HandleQRLogin(txtQRScan.Text.Trim());
                    txtQRScan.Clear();
                    txtQRScan.Focus();
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void HandleQRLogin(string qrData)
        {
            QRLoginHelper helper = new QRLoginHelper();
            Person person = helper.ValidateQR(qrData);

            if (person != null)
            {
                currentPerson = person;
                MessageBox.Show("Welcome, " + person.FName + " " + person.LName + "!");

                // Open canteen form
                NextForm = new frm_Canteen(currentPerson);
                Close();
            }
            else
            {
                MessageBox.Show("Invalid or unrecognized QR code.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtQRScan.Clear();
                txtQRScan.Focus();
            }
        }

        public void ResetLogin()
        {
            currentPerson = null;
            txtQRScan.Clear();
            txtQRScan.Focus();
            this.Show();
        }

        private void frm_PersonnelLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            scanTimer.Dispose(); // clean up
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NextForm = new frm_LandPage();
            Close();
        }
    }
}
