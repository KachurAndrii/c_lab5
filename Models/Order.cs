using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _6lab.Models
{
    public class Order
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime OrderDate { get; set; }

        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }

        public int SupermarketId { get; set; }
        public virtual Supermarket Supermarket { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}