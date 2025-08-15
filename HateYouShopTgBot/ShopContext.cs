using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HateYouShopTgBot
{
     class ShopContext : DbContext
    {
        public DbSet<Item> Items { get; set; } = null!;
        public DbSet<Order> orders { get; set; } = null!;
        public DbSet<ItemType> itemTypes { get; set; } = null!;
        public ShopContext()
        {
          //  Database.EnsureCreated();

        }
     
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;
                                    Database=HateShopDb;Trusted_Connection=True;");
        }
       
    }
}
