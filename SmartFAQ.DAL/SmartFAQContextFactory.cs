using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartFAQ.DAL
{
    public class SmartFAQContextFactory : IDesignTimeDbContextFactory<SmartFAQContext>
    {
        public SmartFAQContext CreateDbContext(
        string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<SmartFAQContext>();

            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;
              Database=SmartFAQDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;
              Encrypt=False");

            return new SmartFAQContext(
                optionsBuilder.Options);
        }
    }
}
