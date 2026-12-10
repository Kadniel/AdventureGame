namespace AdventureGame.Tests;

/// <summary>Drives the real Program.Main with scripted console input and captures its output.</summary>
internal static class GameRunner
{
    public static string Play(params string[] commands)
    {
        TextReader originalIn = Console.In;
        TextWriter originalOut = Console.Out;
        StringWriter captured = new StringWriter();

        try
        {
            Console.SetIn(new StringReader(string.Join(Environment.NewLine, commands)));
            Console.SetOut(captured);
            Program.Main();
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }

        return captured.ToString();
    }

    public static string[] Script(params IEnumerable<string>[] parts)
    {
        return parts.SelectMany(part => part).ToArray();
    }

    public static readonly string[] ToGallery = { "OPEN WOODEN DOOR", "GO EAST" };
    public static readonly string[] ToLitArchive = { "TAKE LAMP", "USE LAMP", "GO NORTH" };
    public static readonly string[] ToStorage =
    {
        "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY", "GO SOUTH", "OPEN IRON DOOR", "GO EAST"
    };
    public static readonly string[] ToWorkshop = { "INTERACT LEVER", "GO NORTH" };

    public static void AssertInOrder(string text, params string[] fragments)
    {
        int position = 0;

        foreach (string fragment in fragments)
        {
            int found = text.IndexOf(fragment, position, StringComparison.Ordinal);
            Assert.True(found >= 0,
                $"Expected \"{fragment}\" after position {position} in output:{Environment.NewLine}{text}");
            position = found + fragment.Length;
        }
    }

    public static int Count(string text, string fragment)
    {
        int count = 0;
        int index = 0;

        while ((index = text.IndexOf(fragment, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += fragment.Length;
        }

        return count;
    }
}
