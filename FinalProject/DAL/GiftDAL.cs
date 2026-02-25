using FinalProject.DAL.Interfaces;
using FinalProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinalProject.DAL
{
    public class GiftDAL : IGiftDAL
    {
        private readonly CheineseSaleContext context;
        public GiftDAL(CheineseSaleContext context)
        {
            this.context = context;
        }

        public async Task Add(Gift gift)
        {
            context.Gift.Add(gift);
            await context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var g = await context.Gift.Where(c => c.Id == id).FirstOrDefaultAsync();
            if (g == null)
                throw new KeyNotFoundException();
            context.Gift.Remove(g);
            await context.SaveChangesAsync();
        }

        public async Task<List<Gift>> Get(string? name, string? donorName, int? amount)
        {
            return await context.Gift
                .Include(g=>g.Donor)
                .Include(g=>g.Tickets)
                .Where(g=> 
                            (name == null ?true:g.Name.Contains(name))
                            &&(donorName ==null? true: g.Donor.Name.Contains(donorName))
                            && (amount == null ? true: g.Tickets.Count()>amount)
                       ).ToListAsync();
                
        }

        public async Task<Gift> GetById(int id)
        {
            return await context.Gift
                .Where(c => c.Id == id)
                .Include(g => g.Donor)
                .FirstOrDefaultAsync();
        }

        public async Task Update(Gift gift)
        {
            context.Gift.Update(gift);
            await context.SaveChangesAsync();
        }
    }
}
