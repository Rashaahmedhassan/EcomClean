using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Product
    {
    
        public Guid Id { get; set; }
        public string Name { get; set; }
  
        public string Description { get; set; }
        public decimal Price { get; set; }

    
        public Guid BrandId { get; set; }
        public virtual Brand Brand { get; set; }
    
        public Guid CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public virtual ICollection<Image> Images { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } 
        public virtual ICollection<CartItem> CartItems { get; set; }  
    }
}
