namespace AdventureGame;

/// <summary>A Potion restores a Wounded player to Healthy and is consumed on success.</summary>
public class Potion : Item
{
    public Potion(string name, string description) : base(name, description)
    {
    }

    public override bool TryUse(Player player, string? target, out string message)
    {
        ArgumentNullException.ThrowIfNull(player);

        if (target is not null)
        {
            message = $"The {Name} does not accept a target.";
            return false;
        }

        return player.TryRecoverWithPotion(this, out message);
    }
}
