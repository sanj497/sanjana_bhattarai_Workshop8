using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop8.models
{
    public class Product
    {
        public string Name { get; set; } = "";       // Product name
        public decimal Price { get; set; }           // Product price
        public string ImageUrl { get; set; } = "";  // Path to product image
        public int Likes { get; set; }               // Number of likes
    }
}
