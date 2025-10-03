using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class Listing
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ItemId { get; set; }

        // NEW ↓
        public Guid OwnerId { get; set; }      // İlanı açan kullanıcı
        public User Owner { get; set; } = null!;

        public ListingType Type { get; set; } = ListingType.Sale;
        public decimal? Price { get; set; }    // DonateEligible ise null
        public ListingStatus Status { get; set; } = ListingStatus.Active;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Item Item { get; set; } = null!;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<DonationRequest> DonationRequests { get; set; } = new List<DonationRequest>();
    }
}
