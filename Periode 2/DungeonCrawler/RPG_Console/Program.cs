using System.Net.Http.Json;

using var client = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5241")
};

try
{
    var status = await client.GetFromJsonAsync<StatusDto>("/api/game/status");
    Console.WriteLine(status?.Message);
}
catch (HttpRequestException)
{
    Console.WriteLine("De API is niet bereikbaar. Controleer of de API draait.");
}

while (true)
{
    SchrijfInKleur("\n╔════════════════════════════╗", ConsoleColor.DarkCyan);
    SchrijfInKleur("║       DUNGEON CRAWLER      ║", ConsoleColor.Cyan);
    SchrijfInKleur("╚════════════════════════════╝", ConsoleColor.DarkCyan);
    Console.WriteLine("[1] Nieuw spel");
    Console.WriteLine("[2] Spelinformatie");
    Console.WriteLine("[3] Spel ophalen");
    Console.WriteLine("[0] Afsluiten");
    Console.Write("Jouw keuze: ");

    string? keuze = Console.ReadLine();

    if (keuze == "0" || keuze == null)
    {
        break;
    }
    else if (keuze == "2")
    {
        try
        {
            var info = await client.GetFromJsonAsync<GameInfoDto>("/api/game/info");

            if (info is not null)
            {
                Console.WriteLine($"\nTitel: {info.Title}");
                Console.WriteLine($"Omschrijving: {info.Description}");
                Console.WriteLine($"Aantal levels: {info.LevelCount}");
            }
        }
        catch (HttpRequestException)
        {
            SchrijfInKleur(
                "Kan de spelinformatie niet ophalen. Controleer of de API draait.",
                ConsoleColor.Yellow);
        }
    }
    else if (keuze == "1")
    {
        await StartNieuwSpelAsync(client);
    }
    else if (keuze == "3")
    {
        await HaalSpelOpAsync(client);
    }
    else
    {
        SchrijfInKleur("Kies 1, 2, 3 of 0.", ConsoleColor.Yellow);
    }
}

static async Task StartNieuwSpelAsync(HttpClient client)
{
    Console.Write("\nWat is je spelernaam? ");
    string? naam = Console.ReadLine()?.Trim();

    if (string.IsNullOrWhiteSpace(naam))
    {
        SchrijfInKleur("Vul eerst een naam in.", ConsoleColor.Yellow);
        return;
    }

    GameResponse? game;

    try
    {
        using var response = await client.PostAsJsonAsync(
            "/api/game", new StartGameRequest(naam));

        if (!response.IsSuccessStatusCode)
        {
            SchrijfInKleur(
                $"Nieuw spel starten mislukt (HTTP {(int)response.StatusCode}).",
                ConsoleColor.Yellow);
            return;
        }

        game = await response.Content.ReadFromJsonAsync<GameResponse>();
    }
    catch (HttpRequestException)
    {
        SchrijfInKleur("Controleer of de API draait.", ConsoleColor.Yellow);
        return;
    }

    if (game is null)
    {
        SchrijfInKleur("De API gaf geen spelgegevens terug.", ConsoleColor.Yellow);
        return;
    }

    Console.WriteLine($"\n{game.Message}");
    Console.WriteLine($"Startlocatie: {game.CurrentLocation}");
    Console.WriteLine($"Game-ID: {game.Id}");
    SpeelDungeon(naam);
}

static async Task HaalSpelOpAsync(HttpClient client)
{
    Console.Write("\nWelk game-ID wil je ophalen? ");

    if (!int.TryParse(Console.ReadLine(), out int gameId) || gameId <= 0)
    {
        SchrijfInKleur("Vul een geldig game-ID in.", ConsoleColor.Yellow);
        return;
    }

    try
    {
        using var response = await client.GetAsync($"/api/game/{gameId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            SchrijfInKleur("Dit spel bestaat niet.", ConsoleColor.Yellow);
            return;
        }

        if (!response.IsSuccessStatusCode)
        {
            SchrijfInKleur(
                $"Ophalen mislukt (HTTP {(int)response.StatusCode}).",
                ConsoleColor.Yellow);
            return;
        }

        var game = await response.Content.ReadFromJsonAsync<GameResponse>();

        if (game is null)
        {
            SchrijfInKleur("De API gaf geen spelgegevens terug.", ConsoleColor.Yellow);
            return;
        }

        Console.WriteLine($"\n{game.Message}");
        Console.WriteLine($"Game-ID: {game.Id}");
        Console.WriteLine($"Speler: {game.PlayerName}");
        Console.WriteLine($"Locatie: {game.CurrentLocation}");
        Console.WriteLine($"Level: {game.CurrentLevel}");
        Console.WriteLine($"HP: {game.Health}/{game.MaxHealth}");
        Console.WriteLine($"Aanval: {game.Attack}");
        Console.WriteLine($"Afgerond: {(game.IsFinished ? "Ja" : "Nee")}");
        Console.WriteLine($"Gewonnen: {(game.IsWon ? "Ja" : "Nee")}");
    }
    catch (HttpRequestException)
    {
        SchrijfInKleur("Controleer of de API draait.", ConsoleColor.Yellow);
    }
}

