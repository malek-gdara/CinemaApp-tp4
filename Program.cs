using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Enregistrement du DbContext avec SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection2")));
builder.Services.AddSingleton<AspCoreFirstApp.Services.ReviewService>();
builder.Services.AddScoped<AspCoreFirstApp.Services.RentalService>();
// Repositories génériques (chaque entité est liée à son propre DbContext)
builder.Services.AddScoped<IGenericRepository<Movie>>(sp =>
    new GenericRepository<Movie>(sp.GetRequiredService<ApplicationDbContext>()));
builder.Services.AddScoped<IGenericRepository<Genre>>(sp =>
    new GenericRepository<Genre>(sp.GetRequiredService<ApplicationDbContext>()));

builder.Services.AddScoped<IGenericRepository<Customer>>(sp =>
    new GenericRepository<Customer>(sp.GetRequiredService<RentalDbContext>()));
builder.Services.AddScoped<IGenericRepository<Rental>>(sp =>
    new GenericRepository<Rental>(sp.GetRequiredService<RentalDbContext>()));
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();