using CheckerAndMakerApp_23_12_2025.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckerAndMakerApp_23_12_2025.Data
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> Options) : base(Options) { }
        public DbSet<MakerDataModel> MakerDataModel { get; set; }
        public DbSet<CheckerDataModel> CheckerDataModels { get; set; }

    }
}
