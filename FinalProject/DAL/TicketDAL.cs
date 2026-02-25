    using FinalProject.DAL.Interfaces;
using FinalProject.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace FinalProject.DAL
{
    public class TicketDAL:ITicketDAL
    {
        private readonly CheineseSaleContext context;
        public TicketDAL(CheineseSaleContext context)
        {
            this.context = context;
        }

        public async Task Add(Ticket ticket)
        {
            context.Ticket.Add(ticket);
            await context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var t= await context.Ticket.Where(c => c.Id == id).FirstOrDefaultAsync();
            if (t != null) {
                context.Ticket.Remove(t);
                await context.SaveChangesAsync();
            }
        }
                
        public async Task<List<Ticket>> Get(string? sort)
        {
            return await context.Ticket
                .Where(t=>t.isPaid)
                .Include(t => t.Gift).ThenInclude(g => g.Tickets)
                .Include(t => t.Buyer)
                .OrderBy(t =>sort == "buyers" ? t.Gift.Tickets.Count() :sort == "price" ? t.Gift.Price: t.Id)
                .ToListAsync();
        }

        public async Task<List<Ticket>> GetDraft(string? sort)
        {
            return await context.Ticket
                .Where(t => !t.isPaid)
                .Include(t => t.Gift).ThenInclude(g => g.Tickets)
                .Include(t => t.Buyer)
                .OrderBy(t => sort == "buyers" ? t.Gift.Tickets.Count() : sort == "price" ? t.Gift.Price : t.Id)
                .ToListAsync();
        }

        public async Task<Ticket?> GetById(int id)
        {
            return await context.Ticket
                .Where(c=>c.Id == id)
                .Include(t=>t.Buyer)
                .FirstOrDefaultAsync();
        }

        public async Task Update(Ticket ticket)
        {
            context.Ticket.Update(ticket);
            await context.SaveChangesAsync();
        }
    }
}
