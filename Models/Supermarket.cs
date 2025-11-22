using System.Collections.Generic;

namespace _6lab.Models
{
    public class Supermarket
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}