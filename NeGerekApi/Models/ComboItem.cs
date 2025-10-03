using System.ComponentModel.DataAnnotations;

namespace NeGerekApi.Models
{
    public class ComboItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ComboId { get; set; }
        public Guid ItemId { get; set; }

        public int? SortOrder { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public Combo Combo { get; set; } = null!;
        public Item Item { get; set; } = null!;
    }
}
