using System.Collections.Generic;

namespace _6lab.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float Price { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}