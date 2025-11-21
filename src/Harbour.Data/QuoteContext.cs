using Harbour.Common;
using Harbour.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Harbour.Data
{
    public class QuoteContext : DbContext
    {
        public DbSet<Quote> Quotes { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<ArchivedQuote> ArchivedQuotes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(AppConfig.Get("ConnectionStrings:HarbourDb", "Data Source=harbour.db"));
        }
    }
}
