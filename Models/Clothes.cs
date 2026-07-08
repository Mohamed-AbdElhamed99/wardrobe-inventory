using System.ComponentModel.DataAnnotations;

namespace WardrobeInventory.Models;

public class Clothes
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100, ErrorMessage = "Name can't exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "Color can't exceed 30 characters.")]
    public string Color { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Brand can't exceed 50 characters.")]
    public string Brand { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public Category Category { get; set; } = null!;
    public List<OutfitLogClothes> OutfitLogClothes { get; set; } = new();
}
