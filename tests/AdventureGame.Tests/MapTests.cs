namespace AdventureGame.Tests;

public class MapTests
{
    [Fact]
    public void Map_AtStartShowsOnlyTheEntranceAsTheCurrentRoom()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Entrance);

        string map = DungeonMap.Render(player);

        Assert.Contains("<Entrance>", map);
        Assert.DoesNotContain("Gallery", map);
        Assert.DoesNotContain("Archive", map);
        Assert.Contains("Legend:", map);
    }

    [Fact]
    public void Map_ShowsVisitedRoomsAndTheOpenDoorBetweenThem()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Entrance);
        d.WoodenDoor.TryOpen(player, out _);
        player.TryMove(Room.EAST, out _);

        string map = DungeonMap.Render(player);

        Assert.Contains("[Entrance]", map);
        Assert.Contains("<Gallery>", map);
        Assert.Contains("-+-", map);
        Assert.DoesNotContain("Storage", map);
        Assert.DoesNotContain("Archive", map);
    }

    [Fact]
    public void Map_DrawsVerticalPassagesAndPlacesNorthAboveSouth()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);
        player.TryMove(Room.NORTH, out _);

        string map = DungeonMap.Render(player);

        string[] lines = map.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        int archiveLine = Array.FindIndex(lines, line => line.Contains("<Archive>"));
        int galleryLine = Array.FindIndex(lines, line => line.Contains("[Gallery]"));

        Assert.True(archiveLine >= 0);
        Assert.True(galleryLine > archiveLine);
        Assert.Contains("|", lines[archiveLine + 1]);
    }

    [Fact]
    public void Map_DoesNotDrawUnvisitedNeighborsOrTheirDoors()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);

        string map = DungeonMap.Render(player);

        // The legend always explains the symbols, so only the drawing itself is checked.
        string drawing = string.Join(
            "\n",
            map.Split('\n').Where(line => !line.Contains("closed door")));

        Assert.DoesNotContain("-#-", drawing);
        Assert.DoesNotContain("Storage", map);
    }

    [Fact]
    public void Map_IncludesLeverPassageOnceBothRoomsAreVisited()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Storage);
        d.PassageLever.TryActivate(out _);
        player.TryMove(Room.NORTH, out _);

        string map = DungeonMap.Render(player);

        Assert.Contains("<Workshop>", map);
        Assert.Contains("[Storage]", map);
        Assert.DoesNotContain("Inner Hall", map);
    }

    [Fact]
    public void MapCommand_PrintsTheMapThroughTheGameLoop()
    {
        string output = GameRunner.Play("MAP", "QUIT");

        Assert.Contains("Dungeon map (visited rooms):", output);
        Assert.Contains("<Entrance>", output);
    }

    [Fact]
    public void MapCommand_IsInterruptedByTheGrueInUnlitDarkness()
    {
        string[] script = GameRunner.Script(GameRunner.ToGallery, new[] { "GO NORTH", "MAP", "QUIT" });

        string output = GameRunner.Play(script);

        Assert.Contains("A Grue devours you. You have been defeated.", output);
        Assert.DoesNotContain("Dungeon map", output);
    }
}
