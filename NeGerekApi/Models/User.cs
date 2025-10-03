using System.ComponentModel.DataAnnotations;
using System.Reflection;
using static Azure.Core.HttpHeader;
using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class User
    {

        public Guid Id { get; set; } = Guid.NewGuid();

        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(255)]
        public string Email { get; set; } = null!;

        [MaxLength(500)]
        public string? Age { get; set; }   // metinsel tutulacak

        public string? Images { get; set; } // JSON dizi

        [MaxLength(500)]
        public string PasswordHash { get; set; } = null!;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        public decimal? MonthlySpendTarget { get; set; } // aylıkharcamahedefi

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Active;

        public UserSettings? Settings { get; set; }

        // Navs
        public ICollection<Item> Items { get; set; } = new List<Item>();
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public ICollection<Order> Orders { get; set; } = new List<Order>(); // Buyer
        public ICollection<DonationRequest> DonationRequests { get; set; } = new List<DonationRequest>();
        public ICollection<Donation> DonationsGiven { get; set; } = new List<Donation>();
        public ICollection<Donation> DonationsReceived { get; set; } = new List<Donation>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Combo> Combos { get; set; } = new List<Combo>();
        public ICollection<UserTransaction> Transactions { get; set; } = new List<UserTransaction>();
    }
}
