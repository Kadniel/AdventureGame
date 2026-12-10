namespace AdventureGame;

public class OpenCommand : CommandBase
{
    public override string Verb => ICommand.OPEN;
    protected override string UsageMessage => $"Use {Verb} followed by an object name.";

    public override void Execute(Player player, string target)
    {
        IOpenable? openable = player.CurrentRoom.FindOpenable(target);

        if (openable is null)
        {
            Console.WriteLine(player.CurrentRoom.HasFixture(target)
                ? $"The {target} cannot be opened."
                : $"There is no {target} to open in {player.CurrentRoom.Name}.");
            return;
        }

        // Polymorphism: a Door and a TreasureChest respond to OPEN differently.
        openable.TryOpen(player, out string message);
        Console.WriteLine(message);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You reach for something in the darkness. Something reaches you first.";
    }
}
