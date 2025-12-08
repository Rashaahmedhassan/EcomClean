using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities
{
    public class OrderItem
    {
    
        public Guid Id { get; set; }
      
        public int Quantity {  get; set; }
        
        public decimal UnitePrice { get; set; }
       
        public decimal TotalPrice { get; set; }

     
        public Guid OrderId { get; set; }
        public virtual Order Order { get; set; }

  
        public Guid ProductId { get; set; }
        public virtual Product Product { get; set; }
    }
}
