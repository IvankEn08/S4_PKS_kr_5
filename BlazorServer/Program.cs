using BlazorServer.Data;
using BlazorShared;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var databasePath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "products.db");
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

await SeedDatabaseAsync(app);

app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();


app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();

static async Task SeedDatabaseAsync(WebApplication app)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ProductsDbContext>();

    await db.Database.EnsureCreatedAsync();

    if (await db.Products.AnyAsync())
    {
        return;
    }

    db.Products.AddRange(
        new Product
        {
            Name = "Ноутбук Acer Aspire 5",
            Price = 64990,
            Quantity = 7,
            Description = "15.6 дюйма, Ryzen 5, 16 ГБ RAM, SSD 512 ГБ"
        },
        new Product
        {
            Name = "Смартфон Samsung Galaxy A55",
            Price = 39990,
            Quantity = 12,
            Description = "AMOLED-экран, 256 ГБ памяти, поддержка 5G"
        },
        new Product
        {
            Name = "Беспроводные наушники JBL Tune",
            Price = 5990,
            Quantity = 24,
            Description = "Bluetooth, активное шумоподавление, до 40 часов работы"
        });

    await db.SaveChangesAsync();
}
