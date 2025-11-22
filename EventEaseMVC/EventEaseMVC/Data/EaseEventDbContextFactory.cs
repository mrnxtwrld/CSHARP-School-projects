using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace EventEaseMVC.Data
{
    public class EaseEventDbContextFactory : IDesignTimeDbContextFactory<EaseEventDbContext>
    {
        public EaseEventDbContext CreateDbContext(string[] args)
        {
            // Ensure correct working directory
            var basePath = Directory.GetCurrentDirectory();
            
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<EaseEventDbContext>();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new EaseEventDbContext(optionsBuilder.Options);
        }
    }
}
   

