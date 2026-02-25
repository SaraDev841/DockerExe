using FinalProject.Models;
using FinalProject.Models.DTO;

namespace FinalProject.BLL.Interfaces
{
    public interface IGiftService
    {
        public Task<List<GiftDTO>> Get(string? name, string? donorName, int? amount);
        public Task<GiftDTO> GetById(int id);
        public Task Delete(int id);
        public Task Add(GiftCreateDTO gift);
        public Task Update(GiftDTO gift);
    }
}
