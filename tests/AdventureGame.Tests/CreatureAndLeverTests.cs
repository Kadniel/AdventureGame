namespace AdventureGame.Tests;

public class CreatureAndLeverTests
{
    private static Player PlayerInWorkshop(Dungeon d)
    {
        Player player = new Player(d.Storage);
        d.PassageLever.TryActivate(out _);
        player.TryMove(Room.NORTH, out _);
        return player;
    }

    [Fact]
    public void Goblin_FirstGuardedAttemptWoundsAndSecondDefeatsWithoutMovement()
    {
        Dungeon d = new Dungeon();
        Player player = PlayerInWorkshop(d);
        string? returnDirection = player.ReturnDirection;

        bool firstMoved = player.TryMove(Room.EAST, out string first, out bool firstFatal);

        Assert.False(firstMoved);
        Assert.False(firstFatal);
        Assert.Equal("The Goblin blocks your path and strikes you. You are Wounded.", first);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.Same(d.Workshop, player.CurrentRoom);
        Assert.Equal(returnDirection, player.ReturnDirection);

        bool secondMoved = player.TryMove(Room.EAST, out string second, out bool secondFatal);

        Assert.False(secondMoved);
        Assert.True(secondFatal);
        Assert.Equal("The Goblin attacks again. You have been defeated.", second);
        Assert.True(player.IsDefeated);
        Assert.Same(d.Workshop, player.CurrentRoom);
    }

    [Fact]
    public void Goblin_GuardsOnlyItsOwnExit()
    {
        Dungeon d = new Dungeon();
        Player player = PlayerInWorkshop(d);

        bool moved = player.TryMove(Room.SOUTH, out _);

        Assert.True(moved);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.Same(d.Storage, player.CurrentRoom);
    }

    [Fact]
    public void Goblin_EnteringAndLookingAroundDoesNotAttack()
    {
        Dungeon d = new Dungeon();
        Player player = PlayerInWorkshop(d);

        Assert.Same(d.Workshop, player.CurrentRoom);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.Single(d.Workshop.Goblins);
    }

    [Fact]
    public void Goblin_NotRegisteredInTheRoomCannotAttack()
    {
        Dungeon d = new Dungeon();
        Player player = PlayerInWorkshop(d);
        Goblin stray = new Goblin("Stray", Room.EAST);

        bool blocked = stray.TryBlockPassage(player, Room.EAST, out string message);

        Assert.False(blocked);
        Assert.Equal(string.Empty, message);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }

    [Fact]
    public void Goblin_RejectsUnsupportedGuardedDirection()
    {
        Assert.Throws<ArgumentException>(() => new Goblin("Goblin", "UP"));
    }

    [Fact]
    public void Lever_PassageDoesNotExistUntilActivated()
    {
        Dungeon d = new Dungeon();

        Assert.Null(d.Storage.GetNeighbor(Room.NORTH));
        Assert.Null(d.Workshop.GetNeighbor(Room.SOUTH));
        Assert.False(d.PassageLever.IsActivated);
        Assert.Equal("inactive", d.PassageLever.Status);

        Player player = new Player(d.Storage);
        Assert.False(player.TryMove(Room.NORTH, out string message));
        Assert.Equal("There is no exit NORTH from Storage.", message);
    }

    [Fact]
    public void Lever_ActivationCreatesBothLinksOnceAndPersists()
    {
        Dungeon d = new Dungeon();

        Assert.True(d.PassageLever.TryInteract(out string message));
        Assert.Equal("You pull the Lever. A new passage opens to the NORTH.", message);
        Assert.Same(d.Workshop, d.Storage.GetNeighbor(Room.NORTH));
        Assert.Same(d.Storage, d.Workshop.GetNeighbor(Room.SOUTH));
        Assert.True(d.PassageLever.IsActivated);
        Assert.Equal("activated", d.PassageLever.Status);

        Assert.False(d.PassageLever.TryInteract(out string again));
        Assert.Equal("The Lever has already opened the passage.", again);
        Assert.Same(d.Workshop, d.Storage.GetNeighbor(Room.NORTH));
    }

    [Fact]
    public void Lever_IsNotCollectible()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Storage);

        Assert.DoesNotContain(d.Storage.Items, item => item.Name == "Lever");
        Assert.False(player.TryTake("LEVER", out string message));
        Assert.Equal("The LEVER cannot be taken.", message);
        Assert.Empty(player.Inventory);
    }

    [Fact]
    public void Lever_RejectsInvalidConfiguration()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");

        Assert.Throws<ArgumentNullException>(() => new Lever("Lever", null!, b, Room.NORTH));
        Assert.Throws<ArgumentException>(() => new Lever("Lever", a, b, "UP"));
        Assert.Throws<InvalidOperationException>(() => new Lever("Lever", a, a, Room.NORTH));
    }
}
