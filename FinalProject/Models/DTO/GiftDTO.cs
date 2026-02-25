namespace FinalProject.Models.DTO
{
    public class GiftDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Image { get; set; }
        public int DonorId { get; set; }
        public Donor Donor { get; set; }
        public int Price { get; set; } = 10;
        public int? WinnerId { get; set; }
        public int Amount { get; set; } = 1;

    }
}