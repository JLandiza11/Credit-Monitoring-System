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
using RVM_CMS.Classes;

namespace RVM_CMS
{
    public partial class frm_Canteen : Form, IFormNavigation
    {
        public Form NextForm { get; private set; }
        public frm_Canteen(Person person)
        {
            InitializeComponent();
            loggedPerson = person;
        }

        private List<uc_ProductItem> allProducts = new List<uc_ProductItem>();
        private Person loggedPerson;

        private void frm_Canteen_Load(object sender, EventArgs e)
        {

            LoadData();
            LoadProductsToCanteen(); // load all products initially
        }

        private void LoadProductsToCanteen()
        {
            fp_Products.Controls.Clear();

            Product productClass = new Product();
            var products = productClass.GetAllProducts(); // all items

            foreach (var p in products)
            {
                AddProduct(p.iID, p.Category, p.Name, p.Description, p.Price, p.ImgPath, p.Stocks);
            }
        }

        private void LoadProductsToCanteen(string categoryID)
        {
            fp_Products.Controls.Clear();

            Product productClass = new Product();
            var products = productClass.GetProductsByCategory(categoryID);

            foreach (var p in products)
            {
                AddProduct(p.iID, p.Category, p.Name, p.Description, p.Price, p.ImgPath, p.Stocks);
            }
        }

        private void AddProduct(int id, string category, string name, string variant, double price, string imgPath = "", int stocks = 0)
        {
            uc_ProductItem item = new uc_ProductItem();
            item.ProductID = id;
            item.ItemName = name;
            item.ProductDescription = variant;
            item.Price = price;
            item.Stocks = stocks;
            item.Category = category;
            item.Width = 248;
            item.Height = 379;

            string productFolder = Path.Combine(Application.StartupPath, "Resources", "Products");
            string defaultImagePath = Path.Combine(Application.StartupPath, "Others", "No_Image.jpg");

            string fullPath = string.Empty;

            if (!string.IsNullOrEmpty(imgPath))
            {
                fullPath = Path.Combine(productFolder, imgPath);
                if (!File.Exists(fullPath))
                    fullPath = defaultImagePath;
            }
            else
            {
                fullPath = defaultImagePath;
            }

            if (File.Exists(fullPath))
            {
                item.ProductImage = Image.FromFile(fullPath);
            }
            else
            {
                item.ProductImage = null;
            }

            allProducts.Add(item);
            fp_Products.Controls.Add(item);
        }

        public void RefreshCanteenDisplay()
        {
            LoadData();
            LoadProductsToCanteen();
        }

        private void btn_Cart_Click(object sender, EventArgs e)
        {
            frm_Cart cart = new frm_Cart(loggedPerson); // pass the Person object
            cart.OnProductChanged += new Action(RefreshCanteenDisplay);
            cart.ShowDialog();
        }

        public void UpdateProductQuantitiesFromCart()
        {
            foreach (Control ctrl in fp_Products.Controls)
            {
                if (ctrl is uc_ProductItem)
                {
                    uc_ProductItem item = (uc_ProductItem)ctrl;

                    var match = CartStorage.Items.FirstOrDefault(x => x.Name == item.ItemName);
                    if (match != null)
                        item.SetQuantity(match.Qty);
                    else
                        item.SetQuantity(0);
                }
            }
        }

        private void LoadData()
        {
            CommonInstruction.ResetForm(this);
            GenerateDynamicButtons();
        }

