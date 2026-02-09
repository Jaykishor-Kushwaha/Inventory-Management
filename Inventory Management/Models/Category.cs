using System.ComponentModel.DataAnnotations;

namespace Inventory_Management.Models
{
    public class Category
    {
        [Required]
        [MaxLength(100)]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

    }

}
