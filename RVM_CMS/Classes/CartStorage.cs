using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RVM_CMS
{
    class CartStorage
    {
        public static List<CartItem> Items = new List<CartItem>();
    }
    public class CartItem
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CID { get; set; }
        public string Category { get; set; }
        public int Qty { get; set; }
        public int Stocks { get; set; }
        public double Price { get; set; }
        public double Total
        {
            get { return Qty * Price; }
        }
    }
}
