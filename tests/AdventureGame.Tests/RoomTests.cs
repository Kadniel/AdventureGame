namespace AdventureGame.Tests;

public class RoomTests
{
    [Fact]
    public void Connect_CreatesBothReciprocalLinks()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");

        a.Connect(Room.EAST, b);

        Assert.Same(b, a.East);
        Assert.Same(a, b.West);
        Assert.Null(a.North);
        Assert.Null(a.South);
        Assert.Null(a.West);
    }

    [Fact]
    public void Connect_RejectsAnOccupiedEndWithoutWritingAnything()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        Room c = new Room("C", "Room C.");
        a.Connect(Room.EAST, b);

        Assert.Throws<InvalidOperationException>(() => a.Connect(Room.EAST, c));

        Assert.Same(b, a.East);
        Assert.Null(c.West);
    }

    [Fact]
    public void Connect_RejectsSelfLinkUnsupportedDirectionAndNull()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");

        Assert.Throws<InvalidOperationException>(() => a.Connect(Room.EAST, a));
        Assert.Throws<ArgumentException>(() => a.Connect("UP", b));
        Assert.Throws<ArgumentNullException>(() => a.Connect(Room.EAST, null!));
    }

    [Fact]
    public void GetNeighbor_ReturnsNullForUnsupportedDirections()
    {
        Room a = new Room("A", "Room A.");
        Assert.Null(a.GetNeighbor("UP"));
        Assert.Null(a.GetNeighbor(Room.NORTH));
    }

    [Fact]
    public void RoomsAreLitByDefaultAndCanBeDark()
    {
        Assert.True(new Room("A", "Lit.").IsLit);
        Assert.False(new Room("B", "Dark.", false).IsLit);
    }

    [Fact]
    public void PlaceAndRemoveItem_MoveTheExactReference()
    {
        Room room = new Room("A", "Room A.");
        Item coin = new Item("Old Coin", "A coin.");

        room.PlaceItem(coin);
        Assert.Same(coin, room.FindItem("old coin"));

        room.RemoveItem(coin);
        Assert.Null(room.FindItem("Old Coin"));
        Assert.Empty(room.Items);
    }

    [Fact]
    public void PlaceItem_RejectsTheSameReferenceTwiceAndRemoveRejectsAbsentItems()
    {
        Room room = new Room("A", "Room A.");
        Item coin = new Item("Old Coin", "A coin.");
        room.PlaceItem(coin);

        Assert.Throws<InvalidOperationException>(() => room.PlaceItem(coin));
        Assert.Throws<InvalidOperationException>(() => room.RemoveItem(new Item("Old Coin", "Another coin.")));
        Assert.Throws<ArgumentNullException>(() => room.PlaceItem(null!));
    }

    [Fact]
    public void AttachDoor_GivesBothRoomsTheSameDoorObject()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        a.Connect(Room.EAST, b);
        Door door = new Door("Oak Door");

        a.AttachDoor(Room.EAST, door);

        Assert.Same(door, a.GetDoor(Room.EAST));
        Assert.Same(door, b.GetDoor(Room.WEST));
        Assert.Same(door, b.FindDoor("oak door"));
    }

    [Fact]
    public void AttachDoor_RequiresAnExistingPassageAndRejectsASecondDoor()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");

        Assert.Throws<InvalidOperationException>(() => a.AttachDoor(Room.EAST, new Door("Oak Door")));

        a.Connect(Room.EAST, b);
        a.AttachDoor(Room.EAST, new Door("Oak Door"));

        Assert.Throws<InvalidOperationException>(() => b.AttachDoor(Room.WEST, new Door("Pine Door")));
    }

    [Fact]
    public void PlaceGoblin_RequiresAnExistingExitAndOneGuardPerExit()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");

        Assert.Throws<InvalidOperationException>(() => a.PlaceGoblin(new Goblin("Goblin", Room.EAST)));

        a.Connect(Room.EAST, b);
        Goblin goblin = new Goblin("Goblin", Room.EAST);
        a.PlaceGoblin(goblin);

        Assert.Same(goblin, a.FindGuard(Room.EAST));
        Assert.Null(b.FindGuard(Room.WEST));
        Assert.Throws<InvalidOperationException>(() => a.PlaceGoblin(goblin));
        Assert.Throws<InvalidOperationException>(() => a.PlaceGoblin(new Goblin("Ogre", Room.EAST)));
    }

    [Fact]
    public void RemoveGoblin_RemovesOnlyAPresentGoblin()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        a.Connect(Room.EAST, b);
        Goblin goblin = new Goblin("Goblin", Room.EAST);
        a.PlaceGoblin(goblin);

        Assert.True(a.RemoveGoblin(goblin));
        Assert.False(a.RemoveGoblin(goblin));
        Assert.Null(a.FindGuard(Room.EAST));
    }

    [Fact]
    public void PlaceInteractable_RejectsDuplicateNamesIgnoringCase()
    {
        Room a = new Room("A", "Room A.");
        Room b = new Room("B", "Room B.");
        Room c = new Room("C", "Room C.");

        a.PlaceInteractable(new Lever("Lever", b, c, Room.NORTH));

        Assert.Throws<InvalidOperationException>(() =>
            a.PlaceInteractable(new Lever("LEVER", b, c, Room.SOUTH)));
    }

    [Fact]
    public void PlaceChest_AllowsOnlyOneChestPerRoom()
    {
        Room a = new Room("A", "Room A.");
        Item key = new Item("Key", "A key.");
        Item treasure = new Item("Treasure", "Shiny.");
        a.PlaceChest(new TreasureChest("Chest", key, treasure));

        Assert.Throws<InvalidOperationException>(() =>
            a.PlaceChest(new TreasureChest("Other Chest", key, treasure)));
    }

    [Fact]
    public void HasFixture_RecognizesNonCollectibleObjectsOnly()
    {
        Dungeon d = new Dungeon();

        Assert.True(d.Storage.HasFixture("lever"));
        Assert.True(d.Gallery.HasFixture("Iron Door"));
        Assert.True(d.Workshop.HasFixture("Goblin"));
        Assert.True(d.InnerHall.HasFixture("treasure chest"));
        Assert.False(d.InnerHall.HasFixture("Treasure"));
        Assert.False(d.Gallery.HasFixture("Lamp"));
    }
}
