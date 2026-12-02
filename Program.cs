
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


var catalogConnection =builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        catalogConnection,
        ServerVersion.AutoDetect(catalogConnection!)
    )
);

var rentalConnection =builder.Configuration.GetConnectionString("DefaultConnection2");

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseMySql(
        rentalConnection,
        ServerVersion.AutoDetect(rentalConnection!)
    )
);


var mongoSettings = builder.Configuration.GetSection("MongoDbSettings")
    .Get<MongoDbSettings>()
    ?? throw new InvalidOperationException("Configuration MongoDB manquante.");

builder.Services.AddSingleton(mongoSettings);
builder.Services.AddSingleton<ReviewService>();
builder.Services.AddScoped<RentalService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();