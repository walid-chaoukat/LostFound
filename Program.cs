using Microsoft.EntityFrameworkCore;
using WALID_DEVBOX.Data;
using WALID_DEVBOX.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
); 

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();

    if (!context.Categories.Any())
    {
        var categories = new List<Category>
        {
            new Category { Name = "Electronics", Description = "Phones, laptops, chargers" },
            new Category { Name = "Keys", Description = "House and car keys" },
            new Category { Name = "Wallets", Description = "Wallets and cards" },
            new Category { Name = "Bags", Description = "Backpacks and handbags" },
            new Category { Name = "Documents", Description = "IDs, passports, notebooks" }
        };

        context.Categories.AddRange(categories);
        context.SaveChanges();
    }

    if (!context.Items.Any())
    {
        var electronics = context.Categories.First(c => c.Name == "Electronics");
        var keys = context.Categories.First(c => c.Name == "Keys");
        var wallets = context.Categories.First(c => c.Name == "Wallets");
        var bags = context.Categories.First(c => c.Name == "Bags");
        var docs = context.Categories.First(c => c.Name == "Documents");

        var items = new List<Item>
        {
            new Item { Name = "iPhone 14", Description = "Black case, cracked screen protector", Location = "Library", CategoryId = electronics.Id },
            new Item { Name = "Car Keys", Description = "Silver keychain with Toyota key", Location = "Parking Lot", CategoryId = keys.Id },
            new Item { Name = "Leather Wallet", Description = "Brown bifold wallet", Location = "Cafeteria", CategoryId = wallets.Id },
            new Item { Name = "Blue Backpack", Description = "Nike backpack with laptop sleeve", Location = "Room 204", CategoryId = bags.Id },
            new Item { Name = "Student ID", Description = "University ID card", Location = "Main Hall", CategoryId = docs.Id }
        };

        context.Items.AddRange(items);
        context.SaveChanges();
    }

    if (!context.Claims.Any())
    {
        var iphone = context.Items.FirstOrDefault(i => i.Name == "iPhone 14");
        var wallet = context.Items.FirstOrDefault(i => i.Name == "Leather Wallet");

        var claims = new List<Claim>();

        if (iphone != null)
        {
            claims.Add(new Claim
            {
                ClaimantName = "Sara Ahmed",
                ClaimantEmail = "sara.ahmed@example.com",
                ClaimantPhone = "0612345678",
                Status = "Pending",
                Notes = "Lost near the second floor reading room",
                ClaimDate = DateTime.Today.AddDays(-2),
                ItemId = iphone.Id
            });
        }

        if (wallet != null)
        {
            claims.Add(new Claim
            {
                ClaimantName = "Omar Benali",
                ClaimantEmail = "omar.benali@example.com",
                ClaimantPhone = "0698765432",
                Status = "Approved",
                Notes = "Verified ID card inside the wallet",
                ClaimDate = DateTime.Today.AddDays(-1),
                ItemId = wallet.Id
            });
        }

        if (claims.Any())
        {
            context.Claims.AddRange(claims);
            context.SaveChanges();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
