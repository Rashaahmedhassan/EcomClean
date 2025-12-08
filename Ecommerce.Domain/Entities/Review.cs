using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities
{
    public class Review
    {
   
        public Guid Id { get; set; }
       
        public int Rating { get; set; }

        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
       
        public Guid ProductId { get; set; }
        public virtual Product Product { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
