using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Models;

namespace DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Company> Company { get; set; }

        public DbSet<ApplicationUser> ApplicationUser { get; set; }

        public DbSet<ClubManager> ClubManager { get; set; }

        public DbSet<CustomerClubs> CustomerClubs { get; set; }

        public DbSet<UserWallet> UserWallet { get; set; }

        public DbSet<Earning> Earning { get; set; }

        public DbSet<Payment> Payment { get; set; }
    }
}
