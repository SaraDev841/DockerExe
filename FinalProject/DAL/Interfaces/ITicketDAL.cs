    using FinalProject.Models;

namespace FinalProject.DAL.Interfaces
{
    public interface ITicketDAL
    {   
        public Task<List<Ticket>> Get(string? sort);
        public Task<List<Ticket>> GetDraft(string? sort);
        public Task<Ticket> GetById(int id);
        public Task Delete(int id);
        public Task Add(Ticket ticket);
        public Task Update(Ticket ticket);
    }
}
