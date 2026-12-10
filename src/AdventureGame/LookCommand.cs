namespace AdventureGame;

public class LookCommand : CommandBase
{
    public override string Verb => ICommand.LOOK;
    protected override string UsageMessage => $"{Verb} takes no arguments.";
    protected override int MinimumArguments => 0;
    protected override int? MaximumArguments => 0;

    public override void Execute(Player player, string target)
    {
        Program.ShowRoom(player);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "As you look into the darkness, the darkness stares back at you.";
    }
}
