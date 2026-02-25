using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models.DTO
{
    public class TicketDTO
    {
        public int Id { get; set; }
        public int BuyerId { get; set; }
        public UserDTO Buyer {  get; set; }
        public int GiftId { get; set; }
        public bool IsPaid { get; set; }
    }
}