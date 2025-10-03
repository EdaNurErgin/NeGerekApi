using System.ComponentModel.DataAnnotations;
using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class UserTransaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }

        public TransactionDirection Direction { get; set; }
        public decimal Amount { get; set; }

        public DateTime OccurredAt { get; set; }

        [MaxLength(200)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; }

        public User User { get; set; } = null!;
    }
}