        private void GenerateDynamicButtons()
        {
            pnl_Subpnl.Controls.Clear();

            Classification cls = new Classification();
            List<Tuple<string, string>> categories = cls.GetClassifications();

            // Add category buttons
            foreach (var item in categories)
            {
                string id = item.Item1;
                string name = item.Item2;

                Button btn = new Button();
                btn.Text = name.ToUpper();
                btn.Dock = DockStyle.Top;
                btn.Height = 80;
                btn.BackColor = Color.LightSkyBlue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Century Gothic", 15, FontStyle.Bold);
                btn.ForeColor = Color.White;
                btn.Tag = id;

                Panel spacer = new Panel();
                spacer.Height = 16;
                spacer.Dock = DockStyle.Top;

                btn.Click += (s, e) =>
                {
                    string selectedID = ((Button)s).Tag.ToString();
                    DisplayProductsByCategory(selectedID);
                };

                pnl_Subpnl.Controls.Add(spacer);
                pnl_Subpnl.Controls.Add(btn);
            }

            // Add the ALL button
            Button btnAll = new Button();
            btnAll.Text = "ALL";
            btnAll.Dock = DockStyle.Top;
            btnAll.Height = 80;
            btnAll.BackColor = Color.DodgerBlue;
            btnAll.FlatStyle = FlatStyle.Flat;
            btnAll.FlatAppearance.BorderSize = 0;
            btnAll.Font = new Font("Century Gothic", 15, FontStyle.Bold);
            btnAll.ForeColor = Color.White;
            btnAll.Click += btn_All_Click;

            Panel spacerTop = new Panel();
            spacerTop.Height = 16;
            spacerTop.Dock = DockStyle.Top;

            pnl_Subpnl.Controls.Add(spacerTop);
            pnl_Subpnl.Controls.Add(btnAll);

            // Add the CLOSE button at the bottom
            Button btnClose = new Button();
            btnClose.Text = "CLOSE";
            btnClose.Dock = DockStyle.Bottom;
            btnClose.Height = 60;
            btnClose.BackColor = Color.IndianRed;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Font = new Font("Century Gothic", 14, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) =>
            {
                this.Close();
            };

            pnl_Subpnl.Controls.Add(btnClose);
        }

        private void DisplayProductsByCategory(string c_ID)
        {
            fp_Products.Controls.Clear();

            Product prod = new Product();
            List<Item> products = prod.GetProductsByCategory(c_ID);

            if (products.Count == 0)
            {
                Label lbl = new Label();
                lbl.Text = "No records found";
                lbl.Dock = DockStyle.Fill;
                lbl.Font = new Font("Century Gothic", 14, FontStyle.Bold);
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                fp_Products.Controls.Add(lbl);
                return;
            }

            // ✅ Use the correct product image folder
            string productFolder = Path.Combine(Application.StartupPath, "Resources", "Products");
            string defaultImagePath = Path.Combine(Application.StartupPath, "Others", "No_Image.jpg");

            foreach (var item in products)
            {
                uc_ProductItem productItem = new uc_ProductItem();
                productItem.ProductID = Convert.ToInt32(item.iID);
                productItem.ItemName = item.Name;
                productItem.ProductDescription = item.Description;
                productItem.Price = item.Price;
                productItem.Category = item.Category;
                productItem.Stocks = item.Stocks;
                productItem.Width = 248;
                productItem.Height = 379;

                string fullImgPath = string.Empty;

                if (!string.IsNullOrEmpty(item.ImgPath))
                {
                    fullImgPath = Path.Combine(productFolder, item.ImgPath);
                    if (!File.Exists(fullImgPath))
                        fullImgPath = defaultImagePath;
                }
                else
                {
                    fullImgPath = defaultImagePath;
                }

                // ✅ Safe image loading (prevents file lock)
                if (File.Exists(fullImgPath))
                {
                    using (var fs = new FileStream(fullImgPath, FileMode.Open, FileAccess.Read))
                    {
                        productItem.ProductImage = Image.FromStream(fs);
                    }
                }
                else
                {
                    productItem.ProductImage = null;
                }

                fp_Products.Controls.Add(productItem);
            }
        }

        private void btn_All_Click(object sender, EventArgs e)
        {
            fp_Products.Controls.Clear();

            RefreshCanteenDisplay();
            
        }

        private void frm_Canteen_FormClosed(object sender, FormClosedEventArgs e)
        {
            NextForm = new frm_PersonnelLogin();
        }
    }
}
