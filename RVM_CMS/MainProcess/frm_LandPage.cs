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
    public partial class frm_LandPage : Form, IFormNavigation
    {
        public Form NextForm { get; private set; }

        public frm_LandPage()
        {
            InitializeComponent();
        }

        private void frm_LandPage_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NextForm = new frm_PersonnelLogin();
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            NextForm = new frm_UserLogin();
            Close(); // not Hide()
        }
    }
}
