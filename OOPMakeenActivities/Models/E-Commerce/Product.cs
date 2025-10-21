using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models
{
    internal class Product
    {
        public  string name { get; set; }
        public  decimal price { get; set; }
        public  int quantity { get; set; }

        public Product( string name, decimal price, int quantity)
        {
            this.name = name;
            this.price = price;
            this.quantity = quantity;
        }

        public Product()
        {
        }
        public decimal CalculateTotalValue()
        {
            return price * quantity;
        }
        public decimal CalculateTotalValue(int price, int quantity)
        {
            return price * quantity;
        }

    }
}
