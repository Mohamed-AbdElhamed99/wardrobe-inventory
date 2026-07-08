namespace WardrobeInventory.Models
{
    public class OutfitLogClothes
    {
        public int Id { get; set; }

        public int OutfitLogId { get; set; }
        public int ClothesId { get; set; }

        public OutfitLog OutfitLog { get; set; } = null!;
        public Clothes Clothes { get; set; } = null!;
    }
}
