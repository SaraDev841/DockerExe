        using System.Drawing;
using System.Text.Json.Serialization;

namespace FinalProject.Models
{
    public class Gift
    {
        public int Id { get; private set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Image { get; set; }
        public int DonorId { get; set; }
        public Donor Donor { get; set; }
        public int Price { get; set; } = 10;
        public int? WinnerId { get; set; }
        public User? Winner { get; set; }
        public int Amount { get; set; } = 1;
        [JsonIgnore]
        public IEnumerable<Ticket>? Tickets { get; set; }

        public void SetId(int id)
        {
            Id = id;
        }

    }
}
