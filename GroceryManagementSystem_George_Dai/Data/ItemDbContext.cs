using Microsoft.EntityFrameworkCore;
using GroceryManagementSystem_George_Dai.Models;
namespace GroceryManagementSystem_George_Dai.Data
{
    public class ItemDbContext : DbContext
    {
        public ItemDbContext(DbContextOptions<ItemDbContext> options) : base(options)
        {
        }
        public DbSet<Item> Items { get; set; }
    }
}
