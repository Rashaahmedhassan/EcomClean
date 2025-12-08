using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Domain.Entities
{
    public class Brand
    {
 
        public Guid Id { get; set; }
        public string Name { set; get; } 
        public virtual ICollection<Product> Products { get; set; }
    }


}
