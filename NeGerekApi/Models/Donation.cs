using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class Donation
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ListingId { get; set; }
        public Guid DonorId { get; set; }
        public Guid ReceiverId { get; set; }

        public DonationStatus Status { get; set; } = DonationStatus.Approved;

        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public Listing Listing { get; set; } = null!;
        public User Donor { get; set; } = null!;
        public User Receiver { get; set; } = null!;
    }
}
