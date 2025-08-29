using Microsoft.AspNetCore.SignalR;
using MVCBartenderApplication.Models;
using Microsoft.EntityFrameworkCore;


namespace MVCBartenderApplication.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CocktailId { get; set; }
        public string CustomerName { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Cocktail? Cocktail { get; set; } = null;
    }
}