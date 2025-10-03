using System.ComponentModel.DataAnnotations;
using static NeGerekApi.Models.Enums;

namespace NeGerekApi.Models
{
    public class UserSettings
    {
        [Key]
        public Guid UserId { get; set; }

        public bool ThemeDark { get; set; }
        public AppLanguage Language { get; set; } = AppLanguage.tr;
        public FontSize FontSize { get; set; } = FontSize.medium;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public User User { get; set; } = null!;
    }
}
