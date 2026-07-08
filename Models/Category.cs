using System.ComponentModel.DataAnnotations;

namespace WardrobeInventory.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name field is required")]
    [StringLength(50, ErrorMessage = "The entry is too long. Maximum length is 50 characters for category name")]
    public string Name { get; set; } = string.Empty;

    public int DisplayOrder { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<Clothes> Clothes { get; set; } = new();
}
