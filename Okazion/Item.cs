using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Okazion
{
    class Item
    {
        private string nameProduct;
        public string NameProduct
        {
            get { return nameProduct; }
            set { nameProduct = value; }
        }
        private int productId;
        public int ProductId
        {
            set { productId = value; }
            get { return productId; }
        }
        private int price;
        public int Price
        {
            set { price = value; }
            get { return price; }
        }
        public Item(string name, int id, int price)
        {
            this.NameProduct = name;
            this.ProductId = id;
            this.Price = price;
        }
    }
}
