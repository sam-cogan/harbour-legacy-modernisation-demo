using System.Collections.Generic;
using System.Linq;
using Harbour.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Harbour.Data
{
    public class QuoteRepository
    {
        public void Save(Quote quote)
        {
            using (var db = new QuoteContext())
            {
                if (quote.Id == 0) db.Quotes.Add(quote);
                else db.Quotes.Update(quote);
                db.SaveChanges();
            }
        }

        public Quote Find(int id)
        {
            using (var db = new QuoteContext())
            {
                return db.Quotes.Find(id);
            }
        }

        public void Save(Policy policy)
        {
            using (var db = new QuoteContext())
            {
                if (policy.Id == 0) db.Policies.Add(policy);
                else db.Policies.Update(policy);
                db.SaveChanges();
            }
        }

        public Policy FindPolicy(int id)
        {
            using (var db = new QuoteContext())
            {
                return db.Policies.Include(p => p.Quote).FirstOrDefault(p => p.Id == id);
            }
        }

        public List<Policy> AllPolicies()
        {
            using (var db = new QuoteContext())
            {
                return db.Policies.Include(p => p.Quote).ToList();
            }
        }

        public void Archive(int quoteId, byte[] payload, System.DateTime on)
        {
            using (var db = new QuoteContext())
            {
                db.ArchivedQuotes.Add(new ArchivedQuote { QuoteId = quoteId, Payload = payload, ArchivedOn = on });
                db.SaveChanges();
            }
        }
    }
}
