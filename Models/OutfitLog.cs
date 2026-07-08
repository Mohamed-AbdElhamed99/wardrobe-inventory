using System.ComponentModel.DataAnnotations;

namespace WardrobeInventory.Models
{
    public class OutfitLog
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Date is required.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public List<OutfitLogClothes> OutfitLogClothes { get; set; } = new();
    }
}
