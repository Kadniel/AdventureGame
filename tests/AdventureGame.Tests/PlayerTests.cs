namespace AdventureGame.Tests;

public class PlayerTests
{
    private static (Room A, Room B, Player Player) TwoRooms()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        a.Connect(Room.EAST, b);
        return (a, b, new Player(a));
    }

    [Fact]
    public void Constructor_RejectsNullStartingRoom()
    {
        Assert.Throws<ArgumentNullException>(() => new Player(null!));
    }

    [Fact]
    public void NewPlayer_IsHealthyWithEmptyInventoryAndNoReturnDirection()
    {
        (Room a, _, Player player) = TwoRooms();

        Assert.Same(a, player.CurrentRoom);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.False(player.IsDefeated);
        Assert.Empty(player.Inventory);
        Assert.Null(player.ReturnDirection);
    }

    [Fact]
    public void TryMove_SuccessChangesRoomAndRecordsReturnDirection()
    {
        (_, Room b, Player player) = TwoRooms();

        bool moved = player.TryMove(Room.EAST, out string message);

        Assert.True(moved);
        Assert.Same(b, player.CurrentRoom);
        Assert.Equal(Room.WEST, player.ReturnDirection);
        Assert.Equal("You move EAST to B.", message);
        Assert.True(player.HasVisited(b));
    }

    [Fact]
    public void TryMove_FailuresLeaveLocationAndReturnDirectionUnchanged()
    {
        (Room a, _, Player player) = TwoRooms();

        Assert.False(player.TryMove(Room.NORTH, out string noExit));
        Assert.Equal("There is no exit NORTH from A.", noExit);

        Assert.False(player.TryMove("UP", out string unknown));
        Assert.Equal("Unknown direction UP. Choose NORTH, SOUTH, EAST, or WEST.", unknown);

        Assert.Same(a, player.CurrentRoom);
        Assert.Null(player.ReturnDirection);
    }

    [Fact]
    public void TryMove_ClosedDoorBlocksUntilOpened()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        a.Connect(Room.EAST, b);
        Door door = new Door("Oak Door");
        a.AttachDoor(Room.EAST, door);
        Player player = new Player(a);

        Assert.False(player.TryMove(Room.EAST, out string blocked));
        Assert.Equal("The Oak Door is closed. You cannot pass.", blocked);
        Assert.Same(a, player.CurrentRoom);

        door.TryOpen(player, out _);

        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Same(b, player.CurrentRoom);
    }

    [Fact]
    public void TakeAndDrop_TransferTheSameItemReference()
    {
        (Room a, _, Player player) = TwoRooms();
        Item coin = new Item("Old Coin", "A coin.");
        a.PlaceItem(coin);

        Assert.True(player.TryTake("old coin", out string takeMessage));
        Assert.Equal("You take the Old Coin.", takeMessage);
        Assert.Empty(a.Items);
        Assert.Same(coin, player.Inventory[0]);

        Assert.True(player.TryDrop("OLD COIN", out string dropMessage));
        Assert.Equal("You drop the Old Coin.", dropMessage);
        Assert.Same(coin, a.Items[0]);
        Assert.Empty(player.Inventory);
    }

    [Fact]
    public void TakeAndDrop_RejectedRequestsChangeNothing()
    {
        (Room a, _, Player player) = TwoRooms();
        a.PlaceItem(new Item("Old Coin", "A coin."));

        Assert.False(player.TryTake("MICROPHONE", out string takeMessage));
        Assert.Equal("There is no MICROPHONE in A.", takeMessage);

        Assert.False(player.TryDrop("OLD COIN", out string dropMessage));
        Assert.Equal("You are not carrying OLD COIN.", dropMessage);

        Assert.Single(a.Items);
        Assert.Empty(player.Inventory);
    }

    [Fact]
    public void TryTake_ExplainsThatFixturesCannotBeCollected()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        a.Connect(Room.EAST, b);
        a.AttachDoor(Room.EAST, new Door("Oak Door"));
        Player player = new Player(a);

        Assert.False(player.TryTake("OAK DOOR", out string message));
        Assert.Equal("The OAK DOOR cannot be taken.", message);
    }

    [Fact]
    public void Carries_ComparesIdentityNotNames()
    {
        (Room a, _, Player player) = TwoRooms();
        Item carried = new Item("Iron Key", "Carried.");
        Item lookalike = new Item("Iron Key", "Lookalike.");
        a.PlaceItem(carried);
        player.TryTake("Iron Key", out _);

        Assert.True(player.Carries(carried));
        Assert.False(player.Carries(lookalike));
    }

    [Fact]
    public void GoblinAttacks_WoundThenDefeat()
    {
        (_, _, Player player) = TwoRooms();

        Assert.Equal(PlayerHealth.Wounded, player.ReceiveGoblinAttack());
        Assert.False(player.IsDefeated);
        Assert.Equal(PlayerHealth.Defeated, player.ReceiveGoblinAttack());
        Assert.True(player.IsDefeated);
    }

    [Fact]
    public void Defeat_GoesStraightToDefeatedFromHealthy()
    {
        (_, _, Player player) = TwoRooms();

        player.Defeat();

        Assert.Equal(PlayerHealth.Defeated, player.Health);
    }

    [Fact]
    public void TryRecoverWithPotion_RequiresCarriedPotionAndWoundedHealth()
    {
        (Room a, _, Player player) = TwoRooms();
        Potion potion = new Potion("Potion", "Medicine.");
        a.PlaceItem(potion);

        Assert.False(player.TryRecoverWithPotion(potion, out string notCarried));
        Assert.Equal("You must carry the Potion to use it.", notCarried);

        player.TryTake("Potion", out _);

        Assert.False(player.TryRecoverWithPotion(potion, out string notNeeded));
        Assert.Equal("You are already Healthy. The Potion is not needed.", notNeeded);
        Assert.True(player.Carries(potion));

        player.ReceiveGoblinAttack();

        Assert.True(player.TryRecoverWithPotion(potion, out string recovered));
        Assert.Equal("You drink the Potion and recover. You are Healthy.", recovered);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.False(player.Carries(potion));
    }

    [Fact]
    public void HasVisited_IsFalseForRoomsNeverEntered()
    {
        (Room a, Room b, Player player) = TwoRooms();

        Assert.True(player.HasVisited(a));
        Assert.False(player.HasVisited(b));
    }
}
