using Azure.Storage.Blobs;
using RetailMVC.Services;

namespace RetailMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // blobserviceclient (Azure SDK)
            builder.Services.AddSingleton(x =>
            {
                string connString = builder.Configuration.GetConnectionString("AzureStorage");
                return new BlobServiceClient(connString); // blobs
            });
            //register custom blob service
            builder.Services.AddSingleton<BlobService>(x =>
            {
                string connString = builder.Configuration.GetConnectionString("AzureStorage");
                return new BlobService(connString); // blobs
            });
            //register custom table service
            builder.Services.AddSingleton<TableService>(x =>
            {
                string connString = builder.Configuration.GetConnectionString("AzureStorage");
                return new TableService(connString); // tables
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

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
