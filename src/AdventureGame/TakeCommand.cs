namespace AdventureGame;

public class TakeCommand : CommandBase
{
    public override string Verb => ICommand.TAKE;
    protected override string UsageMessage => $"Use {Verb} followed by an item name.";

    public override void Execute(Player player, string target)
    {
        player.TryTake(target, out string message);
        Console.WriteLine(message);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You reach into the blackness. Something reaches back.";
    }
}
