namespace AdventureGame.Tests;

public class DoorAndChestTests
{
    private static (Room Room, Item Key, Door Door, Player Player) LockedDoorSetup()
    {
        Room room = new Room("A", "Room A.");
        Item key = new Item("Iron Key", "The real key.");
        Door door = new Door("Iron Door", key);
        room.PlaceItem(key);
        return (room, key, door, new Player(room));
    }

    [Fact]
    public void LockedDoor_RemainsLockedAndClosedWithoutTheKey()
    {
        (_, _, Door door, Player player) = LockedDoorSetup();

        bool opened = door.TryOpen(player, out string message);

        Assert.False(opened);
        Assert.Equal("The Iron Door is locked. You need its key.", message);
        Assert.True(door.IsLocked);
        Assert.False(door.IsOpen);
    }

    [Fact]
    public void LockedDoor_IgnoresAnIncompatibleKeyWithTheSameName()
    {
        Room room = new Room("A", "Room A.");
        Door door = new Door("Iron Door", new Item("Iron Key", "The real key, never placed."));
        Item lookalike = new Item("Iron Key", "A lookalike.");
        room.PlaceItem(lookalike);
        Player player = new Player(room);
        player.TryTake("Iron Key", out _);

        bool opened = door.TryOpen(player, out _);

        Assert.False(opened);
        Assert.True(door.IsLocked);
        Assert.False(door.IsOpen);
    }

    [Fact]
    public void LockedDoor_UnlocksAndOpensWithTheCompatibleKeyAndKeepsTheKey()
    {
        (_, Item key, Door door, Player player) = LockedDoorSetup();
        player.TryTake("Iron Key", out _);

        bool opened = door.TryOpen(player, out string message);

        Assert.True(opened);
        Assert.Equal("You unlock and open the Iron Door.", message);
        Assert.False(door.IsLocked);
        Assert.True(door.IsOpen);
        Assert.True(player.Carries(key));
    }

    [Fact]
    public void UnlockedClosedDoor_OpensWithoutAKey()
    {
        Door door = new Door("Wooden Door");
        Player player = new Player(new Room("A", "Room A."));

        Assert.False(door.IsLocked);
        Assert.False(door.IsOpen);
        Assert.True(door.TryOpen(player, out string message));
        Assert.Equal("You open the Wooden Door.", message);
        Assert.True(door.IsOpen);
    }

    [Fact]
    public void OpenDoor_ReportsAlreadyOpenWithoutChangingState()
    {
        Door door = new Door("Wooden Door");
        Player player = new Player(new Room("A", "Room A."));
        door.TryOpen(player, out _);

        bool again = door.TryOpen(player, out string message);

        Assert.False(again);
        Assert.Equal("The Wooden Door is already open.", message);
        Assert.True(door.IsOpen);
        Assert.False(door.IsLocked);
    }

    [Fact]
    public void Door_RejectsBlankName()
    {
        Assert.Throws<ArgumentException>(() => new Door(" "));
    }

    private static (Dungeon Dungeon, Player Player) PlayerInInnerHall()
    {
        Dungeon d = new Dungeon();
        return (d, new Player(d.InnerHall));
    }

    [Fact]
    public void Chest_StartsLockedClosedAndHoldsTheTreasureOutsideTheRoom()
    {
        (Dungeon d, _) = PlayerInInnerHall();

        Assert.True(d.Chest.IsLocked);
        Assert.False(d.Chest.IsOpen);
        Assert.Same(d.Treasure, d.Chest.ContainedTreasure);
        Assert.Null(d.InnerHall.FindItem("Treasure"));
    }

    [Fact]
    public void Chest_StaysLockedWithoutItsKeyAndTreasureStaysInaccessible()
    {
        (Dungeon d, Player player) = PlayerInInnerHall();

        Assert.False(d.Chest.TryOpen(player, out string message));
        Assert.Equal("The Treasure Chest is locked. You need its key.", message);
        Assert.True(d.Chest.IsLocked);
        Assert.False(player.TryTake("Treasure", out string takeMessage));
        Assert.Equal("There is no Treasure in Inner Hall.", takeMessage);
    }

    [Fact]
    public void Chest_IsNotOpenedByTheIronKey()
    {
        (Dungeon d, Player player) = PlayerInInnerHall();
        d.Archive.RemoveItem(d.IronKey);
        d.InnerHall.PlaceItem(d.IronKey);
        player.TryTake("Iron Key", out _);

        bool opened = d.Chest.TryOpen(player, out _);

        Assert.False(opened);
        Assert.True(d.Chest.IsLocked);
        Assert.False(d.Chest.IsOpen);
    }

    [Fact]
    public void Chest_OpensWithItsKeyReleasesTheSameTreasureOnceAndKeepsTheKey()
    {
        (Dungeon d, Player player) = PlayerInInnerHall();
        player.TryTake("Chest Key", out _);

        bool opened = d.Chest.TryOpen(player, out string message);

        Assert.True(opened);
        Assert.Equal("You unlock and open the Treasure Chest. The Treasure is now in Inner Hall.", message);
        Assert.False(d.Chest.IsLocked);
        Assert.True(d.Chest.IsOpen);
        Assert.Null(d.Chest.ContainedTreasure);
        Assert.Same(d.Treasure, d.InnerHall.FindItem("Treasure"));
        Assert.True(player.Carries(d.ChestKey));
        Assert.False(player.Carries(d.Treasure));

        Assert.False(d.Chest.TryOpen(player, out string again));
        Assert.Equal("The Treasure Chest is already open.", again);
        Assert.Equal(1, d.InnerHall.Items.Count(item => ReferenceEquals(item, d.Treasure)));
    }

    [Fact]
    public void Treasure_MovesFromChestToRoomToInventoryAsTheSameObject()
    {
        (Dungeon d, Player player) = PlayerInInnerHall();
        player.TryTake("Chest Key", out _);
        d.Chest.TryOpen(player, out _);

        Assert.True(player.TryTake("Treasure", out string message));

        Assert.Equal("You take the Treasure.", message);
        Assert.True(player.Carries(d.Treasure));
        Assert.Null(d.InnerHall.FindItem("Treasure"));
    }

    [Fact]
    public void FindOpenable_ReturnsDoorsAndChestsThroughOneInterface()
    {
        Dungeon d = new Dungeon();

        IOpenable? door = d.Gallery.FindOpenable("iron door");
        IOpenable? chest = d.InnerHall.FindOpenable("TREASURE CHEST");

        Assert.IsType<Door>(door);
        Assert.IsType<TreasureChest>(chest);
        Assert.Null(d.Gallery.FindOpenable("Treasure Chest"));
        Assert.Null(d.Storage.FindOpenable("Lever"));
    }
}