static void SpeelDungeon(string naam)
{
    int hp = 20;
    bool heeftDrankje = true;
    string[] monsters = { "Goblin", "Skelet", "Draak" };

    for (int kamer = 0; kamer < monsters.Length; kamer++)
    {
        string monster = monsters[kamer];
        int monsterHp = 6 + kamer * 3;
        int monsterSchade = 2 + kamer;

        SchrijfInKleur(
            $"\n══ Kamer {kamer + 1} van {monsters.Length} · {monster} ══",
            ConsoleColor.Cyan);

        while (monsterHp > 0)
        {
            ToonLevensbalk(hp);
            Console.WriteLine($"{monster} heeft {monsterHp} HP.");
            Console.WriteLine($"Drankjes over: {(heeftDrankje ? 1 : 0)}");
            Console.Write("[1] Aanvallen  [2] Genezen  [0] Vluchten > ");

            switch (Console.ReadLine())
            {
                case "1":
                    monsterHp -= 4;
                    Console.WriteLine($"Je doet 4 schade aan de {monster}.");
                    break;

                case "2":
                    if (!heeftDrankje || hp == 20)
                    {
                        SchrijfInKleur(
                            "Je hebt geen drankje over of je HP is al vol.",
                            ConsoleColor.Yellow);
                        continue;
                    }

                    int herstel = Math.Min(10, 20 - hp);
                    hp += herstel;
                    heeftDrankje = false;
                    SchrijfInKleur($"+{herstel} HP. Het drankje is op.", ConsoleColor.Green);
                    continue;

                case "0":
                case null:
                    Console.WriteLine("Je vlucht terug naar de ingang.");
                    return;

                default:
                    SchrijfInKleur("Kies 1, 2 of 0.", ConsoleColor.Yellow);
                    continue;
            }

            if (monsterHp <= 0)
            {
                SchrijfInKleur($"Je hebt de {monster} verslagen!", ConsoleColor.Green);
                break;
            }

            hp -= monsterSchade;
            SchrijfInKleur($"De {monster} slaat terug. -{monsterSchade} HP.", ConsoleColor.Red);

            if (hp <= 0)
            {
                SchrijfInKleur(
                    "\nGAME OVER · Je gaat terug naar het hoofdmenu.",
                    ConsoleColor.Red);
                return;
            }
        }
    }

    SchrijfInKleur($"\n★ GEWONNEN! {naam} opent de schatkist. ★", ConsoleColor.Yellow);
}

static void ToonLevensbalk(int hp)
{
    string vol = new string('█', hp);
    string leeg = new string('░', 20 - hp);
    ConsoleColor kleur = hp <= 6 ? ConsoleColor.Red : ConsoleColor.Green;

    SchrijfInKleur($"\nHP [{vol}{leeg}] {hp}/20", kleur);
}

static void SchrijfInKleur(string tekst, ConsoleColor kleur)
{
    Console.ForegroundColor = kleur;
    Console.WriteLine(tekst);
    Console.ResetColor();
}

public record StatusDto(string Message);
public record GameInfoDto(string Title, string Description, int LevelCount);
public record StartGameRequest(string PlayerName);
public record GameResponse(
    int Id,
    string PlayerName,
    string CurrentLocation,
    int CurrentLevel,
    int Health,
    int MaxHealth,
    int Attack,
    bool IsFinished,
    bool IsWon,
    string Message);