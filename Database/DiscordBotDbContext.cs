using Microsoft.EntityFrameworkCore;

namespace DiscordBot.Database;
public class DiscordBotDbContext(DbContextOptions<DiscordBotDbContext> options) : DbContext(options)
{
    //create dbsets of the tpye you wish to store
    //public DbSet<Player> Players { get; set; }

    //addconfigurations for each model and its data types here for constraints
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
