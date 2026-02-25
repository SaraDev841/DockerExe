using FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.DAL
{
    public class CheineseSaleContext:DbContext
    {
        public CheineseSaleContext(DbContextOptions<CheineseSaleContext> options):base(options) { }
        

        public DbSet<User> User { get; set; }
        public DbSet<Donor> Donor { get; set; }
        public DbSet<Gift> Gift { get; set; }
        public DbSet<Ticket> Ticket { get; set; }
    }
}
