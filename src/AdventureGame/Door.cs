namespace AdventureGame;

/// <summary>
/// A Door blocks one passage between two rooms (both rooms share this one object).
/// Invariant: an open Door is never locked.
/// </summary>
public class Door : IOpenable
{
    private readonly Item? _requiredKey;

    public string Name { get; }
    public bool IsLocked { get; private set; }
    public bool IsOpen { get; private set; }

    public Door(string name, Item? requiredKey = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A Door must have a name.", nameof(name));
        }

        Name = name;
        _requiredKey = requiredKey;
        IsLocked = requiredKey is not null;
    }

    public bool TryOpen(Player player, out string message)
    {
        ArgumentNullException.ThrowIfNull(player);

        if (IsOpen)
        {
            message = $"The {Name} is already open.";
            return false;
        }

        if (IsLocked)
        {
            if (_requiredKey is null || !player.Carries(_requiredKey))
            {
                message = $"The {Name} is locked. You need its key.";
                return false;
            }

            IsLocked = false;
            IsOpen = true;
            message = $"You unlock and open the {Name}.";
            return true;
        }

        IsOpen = true;
        message = $"You open the {Name}.";
        return true;
    }
}
