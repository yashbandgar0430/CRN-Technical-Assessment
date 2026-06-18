using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductEntity = CRN.Product.Domain.Entities.Product;
using ItemEntity = CRN.Product.Domain.Entities.Item;

namespace CRN.Product.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProductEntity> Products { get; set; }

        public DbSet<ItemEntity> Items { get; set; }
    }
}
