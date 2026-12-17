using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace CylinderShop.Data
{
    public class CylinderShopContext : DbContext
    {
        public CylinderShopContext(DbContextOptions<CylinderShopContext> options) :base(options) { 
        
        }

        public DbSet<Models.Part> Parts { get; set; }
    }
}
