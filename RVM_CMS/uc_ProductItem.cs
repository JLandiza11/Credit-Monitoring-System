using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RVM_CMS
{
    public partial class uc_ProductItem : UserControl
    {
        private int _quantity;
        private double _price;

        public string ProductName
        {
            get { return lbl_ProductName.Text.Trim(); }
            set { lbl_ProductName.Text = value; }
        }

        public string ProductDescription
        {
            get { return lbl_Description.Text.Trim(); }
            set { lbl_Description.Text = value; }
        }

        public int Quantity
        {
            get { return _quantity; }
            set
            {
                _quantity = value;
                txt_Qty.Text = _quantity.ToString();
            }
        }

        public double Price
        {
            get { return _price; }
            set
            {
                _price = value;
                lbl_Price.Text = _price.ToString();
            }
        }

        public uc_ProductItem()
        {
            InitializeComponent();
        }

        private void uc_ProductItem_Load(object sender, EventArgs e)
        {
            txt_Qty.Text = _quantity.ToString();
            lbl_Price.Text = _price.ToString();
        }

        private void btn_Increment_Click(object sender, EventArgs e)
        {
            _quantity++;
            txt_Qty.Text = _quantity.ToString();
            UpdateCart();
        }

        private void btn_Decrement_Click(object sender, EventArgs e)
        {
            if (_quantity > 0)
            {
                _quantity--;
                txt_Qty.Text = _quantity.ToString();
                UpdateCart();
            }
        }

        public void SetQuantity(int qty)
        {
            _quantity = qty;
            txt_Qty.Text = qty.ToString();
        }

        private void UpdateCart()
        {
            string name = ProductName;
            string description = ProductDescription;
            int qty = _quantity;
            double price = _price;

            var existingItem = CartStorage.Items.FirstOrDefault(x => x.Name == name);
            if (existingItem != null)
            {
                if (qty == 0)
                    CartStorage.Items.Remove(existingItem);
                else
                    existingItem.Qty = qty;
            }
            else if (qty > 0)
            {
                CartStorage.Items.Add(new CartItem
                {
                    Name = name,
                    Description = description,
                    Qty = qty,
                    Price = price
                });
            }
        }
    }
}
