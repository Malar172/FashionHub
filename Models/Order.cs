using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FashionHub.Models
{
    [Table("Order")]
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        [Required]
        public int OrderStatusId { get; set; }

        public OrderStatus OrderStatus { get; set; }

        public string? StripeCheckoutSessionId { get; set; }
    }
}