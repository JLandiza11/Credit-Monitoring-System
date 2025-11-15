using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // for handling image file path checks

namespace RVM_CMS
{
    public partial class uc_ProductItem : UserControl
    {
        public uc_ProductItem()
        {
            InitializeComponent();
        }
        private int _quantity;
        private double _price;

        public string Category { get; set; }
        public string ImgPath { get; set; }
        public string ItemName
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
        public int Stocks { get; set; }
        public double Price
        {
            get { return _price; }
            set
            {
                _price = value;
                lbl_Price.Text = "₱" + _price.ToString("0.00");
            }
        }
        public Image ProductImage
        {
            get { return pb_ProductImage.Image; }   // ✅ make sure your PictureBox is named pb_ProductImage
            set { pb_ProductImage.Image = value; }
        }
        
        public int ProductID { get; set; }
        private void lbl_Price_Click(object sender, EventArgs e)
        {
        }
        private void uc_ProductItem_Load(object sender, EventArgs e)
        {
            txt_Qty.Text = _quantity.ToString();
            lbl_Price.Text = "₱" + _price.ToString("0.00");

            // ✅ Default image if none
            if (pb_ProductImage.Image == null)
            {
                string defaultImagePath = Path.Combine(Application.StartupPath, "Resources", "No_Image.jpg");
                if (File.Exists(defaultImagePath))
                    pb_ProductImage.Image = Image.FromFile(defaultImagePath);
            }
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
            int iID = ProductID;
            string name = ItemName;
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
                    ID = iID,
                    Name = name,
                    Description = description,
                    Qty = qty,
                    Price = price
                });
            }
        }
        
    }
}
