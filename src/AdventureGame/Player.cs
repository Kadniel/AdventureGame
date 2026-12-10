using static AdventureGame.Room;

namespace AdventureGame;

/// <summary>
/// Owns the player's location, return direction, inventory and health.
/// Setters are private; every change goes through a guarded operation.
/// </summary>
public class Player
{
    private readonly List<Item> _inventory = new List<Item>();
    private readonly HashSet<Room> _visitedRooms = new HashSet<Room>();

    public Room CurrentRoom { get; private set; }
    public string? ReturnDirection { get; private set; }
    public PlayerHealth Health { get; private set; } = PlayerHealth.Healthy;
    public bool IsDefeated => Health == PlayerHealth.Defeated;
    public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();

    public Player(Room startingRoom)
    {
        CurrentRoom = startingRoom ?? throw new ArgumentNullException(nameof(startingRoom));
        _visitedRooms.Add(startingRoom);
    }

    public bool HasVisited(Room room)
    {
        return _visitedRooms.Contains(room);
    }

    // ---- movement ----

    public bool TryMove(string direction, out string message)
    {
        return TryMove(direction, out message, out _);
    }

    public bool TryMove(string direction, out string message, out bool fatalEncounter)
    {
        fatalEncounter = false;

        if (direction != NORTH && direction != SOUTH && direction != EAST && direction != WEST)
        {
            message = $"Unknown direction {direction}. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.";
            return false;
        }

        Room? destination = CurrentRoom.GetNeighbor(direction);

        if (destination is null)
        {
            message = $"There is no exit {direction} from {CurrentRoom.Name}.";
            return false;
        }

        Door? door = CurrentRoom.GetDoor(direction);

        if (door is not null && !door.IsOpen)
        {
            message = $"The {door.Name} is closed. You cannot pass.";
            return false;
        }

        Goblin? guard = CurrentRoom.FindGuard(direction);

        if (guard is not null && guard.TryBlockPassage(this, direction, out message, out fatalEncounter))
        {
            return false;
        }

        ReturnDirection = GetReciprocalDirection(direction);
        CurrentRoom = destination;
        _visitedRooms.Add(destination);
        message = $"You move {direction} to {CurrentRoom.Name}.";
        return true;
    }

    // ---- inventory ----

    public Item? FindItem(string itemName)
    {
        return _inventory.Find(item =>
            string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Identity (not name) comparison: is this exact object carried?</summary>
    public bool Carries(Item item)
    {
        foreach (Item carried in _inventory)
        {
            if (ReferenceEquals(carried, item))
            {
                return true;
            }
        }

        return false;
    }

    public bool TryTake(string itemName, out string message)
    {
        Item? item = CurrentRoom.FindItem(itemName);

        if (item is null)
        {
            message = CurrentRoom.HasFixture(itemName)
                ? $"The {itemName} cannot be taken."
                : $"There is no {itemName} in {CurrentRoom.Name}.";
            return false;
        }

        CurrentRoom.RemoveItem(item);
        _inventory.Add(item);
        message = $"You take the {item.Name}.";
        return true;
    }

    public bool TryDrop(string itemName, out string message)
    {
        int matchIndex = _inventory.FindIndex(item =>
            string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));

        if (matchIndex < 0)
        {
            message = $"You are not carrying {itemName}.";
            return false;
        }

        Item item = _inventory[matchIndex];
        CurrentRoom.PlaceItem(item);
        _inventory.RemoveAt(matchIndex);
        message = $"You drop the {item.Name}.";
        return true;
    }

    // ---- health ----

    /// <summary>Terminal defeat (the Grue goes straight to Defeated).</summary>
    public void Defeat()
    {
        Health = PlayerHealth.Defeated;
    }

    /// <summary>Healthy becomes Wounded; Wounded becomes Defeated.</summary>
    public PlayerHealth ReceiveGoblinAttack()
    {
        Health = Health == PlayerHealth.Healthy
            ? PlayerHealth.Wounded
            : PlayerHealth.Defeated;
        return Health;
    }

    /// <summary>Validates the whole transition first (carried, Wounded), then consumes the exact potion and heals.</summary>
    public bool TryRecoverWithPotion(Potion potion, out string message)
    {
        ArgumentNullException.ThrowIfNull(potion);

        int index = _inventory.FindIndex(item => ReferenceEquals(item, potion));

        if (index < 0)
        {
            message = $"You must carry the {potion.Name} to use it.";
            return false;
        }

        if (Health != PlayerHealth.Wounded)
        {
            message = $"You are already Healthy. The {potion.Name} is not needed.";
            return false;
        }

        _inventory.RemoveAt(index);
        Health = PlayerHealth.Healthy;
        message = $"You drink the {potion.Name} and recover. You are Healthy.";
        return true;
    }
}
