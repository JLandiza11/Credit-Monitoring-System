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
    public partial class frm_Canteen : Form
    {
        public frm_Canteen()
        {
            InitializeComponent();
        }

        private void frm_Canteen_Load(object sender, EventArgs e)
        {
            AddProduct("OREO", "Brownie Butter",5);
            AddProduct("FITA", "Regular",10);
            AddProduct("CHUCOMUCHO", "Cookies & Sandwich",9);
            AddProduct("CHUCOMUCHO1", "Cookies",1);
        }

        private void AddProduct(string name, string variant,int price)
        {
            uc_ProductItem item = new uc_ProductItem();
            item.ProductName = name;
            item.ProductDescription= variant;
            item.Price = price;
            //item.pb_ProductImage.Image = image;
            item.Width = 248;   // adjust based on layout
            item.Height = 379;

            fp_Products.Controls.Add(item);
        }

        private void btn_Cart_Click(object sender, EventArgs e)
        {
            frm_Cart frm = new frm_Cart();
            frm.ShowDialog();
        }

        public void UpdateProductQuantitiesFromCart()
        {
            foreach (Control ctrl in fp_Products.Controls)
            {
                if (ctrl is uc_ProductItem)
                {
                    uc_ProductItem item = (uc_ProductItem)ctrl;

                    var match = CartStorage.Items.FirstOrDefault(x => x.Name == item.ProductName);

                    if (match != null)
                    {
                        // Update existing qty
                        item.SetQuantity(match.Qty);
                    }
                    else
                    {
                        // If the product is removed from the cart, reset to 0
                        item.SetQuantity(0);
                    }
                }
            }
        }
    }
}
