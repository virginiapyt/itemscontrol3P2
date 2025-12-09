using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace itemscontrol3P2
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string ExpirationDate {  get; set; }

        public Product(string name, double price, string expirationDate)
        {
            Name = name;
            Price = price;
            ExpirationDate = expirationDate;
        }
    }
}
