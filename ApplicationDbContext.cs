
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer; // Add this using directive

using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFTAsk01
{
    public class ApplicationDbContext  : DbContext
    {
        public DbSet<User> Users { get; set; }
        public ApplicationDbContext()
        {
        }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // تأكد من تثبيت حزمة Microsoft.EntityFrameworkCore.SqlServer لكي يعمل خيار UseSqlServer
            optionsBuilder.UseSqlServer("Server=LAPTOP-25Q2HGGN;Database=ASP13_EF;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
