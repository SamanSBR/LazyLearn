using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LazyLearn.DataLayer.DataBase.DomainClasses
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public int OrderSum { get; set; }
        public bool IsFinaly { get; set; }
        [Required]
        public DateTime CreateDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        public virtual List<OrderDetail> OrderDetails { get; set; }

    }
}
