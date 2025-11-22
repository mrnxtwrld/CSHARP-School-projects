using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCOrder.Models;

namespace MVCOrder.Data
{
    public class MVCOrderContext : DbContext
    {
        public MVCOrderContext (DbContextOptions<MVCOrderContext> options)
            : base(options)
        {
        }

        public DbSet<MVCOrder.Models.Product> Product { get; set; } = default!;
        public DbSet<MVCOrder.Models.Customer> Customer { get; set; } = default!;
        public DbSet<MVCOrder.Models.Order> Order { get; set; } = default!;
    }
}
