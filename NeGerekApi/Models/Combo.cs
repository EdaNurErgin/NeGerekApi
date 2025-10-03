using System.ComponentModel.DataAnnotations;
using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class Combo
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OwnerId { get; set; }

        [MaxLength(150)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [MaxLength(500)]
        public string? CoverImage { get; set; }

        public ComboVisibility Visibility { get; set; } = ComboVisibility.Private;
        public ComboStatus Status { get; set; } = ComboStatus.Draft;

        [MaxLength(20)]
        public string? Season { get; set; }

        public string? TagsJson { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public User Owner { get; set; } = null!;
        public ICollection<ComboItem> Items { get; set; } = new List<ComboItem>();
    }
}
