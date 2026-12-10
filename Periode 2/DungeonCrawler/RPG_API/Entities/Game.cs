using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Game.Domain.Entities;

public class Game
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(Player))]
    public int PlayerId { get; set; }

    public virtual Player Player { get; set; } = null!;
    public string CurrentLocation { get; set; } = "";
    public int CurrentLevel { get; set; } = 1;
    public bool IsFinished { get; set; }
    public bool IsWon { get; set; }
}