using MVCBartenderApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace MVCBartenderApplication.Models
{
    public class Cocktail
    {
        public int Id { get; set; }
        public string Name { get; set; } = ""; 
        public decimal Price { get; set; }
    }
}
