namespace AdventureGame;

/// <summary>
/// USE &lt;item&gt; [ON &lt;target&gt;]. The command selects the carried item and reports the result;
/// the item's own virtual <see cref="Item.TryUse"/> decides what happens.
/// </summary>
public class UseCommand : CommandBase
{
    public override string Verb => ICommand.USE;
    protected override string UsageMessage => "Use USE <object> [ON <target>].";

    /// <summary>Splits "ITEM NAME [ON TARGET NAME]". The standalone word ON is a reserved separator.</summary>
    public static bool TryParseArguments(string arguments, out string itemName, out string? targetName)
    {
        string[] words = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int separator = Array.FindIndex(words, word => word.Equals("ON", StringComparison.OrdinalIgnoreCase));

        itemName = string.Empty;
        targetName = null;

        if (words.Length == 0)
        {
            return false;
        }

        if (separator == -1)
        {
            itemName = string.Join(" ", words);
            return true;
        }

        if (separator == 0 || separator == words.Length - 1 ||
            Array.FindIndex(words, separator + 1, word => word.Equals("ON", StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            return false;
        }

        itemName = string.Join(" ", words, 0, separator);
        targetName = string.Join(" ", words, separator + 1, words.Length - separator - 1);
        return true;
    }

    public override bool HasValidArguments(string[] words, out string message)
    {
        bool valid = TryParseArguments(string.Join(" ", words, 1, words.Length - 1), out _, out _);
        message = valid ? string.Empty : UsageMessage;
        return valid;
    }

    public override void Execute(Player player, string target)
    {
        if (!TryParseArguments(target, out string itemName, out string? targetName))
        {
            Console.WriteLine(UsageMessage);
            return;
        }

        Item? selectedItem = player.FindItem(itemName);

        if (selectedItem is null)
        {
            Console.WriteLine($"You are not carrying {itemName}.");
            return;
        }

        // Polymorphism: Lamp, Potion, Weapon and plain Items each supply their own TryUse.
        selectedItem.TryUse(player, targetName, out string message);
        Console.WriteLine(message);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "A heavy movement in the darkness interrupts your thoughts.";
    }
}
