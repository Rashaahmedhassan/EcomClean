using Ecommerce.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities
{
    public class Order
    {
        public Guid  Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal cost { get; set; }
         public OrderStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get;set; }
        public bool IsDeleted { get; set; }


        public string UserId { get; set; }
        public AppUser User { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }

    }
}
