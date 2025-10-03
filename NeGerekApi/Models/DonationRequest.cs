using System.ComponentModel.DataAnnotations;
using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class DonationRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ListingId { get; set; }
        public Guid RequesterId { get; set; }

        [MaxLength(500)]
        public string? Message { get; set; }

        public DonationRequestStatus Status { get; set; } = DonationRequestStatus.Pending;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Listing Listing { get; set; } = null!;
        public User Requester { get; set; } = null!;
    }
}
