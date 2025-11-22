using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DemoApp1.Models;

namespace DemoApp1.Data
{
    public class DemoApp1Context : DbContext
    {
        public DemoApp1Context (DbContextOptions<DemoApp1Context> options)
            : base(options)
        {
        }

        public DbSet<DemoApp1.Models.Student> Student { get; set; } = default!;
    }
}
