namespace AdventureGame;

public class InteractCommand : CommandBase
{
    public override string Verb => ICommand.INTERACT;
    protected override string UsageMessage => $"Use {Verb} followed by an object name.";

    public override void Execute(Player player, string target)
    {
        IInteractable? interactable = player.CurrentRoom.FindInteractable(target);

        if (interactable is null)
        {
            Console.WriteLine(player.CurrentRoom.HasFixture(target)
                ? $"The {target} does not respond to {Verb}."
                : $"You cannot interact with {target} here.");
            return;
        }

        interactable.TryInteract(out string message);
        Console.WriteLine(message);
    }

    public override string DescribeInterruptedAttempt()
    {
        return "You reach toward something in the dark. A sudden movement interrupts you.";
    }
}
