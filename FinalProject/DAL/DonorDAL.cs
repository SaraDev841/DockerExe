using FinalProject.DAL.Interfaces;
using FinalProject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace FinalProject.DAL
{
    public class DonorDAL : IDonorDAL
{
    private readonly CheineseSaleContext context;
    public DonorDAL(CheineseSaleContext context)
    {
        this.context = context;
    }
    
        public async Task Add(Donor donor)
        {
            context.Donor.Add(donor);
            await context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var d = await context.Donor.Where(d => d.Id == id).FirstOrDefaultAsync();
            if (d == null)
                throw new KeyNotFoundException();
            context.Donor.Remove(d);
            await context.SaveChangesAsync();
        }

        public async Task<List<Donor>> Get(string? email, string? phone, string? giftName)
        {
            return await context.Donor.Include(d=>d.gifts)
                .Where(d=> 
                            (email==null?true: d.Email.Contains(email))
                            && (phone == null ? true : d.Phone.Contains(phone))
                            && (giftName == null ? true : d.gifts.Any(g => g.Name.Contains(giftName)))
                        )
                .ToListAsync();
        }

        public async Task<Donor> GetById(int id)
        {
            return await context.Donor
                .Where(d => d.Id == id)
                .Include(d=>d.gifts)
                .FirstOrDefaultAsync();

        }

        public async Task Update(Donor donor)
        {
            context.Donor.Update(donor);
            await context.SaveChangesAsync();
        }
    }
}
