namespace AdventureGame;

/// <summary>
/// A creature guarding exactly one exit of the room that contains it. It reacts only when the
/// player attempts that exit and is defeated by removal from the room.
/// </summary>
public class Goblin
{
    public string Name { get; }
    public string GuardedDirection { get; }

    public Goblin(string name, string guardedDirection)
    {
        if (!Room.IsDirection(guardedDirection))
        {
            throw new ArgumentException("Use a cardinal direction.", nameof(guardedDirection));
        }

        Name = name;
        GuardedDirection = guardedDirection;
    }

    public bool TryBlockPassage(Player player, string direction, out string message)
    {
        return TryBlockPassage(player, direction, out message, out _);
    }

    /// <returns>True when this Goblin blocked the attempted passage.</returns>
    public bool TryBlockPassage(Player player, string direction, out string message, out bool fatalEncounter)
    {
        ArgumentNullException.ThrowIfNull(player);
        fatalEncounter = false;

        if (direction != GuardedDirection ||
            !ReferenceEquals(player.CurrentRoom.FindGuard(direction), this))
        {
            message = string.Empty;
            return false;
        }

        PlayerHealth outcome = player.ReceiveGoblinAttack();
        fatalEncounter = outcome == PlayerHealth.Defeated;
        message = fatalEncounter
            ? $"The {Name} attacks again. You have been defeated."
            : $"The {Name} blocks your path and strikes you. You are Wounded.";
        return true;
    }
}
