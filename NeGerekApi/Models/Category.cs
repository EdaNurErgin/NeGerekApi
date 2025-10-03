using System.ComponentModel.DataAnnotations;

namespace NeGerekApi.Models
{
    public class Category
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(60)]
        public string Slug { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
