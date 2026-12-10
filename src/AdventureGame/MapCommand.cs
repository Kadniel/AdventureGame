namespace AdventureGame;

/// <summary>
/// Bonus feature: MAP draws the part of the dungeon the player has already visited.
/// MAP is an in-world action, so in unlit darkness the Grue interrupts it like any other.
/// </summary>
public class MapCommand : CommandBase
{
    public override string Verb => ICommand.MAP;
    protected override string UsageMessage => $"{Verb} takes no arguments.";
    protected override int MinimumArguments => 0;
    protected override int? MaximumArguments => 0;

    public override void Execute(Player player, string target)
    {
        Console.WriteLine(DungeonMap.Render(player));
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You fumble for your map in the dark. Something in the dark fumbles back.";
    }
}
