using DiscordBot.Database;
using DiscordBot.Services;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.WriteLine($"this Discord bot is now setting up...");
var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(new DiscordSocketConfig
{
    GatewayIntents = GatewayIntents.Guilds | GatewayIntents.GuildMessages
});
builder.Services.AddSingleton<DiscordSocketClient>();
builder.Services.AddSingleton(provider =>
{
    var client = provider.GetRequiredService<DiscordSocketClient>();
    return new InteractionService(client);
});

// Login and Start
Env.TraversePath().Load("discordbot.env");

//ADD THE NORMAL SERVICES
var dbPath = Environment.GetEnvironmentVariable("DB_PATH") ?? "discordbot.db";
builder.Services.AddDbContextFactory<DiscordBotDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));

// builder.Services.AddSingleton<SERVICE TYPE HERE>();

//Build host and client sockets
Console.WriteLine($"Services added, now building app...");
using IHost host = builder.Build();
using (var scope = host.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<DiscordBotDbContext>>();
    using var context = factory.CreateDbContext();
    context.Database.Migrate();
    Console.WriteLine("✅ Database schema verified and updated successfully!");
}
var client = host.Services.GetRequiredService<DiscordSocketClient>();
InteractionService? interactionService = host.Services.GetRequiredService<InteractionService>();

//basic client setup for logging, ready state, and execution of commands

bool commandsRegistered = false;
// Load modules once before connecting
await interactionService.AddModulesAsync(typeof(Program).Assembly, host.Services);

client.Ready += async () =>
{
    if (commandsRegistered)
        return;

    commandsRegistered = true;

    try
    {
        await Task.Delay(3000);
        foreach (SocketGuild guild in client.Guilds)
        {
            await interactionService.RegisterCommandsToGuildAsync(guild.Id);
            Console.WriteLine($"✅ Registered {interactionService.Modules.Count} modules to {guild.Name}");
        }

        Console.WriteLine($"✅ Connected all guilds! Count: {client.Guilds.Count}");
    }
    catch (Exception ex)
    {
        commandsRegistered = false; // allow retry if registration failed
        Console.WriteLine($"READY HANDLER FAILED: {ex}");
    }
};

client.SlashCommandExecuted += async (interaction) =>
{
    var ctx = new SocketInteractionContext(client, interaction);

    var user = ctx.User;
    var commandName = interaction.Data.Name;

    await interactionService.ExecuteCommandAsync(ctx, host.Services);
};
interactionService.SlashCommandExecuted += CommandLogger.LogCommandCall;
client.Log += msg => { Console.WriteLine(msg.ToString()); return Task.CompletedTask; };
interactionService.Log += msg => { Console.WriteLine(msg.ToString()); return Task.CompletedTask; };

string apiKey = Environment.GetEnvironmentVariable("DiscordToken") ?? throw new Exception("Discord token Environment variable not found");
Console.WriteLine($"Discord token found, Bot will now begin!");

await client.LoginAsync(TokenType.Bot, apiKey);
await client.StartAsync();
await host.RunAsync();