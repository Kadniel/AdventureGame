namespace AdventureGame;

/// <summary>
/// A collectible game object. Items have their own identity independent of any room.
/// Specialized items (Lamp, Potion, Weapon) override <see cref="TryUse"/>.
/// </summary>
public class Item
{
    public string Name { get; }
    public string Description { get; }

    public Item(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Item name cannot be blank.", nameof(name));
        }

        Name = name;
        Description = description;
    }

    /// <summary>
    /// Virtual operation: the runtime type of the item decides what "use" means.
    /// An ordinary item cannot be used.
    /// </summary>
    public virtual bool TryUse(Player player, string? target, out string message)
    {
        message = $"You cannot use the {Name}.";
        return false;
    }
}
