using System.Text;
using static AdventureGame.Room;

namespace AdventureGame;

/// <summary>
/// Renders an ASCII map of the rooms the player has visited. Coordinates are derived from the
/// live room graph (breadth-first from the player's room), so passages created later by the
/// Lever appear automatically.
/// </summary>
public static class DungeonMap
{
    private const int CellWidth = 12;
    private const int ConnectorWidth = 3;
    private const int Pitch = CellWidth + ConnectorWidth;

    public static string Render(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        // 1. Assign grid coordinates by walking every connected room.
        Dictionary<Room, (int X, int Y)> positions = new Dictionary<Room, (int X, int Y)>();
        Queue<Room> pending = new Queue<Room>();
        positions[player.CurrentRoom] = (0, 0);
        pending.Enqueue(player.CurrentRoom);

        while (pending.Count > 0)
        {
            Room room = pending.Dequeue();
            (int x, int y) = positions[room];

            foreach (string direction in Directions)
            {
                Room? neighbor = room.GetNeighbor(direction);

                if (neighbor is null || positions.ContainsKey(neighbor))
                {
                    continue;
                }

                (int X, int Y) spot = direction switch
                {
                    NORTH => (x, y - 1),
                    SOUTH => (x, y + 1),
                    EAST => (x + 1, y),
                    _ => (x - 1, y)
                };

                positions[neighbor] = spot;
                pending.Enqueue(neighbor);
            }
        }

        // 2. Keep only visited rooms, indexed by grid cell.
        Dictionary<(int X, int Y), Room> grid = new Dictionary<(int X, int Y), Room>();

        foreach (KeyValuePair<Room, (int X, int Y)> entry in positions)
        {
            if (player.HasVisited(entry.Key))
            {
                grid.TryAdd(entry.Value, entry.Key);
            }
        }

        int minX = grid.Keys.Min(cell => cell.X);
        int maxX = grid.Keys.Max(cell => cell.X);
        int minY = grid.Keys.Min(cell => cell.Y);
        int maxY = grid.Keys.Max(cell => cell.Y);

        // 3. Draw row by row.
        StringBuilder map = new StringBuilder();
        map.AppendLine("Dungeon map (visited rooms):");

        for (int y = minY; y <= maxY; y++)
        {
            StringBuilder rowLine = new StringBuilder();

            for (int x = minX; x <= maxX; x++)
            {
                grid.TryGetValue((x, y), out Room? here);
                rowLine.Append(DrawCell(here, player));

                if (x < maxX)
                {
                    grid.TryGetValue((x + 1, y), out Room? east);
                    rowLine.Append(DrawConnector(here, east, EAST, '-'));
                }
            }

            map.AppendLine(rowLine.ToString().TrimEnd());

            if (y < maxY)
            {
                StringBuilder linkLine = new StringBuilder();

                for (int x = minX; x <= maxX; x++)
                {
                    grid.TryGetValue((x, y), out Room? here);
                    grid.TryGetValue((x, y + 1), out Room? south);
                    char link = LinkSymbol(here, south, SOUTH, '|');
                    linkLine.Append(new string(' ', CellWidth / 2));
                    linkLine.Append(link);
                    linkLine.Append(new string(' ', Pitch - CellWidth / 2 - 1));
                }

                map.AppendLine(linkLine.ToString().TrimEnd());
            }
        }

        map.Append("Legend: <Room> you are here   [Room] visited   --- passage   -#- closed door   -+- open door");
        return map.ToString();
    }

    private static string DrawCell(Room? room, Player player)
    {
        if (room is null)
        {
            return new string(' ', CellWidth);
        }

        string name = room.Name.Length > CellWidth - 2 ? room.Name.Substring(0, CellWidth - 2) : room.Name;
        string text = ReferenceEquals(room, player.CurrentRoom) ? $"<{name}>" : $"[{name}]";
        int left = (CellWidth - text.Length) / 2;
        return text.PadLeft(text.Length + left).PadRight(CellWidth);
    }

    private static string DrawConnector(Room? source, Room? destination, string direction, char passage)
    {
        char symbol = LinkSymbol(source, destination, direction, passage);

        if (symbol == ' ')
        {
            return new string(' ', ConnectorWidth);
        }

        return symbol == passage
            ? new string(passage, ConnectorWidth)
            : $"{passage}{symbol}{passage}";
    }

    /// <summary>' ' when not joined; the passage character; '#' for a closed door; '+' for an open door.</summary>
    private static char LinkSymbol(Room? source, Room? destination, string direction, char passage)
    {
        if (source is null || destination is null || !ReferenceEquals(source.GetNeighbor(direction), destination))
        {
            return ' ';
        }

        Door? door = source.GetDoor(direction);

        if (door is null)
        {
            return passage;
        }

        return door.IsOpen ? '+' : '#';
    }
}
