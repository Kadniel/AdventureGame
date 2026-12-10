using static AdventureGame.ICommand;
using static AdventureGame.Room;

namespace AdventureGame;

public class Program
{
    public const string QUIT = "QUIT";

    private static readonly string CommandSummary =
        $"{GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, " +
        $"{USE} <item name> [ON <target>], {OPEN} <object name>, {INTERACT} <object name>, " +
        $"{INVENTORY}, {MAP}, {QUIT}";

    public static void Main()
    {
        UseUtf8IfInteractive();

        Dungeon dungeon = new Dungeon();
        Player player = new Player(dungeon.Entrance);

        IReadOnlyList<ICommand> commands = new ICommand[]
        {
            new GoCommand(),
            new LookCommand(),
            new TakeCommand(),
            new DropCommand(),
            new InventoryCommand(),
            new UseCommand(),
            new OpenCommand(),
            new InteractCommand(),
            new MapCommand()
        };

        Console.WriteLine("Adventure Game — Capstone");
        Console.WriteLine($"Commands: {CommandSummary}.");
        ShowRoom(player);

        while (true)
        {
            Console.Write("> ");
            string normalized = NormalizeInput(Console.ReadLine());

            if (normalized.Length == 0)
            {
                Console.WriteLine($"Enter a command: {CommandSummary}.");
                continue;
            }

            string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string verb = words[0];
            string target = words.Length > 1 ? string.Join(" ", words, 1, words.Length - 1) : "";

            // QUIT is a game-control command: always safe, never reaches the Grue.
            if (verb == QUIT)
            {
                if (words.Length != 1)
                {
                    Console.WriteLine($"{QUIT} takes no arguments.");
                    continue;
                }

                Console.WriteLine("You leave the dungeon.");
                break;
            }

            // Phase 1: recognize the verb, then check argument structure only.
            ICommand? selected = FindCommand(verb, commands);

            if (selected is null)
            {
                Console.WriteLine($"Unknown command. Use {CommandSummary}.");
                continue;
            }

            if (!selected.HasValidArguments(words, out string syntaxMessage))
            {
                Console.WriteLine(syntaxMessage);
                continue;
            }

            // Phase 2: the Grue hazard, decided before the command's normal effect.
            bool interrupted = false;

            if (!HasLight(player))
            {
                bool safeRetreat = verb == GO && target == player.ReturnDirection;
                bool safeLampReactivation = verb == USE &&
                    UseCommand.TryParseArguments(target, out string itemName, out string? targetName) &&
                    targetName is null &&
                    player.FindItem(itemName) is Lamp carriedLamp &&
                    !carriedLamp.IsOn;

                if (!safeRetreat && !safeLampReactivation)
                {
                    Console.WriteLine(selected.DescribeInterruptedAttempt());
                    Console.WriteLine("A Grue devours you. You have been defeated.");
                    player.Defeat();
                    interrupted = true;
                }
            }

            // Phase 3: normal execution (polymorphic call through ICommand).
            if (!interrupted)
            {
                selected.Execute(player, target);
            }

            // Phase 4: terminal states, checked after every command.
            if (player.IsDefeated)
            {
                break;
            }

            if (player.Carries(dungeon.Treasure))
            {
                Console.WriteLine("You recovered the Treasure. Victory!");
                break;
            }
        }
    }

    public static string NormalizeInput(string? input)
    {
        return input?.Trim().ToUpperInvariant() ?? QUIT;
    }

    private static ICommand? FindCommand(string verb, IReadOnlyList<ICommand> commands)
    {
        foreach (ICommand candidate in commands)
        {
            if (candidate.Verb == verb)
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// A room is visible when normally lit, the player carries a switched-on Lamp, or a
    /// switched-on Lamp lies in the room. A Lamp in another room never counts.
    /// </summary>
    public static bool HasLight(Player player)
    {
        Room room = player.CurrentRoom;
        return room.IsLit ||
            player.Inventory.OfType<Lamp>().Any(lamp => lamp.IsOn) ||
            room.Items.OfType<Lamp>().Any(lamp => lamp.IsOn);
    }

    public static void ShowRoom(Player player)
    {
        if (!HasLight(player))
        {
            Console.WriteLine("It is dark. You cannot see the room or its contents.");
            return;
        }

        Room room = player.CurrentRoom;
        Console.WriteLine($"{room.Name}: {room.Description}");
        Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
        Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
        Console.WriteLine($"   {EAST}: {room.East?.Name ?? "(none)"}");
        Console.WriteLine($"   {WEST}: {room.West?.Name ?? "(none)"}");

        if (room.Items.Count == 0)
        {
            Console.WriteLine("  Items: (none)");
        }
        else
        {
            string itemList = string.Join(", ", room.Items.Select(item => item.Name));
            Console.WriteLine($"  Items: {itemList}");
        }

        foreach (string direction in Directions)
        {
            Door? door = room.GetDoor(direction);

            if (door is not null)
            {
                string state = door.IsOpen ? "open" : door.IsLocked ? "locked" : "closed";
                Console.WriteLine($"  {direction} door: {door.Name} ({state})");
            }
        }

        foreach (IInteractable interactable in room.Interactables)
        {
            Console.WriteLine($"  Mechanism: {interactable.Name} ({interactable.Status})");
        }

        foreach (Goblin goblin in room.Goblins)
        {
            Console.WriteLine($"  Creature: {goblin.Name}");
        }

        if (room.Chest is TreasureChest chest)
        {
            string state = chest.IsOpen ? "open" : chest.IsLocked ? "locked" : "closed";
            Console.WriteLine($"  Container: {chest.Name} ({state})");
        }
    }

    public static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Inventory: (empty)");
            return;
        }

        Console.WriteLine("Inventory:");

        foreach (Item item in player.Inventory)
        {
            Console.WriteLine($"  - {item.Name}: {item.Description}");
        }
    }

    private static void UseUtf8IfInteractive()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }
        catch (IOException)
        {
            // Some hosts have no console to configure; the game still works.
        }
    }
}
