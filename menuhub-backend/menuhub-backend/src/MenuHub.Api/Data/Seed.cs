using MenuHub.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace MenuHub.Api.Data;

public static class Seed
{
    public static async Task RunAsync(AppDbContext db)
    {
        if (await db.Restaurants.AnyAsync()) return;

        var rest = new Restaurant { Name = "MenuHub Burgers", Cnpj = "00.000.000/0000-00", Phone = "+55 81 99999-9999" };
        db.Restaurants.Add(rest);

        db.Tables.AddRange(
            new Table { Restaurant = rest, Code = "T01" },
            new Table { Restaurant = rest, Code = "T02" }
        );

        var cat = new MenuCategory { Restaurant = rest, Name = "Burgers", DisplayOrder = 1 };
        db.MenuCategories.Add(cat);

        db.MenuItems.AddRange(
            new MenuItem { Category = cat, Name = "Cheeseburger", Description = "Pão, carne, queijo", Price = 22.90m },
            new MenuItem { Category = cat, Name = "Duplo Bacon", Description = "Carne dupla e bacon", Price = 32.00m }
        );

        await db.SaveChangesAsync();
    }
}
