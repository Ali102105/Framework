using Game.Api.Models;
namespace Game.Api.Services;

using Game.Domain;
using Game.Domain.Entities;
using GameEntity = Game.Domain.Entities.Game;
using Microsoft.EntityFrameworkCore;

public record GameInfoDto(string Title, string Description, int LevelCount);

public class GameService
{
    private readonly GameDbContext _context;

    public GameService(GameDbContext context)
    {
        _context = context;
    }

    public GameInfoDto GetInfo()
    {
        return new GameInfoDto(
            "Dungeon Crawler",
            "Versla drie monsters en vind de schat.",
            3
        );
    }

    public async Task<GameResponse> StartAsync(StartGameRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PlayerName))
        {
            throw new ArgumentException("Vul een spelernaam in.");
        }

        var speler = new Player
        {
            Name = request.PlayerName.Trim()
        };

        var game = new GameEntity
        {
            Player = speler,
            CurrentLocation = "Ingang van de dungeon"
        };

        _context.Games.Add(game);
        await _context.SaveChangesAsync();

        return MaakGameResponse(game, $"Welkom, {speler.Name}!");
    }

    public async Task<GameResponse?> GetAsync(int gameId)
    {
        var game = await _context.Games
            .Include(g => g.Player)
            .SingleOrDefaultAsync(g => g.Id == gameId);

        if (game is null)
        {
            return null;
        }

        return MaakGameResponse(game, $"Welkom terug, {game.Player.Name}!");
    }

    private static GameResponse MaakGameResponse(GameEntity game, string bericht)
    {
        return new GameResponse
        {
            Id = game.Id,
            PlayerName = game.Player.Name,
            CurrentLocation = game.CurrentLocation,
            CurrentLevel = game.CurrentLevel,
            Health = game.Player.Health,
            MaxHealth = game.Player.MaxHealth,
            Attack = game.Player.Attack,
            IsFinished = game.IsFinished,
            IsWon = game.IsWon,
            Message = bericht
        };
    }
}