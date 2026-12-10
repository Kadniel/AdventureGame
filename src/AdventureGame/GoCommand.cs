namespace AdventureGame;

public class GoCommand : CommandBase
{
    public override string Verb => ICommand.GO;
    protected override string UsageMessage => $"Use {Verb} followed by one direction.";
    protected override int MinimumArguments => 1;
    protected override int? MaximumArguments => 1;

    public override void Execute(Player player, string target)
    {
        bool moved = player.TryMove(target, out string message, out bool fatalEncounter);
        Console.WriteLine(message);

        if (moved)
        {
            Program.ShowRoom(player);
        }
        else if (!fatalEncounter)
        {
            Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
        }
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You rush blindly ahead and stumble upon an angry woken-up beast.";
    }
}
