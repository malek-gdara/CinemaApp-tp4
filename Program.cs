using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Repositories;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// --- Identity ---
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("IdentityConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(o => o.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.Configure<IdentityOptions>(o =>
{
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireNonAlphanumeric = false;
});

builder.Services.AddRazorPages();
builder.Services.AddScoped<IUserCustomerService, UserCustomerService>();
// --- fin Identity ---

// Enregistrement du DbContext avec SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection2")));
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
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenericRepository<MembershipType>>(sp =>
    new GenericRepository<MembershipType>(sp.GetRequiredService<RentalDbContext>()));

// --- Services ---
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ReviewService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // AVANT UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllers();
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// --- Seed Identity (rôles + admin) ---
await IdentitySeeder.SeedAsync(app.Services);

app.Run();