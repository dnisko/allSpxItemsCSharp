
using DataAccess;
using DataAccess.Implementation;
using DataAccess.Interfaces;
using External.Shopify;
using Mappers;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Services.Implementation;
using Services.Interfaces;

namespace allSpxItems
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            

            // -------------------- DB --------------------
            builder.Services.AddDbContext<SpxDbContext>(options => 
            options.UseInMemoryDatabase("SpxDb")); // or SQL Server later

            // -------------------- Repositories --------------------
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

            // -------------------- Services --------------------
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IShopifySyncService, ShopifySyncService>();
            builder.Services.AddScoped<IShopifyMapperService, ShopifyMapperService>();
            builder.Services.AddScoped<ICatalogService, CatalogService>();

            // -------------------- Shopify Client --------------------
            builder.Services.AddHttpClient<IShopifyClient, ShopifyClient>(client =>
            {
                client.BaseAddress = new Uri("https://spx.mk/");
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            // -------------------- AutoMapper --------------------
            //builder.Services.AddAutoMapper(typeof(ProductProfile));
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
                cfg.AddProfile<CategoryProfile>();
            });
            //builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // -------------------- Controllers --------------------
            builder.Services.AddControllers();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddHttpClient<IShopifyClient, ShopifyClient>(client =>
            {
                client.BaseAddress = new Uri("https://spx.mk/");
            });
            builder.Services.AddHttpClient("shopify_html", client =>
            {
                client.BaseAddress = new Uri("https://spx.mk/");

                client.DefaultRequestHeaders.Add(
                    "User-Agent",
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0 Safari/537.36"
                );

                client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml");
                client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
            });

            builder.Services.AddScoped<IShopifyMapperService, ShopifyMapperService>();
            builder.Services.AddScoped<IShopifySyncService, ShopifySyncService>();
            builder.Services.AddScoped<ICollectionCrawlerService, CollectionCrawlerService>();

            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


            var swaggerSettings = builder.Configuration.GetSection("Swagger");
            var darkMode = swaggerSettings.GetValue<bool>("DarkMode");

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Spx API",
                    Version = "v1"
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseStaticFiles();
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                    var swaggerSettings = builder.Configuration.GetSection("Swagger");
                    var darkMode = swaggerSettings.GetValue<bool>("DarkMode");
                    Console.WriteLine($"Dark Mode: {darkMode}");
                    if (darkMode)
                    {
                        c.InjectStylesheet("/swagger-ui/SwaggerDark.css");
                    }
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
