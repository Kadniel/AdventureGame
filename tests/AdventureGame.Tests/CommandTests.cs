namespace AdventureGame.Tests;

public class CommandTests
{
    private static ICommand[] AllCommands() => new ICommand[]
    {
        new GoCommand(), new LookCommand(), new TakeCommand(), new DropCommand(),
        new InventoryCommand(), new UseCommand(), new OpenCommand(),
        new InteractCommand(), new MapCommand()
    };

    private static bool Valid(ICommand command, string line)
    {
        return command.HasValidArguments(line.Split(' ', StringSplitOptions.RemoveEmptyEntries), out _);
    }

    [Fact]
    public void CommandBase_IsAbstractAndEveryCommandInheritsFromIt()
    {
        Assert.True(typeof(CommandBase).IsAbstract);
        Assert.All(AllCommands(), command => Assert.IsAssignableFrom<CommandBase>(command));
    }

    [Fact]
    public void Verbs_AreUniqueAndUppercase()
    {
        string[] verbs = AllCommands().Select(command => command.Verb).ToArray();

        Assert.Equal(verbs.Length, verbs.Distinct().Count());
        Assert.All(verbs, verb => Assert.Equal(verb.ToUpperInvariant(), verb));
    }

    [Fact]
    public void EveryCommand_HasItsOwnInterruptedAttemptNarration()
    {
        string[] narrations = AllCommands().Select(command => command.DescribeInterruptedAttempt()).ToArray();

        Assert.Equal(narrations.Length, narrations.Distinct().Count());
        Assert.All(narrations, text => Assert.False(string.IsNullOrWhiteSpace(text)));
    }

    [Fact]
    public void GoCommand_RequiresExactlyOneDirectionWord()
    {
        ICommand go = new GoCommand();

        Assert.True(Valid(go, "GO NORTH"));
        Assert.True(Valid(go, "GO UP"));
        Assert.False(go.HasValidArguments(new[] { "GO" }, out string message));
        Assert.Equal("Use GO followed by one direction.", message);
        Assert.False(Valid(go, "GO NORTH NOW"));
    }

    [Fact]
    public void NoArgumentCommands_RejectExtraWords()
    {
        foreach (ICommand command in new ICommand[] { new LookCommand(), new InventoryCommand(), new MapCommand() })
        {
            Assert.True(Valid(command, command.Verb));
            Assert.False(Valid(command, command.Verb + " EXTRA"));
        }
    }

    [Fact]
    public void NameCommands_RequireANameButAcceptMultipleWords()
    {
        foreach (ICommand command in new ICommand[] { new TakeCommand(), new DropCommand(), new OpenCommand(), new InteractCommand() })
        {
            Assert.False(Valid(command, command.Verb));
            Assert.True(Valid(command, command.Verb + " OLD COIN"));
            Assert.True(Valid(command, command.Verb + " MICROPHONE"));
        }
    }

    [Theory]
    [InlineData("LAMP", true, "LAMP", null)]
    [InlineData("OLD COIN", true, "OLD COIN", null)]
    [InlineData("WEAPON ON GOBLIN", true, "WEAPON", "GOBLIN")]
    [InlineData("weapon on big goblin", true, "weapon", "big goblin")]
    [InlineData("POTION", true, "POTION", null)]
    [InlineData("", false, null, null)]
    [InlineData("ON GOBLIN", false, null, null)]
    [InlineData("WEAPON ON", false, null, null)]
    [InlineData("WEAPON ON GOBLIN ON ORC", false, null, null)]
    public void UseCommand_ParsesItemAndOptionalTarget(string arguments, bool expected, string? item, string? target)
    {
        bool parsed = UseCommand.TryParseArguments(arguments, out string itemName, out string? targetName);

        Assert.Equal(expected, parsed);

        if (expected)
        {
            Assert.Equal(item, itemName);
            Assert.Equal(target, targetName);
        }
    }

    [Fact]
    public void UseCommand_DoesNotTreatLettersOnInsideWordsAsTheSeparator()
    {
        Assert.True(UseCommand.TryParseArguments("POTION", out string itemName, out string? targetName));
        Assert.Equal("POTION", itemName);
        Assert.Null(targetName);
    }

    [Fact]
    public void UseCommand_RejectsMalformedStructureWithItsUsageMessage()
    {
        ICommand use = new UseCommand();

        Assert.False(use.HasValidArguments(new[] { "USE" }, out string missing));
        Assert.Equal("Use USE <object> [ON <target>].", missing);
        Assert.False(Valid(use, "USE ON GOBLIN"));
        Assert.False(Valid(use, "USE WEAPON ON"));
        Assert.False(Valid(use, "USE WEAPON ON GOBLIN ON ORC"));
        Assert.True(Valid(use, "USE WEAPON ON GOBLIN"));
    }

    [Fact]
    public void Execute_IsDispatchedPolymorphicallyThroughTheInterface()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Entrance);
        TextWriter original = Console.Out;
        StringWriter captured = new StringWriter();

        try
        {
            Console.SetOut(captured);
            ICommand look = new LookCommand();
            ICommand inventory = new InventoryCommand();
            look.Execute(player, "");
            inventory.Execute(player, "");
        }
        finally
        {
            Console.SetOut(original);
        }

        string output = captured.ToString();
        Assert.Contains("Entrance: A dry stone chamber", output);
        Assert.Contains("Inventory: (empty)", output);
    }
}
