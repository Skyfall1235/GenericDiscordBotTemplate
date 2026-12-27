# .NET 8 Discord Bot Template

A clean, reusable starter template for building **Discord.Net** bots on **.NET 8** with **EF Core (SQLite)** and **DotNetEnv**. 

## Why I Built This
Starting a new Discord bot usually means repeating the same boilerplate: wiring up dependency injection, fighting with slash command registration, configuring EF Core migrations, and making sure secrets don't accidentally end up in Git. 

I built this template to give myself a consistent, ready-to-run baseline where:
- Secrets stay out of source control via a gitignored `.env` file.
- Database schemas are handled automatically via EF Core Migrations on startup.
- Database integration is prepared in advance to skip tedious startup.
- Slash commands and basic utility is setup and ready for expansion.
- The bot source code is build upon a service based architecture, like i am already familiar with.
- The bot is ready to deploy onto the docker engine.

## What's Included / What You Can Do With It
- **Slash Commands & Interactions**: Pre-wired with `Discord.Net`'s `InteractionService` and a one-time registration guard in the `Ready` event so your bot won't spam Discord's API on reconnects.
- **Automatic Local Database**: Uses EF Core with SQLite (`discordbot.db`). On startup, `context.Database.Migrate()` automatically verifies and applies pending migrations.
- **Simple Configuration**: Loads environment variables from `discordbot.env` using `DotNetEnv`, keeping `launchSettings.json` completely free of secrets.
- **Ready for Docker**: Includes container launch profile support so you can easily deploy your bot later.
- **Extensible Architecture**: Built on `Microsoft.Extensions.Hosting` and Dependency Injection—just register your custom services in `Program.cs` and add your interaction modules.

## Getting Started

### 1. Create Your Bot from This Template
1. Click **Use this template** on GitHub to create a new repository.
2. Clone your new repository (via GitHub Desktop or CLI).
3. *(Optional)* Rename the solution, project, namespaces, and `docker-compose.yml` references to match your new bot.

### 2. Configure Your Environment
Create a `discordbot.env` file in the same folder as `GenericDiscordBot.csproj` (this file is gitignored):

```env
DiscordToken=your_discord_bot_token_here
DB_PATH=discordbot.db
