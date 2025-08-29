using MVCBartenderApplication;
using MVCBartenderApplication.Models;

public static class DbInitializer
{
    public static void Initialize(BarContext context)
    {
        if (context.Cocktails.Any()) return; 

        var cocktails = new Cocktail[]
        {
            new Cocktail { Id = 1, Name = "Mojito", Price = 8.50m },
            new Cocktail { Id = 2, Name = "Margarita", Price = 9.00m },
            new Cocktail { Id = 3, Name = "Old Fashioned", Price = 10.00m }
        };

        context.Cocktails.AddRange(cocktails);
        context.SaveChanges();
    }
}