namespace AdventureGame;

/// <summary>
/// Abstract base class for gameplay commands (Template Method). It implements the shared
/// argument-count check once; each concrete command supplies its verb, bounds, execution
/// and Grue narration.
/// </summary>
public abstract class CommandBase : ICommand
{
    public abstract string Verb { get; }
    protected abstract string UsageMessage { get; }
    protected virtual int MinimumArguments => 1;
    protected virtual int? MaximumArguments => null;

    /// <summary>Structure only: never asks whether a direction, item or object exists.</summary>
    public virtual bool HasValidArguments(string[] words, out string message)
    {
        int argumentCount = words.Length - 1;
        bool tooFew = argumentCount < MinimumArguments;
        bool tooMany = MaximumArguments is int maximum && argumentCount > maximum;

        if (tooFew || tooMany)
        {
            message = UsageMessage;
            return false;
        }

        message = string.Empty;
        return true;
    }

    public abstract void Execute(Player player, string target);
    public abstract string DescribeInterruptedAttempt();
}
