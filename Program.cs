using Microsoft.EntityFrameworkCore;
using YenThanh.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// Configure DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")?.Trim('"', ' ', '\'');
if (!string.IsNullOrEmpty(connectionString) && (connectionString.StartsWith("postgres://") || connectionString.StartsWith("postgresql://")))
{
    var uri = new Uri(connectionString);
    var userInfo = uri.UserInfo.Split(':');
    connectionString = $"Host={uri.Host};Port={(uri.Port > 0 ? uri.Port : 5432)};Database={uri.LocalPath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};SSL Mode=Require;Trust Server Certificate=True;";
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Auto-migrate the database on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
    
    // Seed Data
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        

        if (!context.Categories.Any())
        {
            var catChung = new YenThanh.API.Models.Category { Name = "Yến chưng tươi", Description = "Yến chưng tươi nguyên chất" };
            var catTinhChe = new YenThanh.API.Models.Category { Name = "Yến tinh chế", Description = "Yến sào đã làm sạch lông" };
            var catCombo = new YenThanh.API.Models.Category { Name = "Combo quà tặng", Description = "Bộ quà tặng yến sào cao cấp" };
            
            context.Categories.AddRange(catChung, catTinhChe, catCombo);
            context.SaveChanges();

            context.Products.AddRange(
                // Yến chưng
                new YenThanh.API.Models.Product { Name = "Yến chưng đường phèn (Hũ 70ml)", Price = 80000, Stock = 100, CategoryId = catChung.Id, ImageUrl = "/yen-hu-nho.png" },
                new YenThanh.API.Models.Product { Name = "Yến hũ chưng sẵn (300ml)", Price = 280000, Stock = 50, CategoryId = catChung.Id, ImageUrl = "/yen-chung.png" },
                
                // Yến tinh chế
                new YenThanh.API.Models.Product { Name = "Yến tinh chế full sợi (10gr)", Price = 290000, Stock = 50, CategoryId = catTinhChe.Id, ImageUrl = "/yen-tron.png" },
                new YenThanh.API.Models.Product { Name = "Yến viên babi tinh chế (10gr)", Price = 230000, Stock = 40, CategoryId = catTinhChe.Id, ImageUrl = "/yen-babi.png" },
                new YenThanh.API.Models.Product { Name = "Chân yến làm sạch (10gr)", Price = 260000, Stock = 30, CategoryId = catTinhChe.Id, ImageUrl = "/chan-yen.png" },
                
                // Combo
                new YenThanh.API.Models.Product { Name = "Combo quà tặng cao cấp", Price = 1600000, Stock = 10, CategoryId = catCombo.Id, ImageUrl = "/combo-qua.png" }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.
app.UseDeveloperExceptionPage(); // Debugging 500 error

// Always enable Swagger for this project so user can manage data
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
