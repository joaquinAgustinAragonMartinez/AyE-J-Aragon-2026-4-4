using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace tp_25
{
    internal class AppDbContext
    {
        internal class AppDbContext : DbContext
        {
            public DbSet<Pokemon> pokemon => Set<Pokemon>();

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                string connectionString = "port=3307;Database=pokedex;Uid=root;Server=localhost;pwd=;";
                var serverVersion = ServerVersion.AutoDetect(connectionString);
                optionsBuilder.UseMySql(connectionString, serverVersion);
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {

            }
        }
    }
}
