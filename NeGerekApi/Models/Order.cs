using System.ComponentModel.DataAnnotations;
using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BuyerId { get; set; }

        public decimal TotalAmount { get; set; }

        [MaxLength(30)]
        public string PaymentMethod { get; set; } = "Card";

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [MaxLength(500)]
        public string? ShippingAddress { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public User Buyer { get; set; } = null!;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
