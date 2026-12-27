using DiscordBot.Services;
using Discord;
using Discord.Interactions;
using Discord.WebSocket;

namespace DiscordBot.Modules
{
    public class AdminModule : InteractionModuleBase<SocketInteractionContext>
    {
        private readonly InteractionService _interactionService;

        public AdminModule(InteractionService interactionService)
        {
            _interactionService = interactionService;
        }

        [SlashCommand("help", "Get a list of all slash commands this bot has. ")]
        public async Task ListCommands()
        {
            var commands = _interactionService.SlashCommands;
            var commandList = string.Join("\n", commands.Select(c => $"**/{c.Name}** - {c.Description}"));
            await RespondAsync($"### Available Commands:\n{commandList}");
        }



        [SlashCommand("setup", "Configure the server settings.")]
        [DefaultMemberPermissions(GuildPermission.Administrator)]
        public async Task SetupCommandAsync(
            [Summary(description: "The name of the guild")] string GuildName)
        {
            await DeferAsync(ephemeral: true);

        }



        [SlashCommand("player-list", "Get your servers current registered player list.")]
        public async Task GetPlayersInGuildAsList(
            [Summary(description: "Is this a public or private query?")] bool isEphemeral = true)
        {
            await DeferAsync(ephemeral: isEphemeral); //we will be ephemeral but give the option to have it be static
        }

        //get all all active splits, get all splits in guild by impliciation or ID,

    }
}