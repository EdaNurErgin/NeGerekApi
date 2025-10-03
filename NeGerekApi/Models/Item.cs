using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace NeGerekApi.Models
{
    public class Item
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid OwnerId { get; set; }
        public Guid CategoryId { get; set; }

        [MaxLength(150)]
        public string Title { get; set; } = null!;

        public string? Color { get; set; }
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Size { get; set; }

        public string? Images { get; set; } // JSON dizi

        [MaxLength(50)]
        public string? Condition { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public User Owner { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<Listing> Listings { get; set; } = new List<Listing>();
        public ICollection<ComboItem> InCombos { get; set; } = new List<ComboItem>();
    }
}
