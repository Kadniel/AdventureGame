namespace AdventureGame;

public class InventoryCommand : CommandBase
{
    public override string Verb => ICommand.INVENTORY;
    protected override string UsageMessage => $"{Verb} takes no arguments.";
    protected override int MinimumArguments => 0;
    protected override int? MaximumArguments => 0;

    public override void Execute(Player player, string target)
    {
        Program.ShowInventory(player);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You rummage through your belongings looking for something, but something else finds you first.";
    }
}
