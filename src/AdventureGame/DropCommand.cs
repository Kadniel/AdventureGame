namespace AdventureGame;

public class DropCommand : CommandBase
{
    public override string Verb => ICommand.DROP;
    protected override string UsageMessage => $"Use {Verb} followed by an item name.";

    public override void Execute(Player player, string target)
    {
        player.TryDrop(target, out string message);
        Console.WriteLine(message);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You drop one of your belongings. The sound it makes echoes and serves as a beacon for the thing that lurks in the darkness.";
    }
}
