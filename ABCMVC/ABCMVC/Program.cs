using System.Globalization;
using ABCMVC.Services;
using System.Configuration;
using Microsoft.EntityFrameworkCore;
using ABCMVC.Data;
namespace ABCMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
           var configuration = builder.Configuration;
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddHttpClient();
            //
            // Add Session Support - CRITICAL FOR AUTHENTICATION
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var storageConn = configuration.GetConnectionString("AzureStorage") ?? configuration["AzureStorage"];

            if (string.IsNullOrWhiteSpace(storageConn))
            {
                throw new InvalidOperationException(
                    "Azure storage connection string is missing. Please set ConnectionStrings:AzureStorage or AzureStorage in appsettings.json, local.settings.json, or environment variables.");
            }

            // register services with validated connection string and ensure tables created at startup
            builder.Services.AddSingleton<TableStorageService>(sp =>
            {
                var svc = new TableStorageService(storageConn);
                // ensure tables exist at startup (sync wait acceptable during bootstrap)
                svc._customerTableClient.CreateIfNotExists();
                svc._productTableClient.CreateIfNotExists();
                svc._orderTableClient.CreateIfNotExists();
                return svc;
            });

            builder.Services.AddSingleton<BlobService>(sp => new BlobService(storageConn));
            builder.Services.AddSingleton<QueueService>(sp => new QueueService(storageConn, "orders"));
            builder.Services.AddSingleton<AzureFileShareService>(sp => new AzureFileShareService(storageConn, "contracts"));
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("ABCDb2"));
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();
            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
