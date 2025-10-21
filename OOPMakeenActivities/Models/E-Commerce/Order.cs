using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models
{
    internal class Order
    {
       public Product[] product { get; set; }

        public Order(Product[] product)
        {
            this.product = product;
        }

        public decimal CalculateOrderTotal()
        {
            decimal total = 0;
            foreach (var prod in product)
            {
                total += prod.CalculateTotalValue();
            }
            return total;
        }
    }
}
