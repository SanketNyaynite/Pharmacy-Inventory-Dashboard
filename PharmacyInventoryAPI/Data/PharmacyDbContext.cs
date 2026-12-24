using Microsoft.EntityFrameworkCore;
using PharmacyInventoryAPI.Models;

namespace PharmacyInventoryAPI.Data
{
    public class PharmacyDbContext : DbContext
    {
        public PharmacyDbContext(
            DbContextOptions<PharmacyDbContext> options)
            : base(options)
        {
        }

        public DbSet<MedicationStock> MedicationStocks
            => Set<MedicationStock>();
    }
}
