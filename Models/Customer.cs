using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _6lab.Models 
{
    public class Customer
    {
        public int Id { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        public string Address { get; set; }
        public int Discount { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}