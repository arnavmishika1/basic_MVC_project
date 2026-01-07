using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "The category name is required")]
        [MaxLength(100, ErrorMessage = "The category name cannot exceeds 200 characters")]
        public string Name { get; set; }
        public string? Description { get; set; }

        // To tell what kind of relationship we need to specify a navigation property:
        // EF now will get that One category can have multiple posts
        public ICollection<Post> Posts { get; set; }
    }
}
