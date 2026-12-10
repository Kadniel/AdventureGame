namespace AdventureGame;

/// <summary>A Weapon defeats (and removes) a named Goblin in the player's room. Never consumed.</summary>
public class Weapon : Item
{
    public Weapon(string name, string description) : base(name, description)
    {
    }

    public override bool TryUse(Player player, string? target, out string message)
    {
        ArgumentNullException.ThrowIfNull(player);

        if (string.IsNullOrWhiteSpace(target))
        {
            message = $"Specify a Goblin: USE {Name.ToUpperInvariant()} ON <goblin name>.";
            return false;
        }

        Goblin? goblin = player.CurrentRoom.FindGoblin(target);

        if (goblin is not null && player.CurrentRoom.RemoveGoblin(goblin))
        {
            message = $"You strike the {goblin.Name} with the {Name}. The {goblin.Name} is defeated.";
            return true;
        }

        message = "There is no matching Goblin here. Nothing happens.";
        return false;
    }
}
