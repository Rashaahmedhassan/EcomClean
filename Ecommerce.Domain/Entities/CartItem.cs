using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities
{
    public class CartItem
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }

        public Guid CartId { get; set; }
        public virtual Cart Cart { get; set; }

        public Guid ProductId { get; set; }
        public virtual Product Product { get; set; }


    }
}
