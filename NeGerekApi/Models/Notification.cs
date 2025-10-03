using System.ComponentModel.DataAnnotations;

namespace NeGerekApi.Models
{
    public class Notification
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }

        [MaxLength(50)]
        public string Type { get; set; } = null!;

        public string? PayloadJson { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; } = null!;
    }
}
