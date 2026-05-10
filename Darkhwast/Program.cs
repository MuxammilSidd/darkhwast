using Microsoft.EntityFrameworkCore;
using Darkhwast.Data;
using Darkhwast.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Entity Framework — configure database provider based on connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=Darkhwast.db";

if (connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase)
    || connectionString.EndsWith(".db", StringComparison.OrdinalIgnoreCase))
{
    // SQLite — works without SQL Server installed
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(connectionString));
}
else
{
    // SQL Server
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}

// Register FileUploadService
builder.Services.AddScoped<FileUploadService>();

// Session configuration
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "Darkhwast.Session";
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Seed database on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbSeeder.Seed(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
