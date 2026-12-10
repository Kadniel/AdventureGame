namespace AdventureGame.Tests;

public class DungeonTests
{
    private static Room[] AllRooms(Dungeon d) => new[]
    {
        d.Entrance, d.Gallery, d.Archive, d.Cellar, d.Storage, d.Workshop, d.InnerHall
    };

    [Fact]
    public void Dungeon_HasMultipleRoomsAndStartsInALitEntrance()
    {
        Dungeon d = new Dungeon();

        Assert.True(AllRooms(d).Length > 1);
        Assert.True(d.Entrance.IsLit);
        Assert.False(d.Archive.IsLit);
        Assert.Equal("Entrance", d.Entrance.Name);
    }

    [Fact]
    public void EveryRoomIsReachableFromTheEntranceOnceTheLeverIsPulled()
    {
        Dungeon d = new Dungeon();
        d.PassageLever.TryActivate(out _);

        HashSet<Room> seen = new HashSet<Room> { d.Entrance };
        Queue<Room> pending = new Queue<Room>();
        pending.Enqueue(d.Entrance);

        while (pending.Count > 0)
        {
            Room room = pending.Dequeue();

            foreach (string direction in Room.Directions)
            {
                Room? neighbor = room.GetNeighbor(direction);

                if (neighbor is not null && seen.Add(neighbor))
                {
                    pending.Enqueue(neighbor);
                }
            }
        }

        Assert.Equal(AllRooms(d).Length, seen.Count);
    }

    [Fact]
    public void BaselineHasOneLockedDoorAndOneUnlockedClosedDoor()
    {
        Dungeon d = new Dungeon();

        Assert.True(d.IronDoor.IsLocked);
        Assert.False(d.IronDoor.IsOpen);
        Assert.False(d.WoodenDoor.IsLocked);
        Assert.False(d.WoodenDoor.IsOpen);
    }

    [Fact]
    public void EveryItemIsInExactlyOneLocationAtStart()
    {
        Dungeon d = new Dungeon();
        List<Item> located = new List<Item>();

        foreach (Room room in AllRooms(d))
        {
            located.AddRange(room.Items);
        }

        located.Add(d.Chest.ContainedTreasure!);

        Assert.Equal(10, located.Count);

        for (int i = 0; i < located.Count; i++)
        {
            for (int j = i + 1; j < located.Count; j++)
            {
                Assert.False(ReferenceEquals(located[i], located[j]),
                    $"{located[i].Name} appears in two locations.");
            }
        }
    }

    [Fact]
    public void TreasureIsInsideTheChestNotInAnyRoom()
    {
        Dungeon d = new Dungeon();

        Assert.All(AllRooms(d), room => Assert.Null(room.FindItem("Treasure")));
        Assert.Same(d.Treasure, d.Chest.ContainedTreasure);
    }

    [Fact]
    public void GuardedExitExistsFromTheStartButTheLeverPassageDoesNot()
    {
        Dungeon d = new Dungeon();

        Assert.Same(d.InnerHall, d.Workshop.GetNeighbor(Room.EAST));
        Assert.Same(d.Guard, d.Workshop.FindGuard(Room.EAST));
        Assert.Null(d.Storage.GetNeighbor(Room.NORTH));
    }

    [Fact]
    public void ArchiveHasTwoExitsSoAnEntryRouteCanDifferFromAnotherAvailableExit()
    {
        Dungeon d = new Dungeon();

        Assert.NotNull(d.Archive.GetNeighbor(Room.SOUTH));
        Assert.NotNull(d.Archive.GetNeighbor(Room.WEST));
    }

    [Fact]
    public void EachDoorIsOneObjectSharedByBothSides()
    {
        Dungeon d = new Dungeon();

        Assert.Same(d.WoodenDoor, d.Entrance.GetDoor(Room.EAST));
        Assert.Same(d.WoodenDoor, d.Gallery.GetDoor(Room.WEST));
        Assert.Same(d.IronDoor, d.Gallery.GetDoor(Room.EAST));
        Assert.Same(d.IronDoor, d.Storage.GetDoor(Room.WEST));
    }

    [Fact]
    public void NormalizeInput_TrimsUppercasesAndMapsEndOfInputToQuit()
    {
        Assert.Equal("GO EAST", Program.NormalizeInput("  go East "));
        Assert.Equal("GO   EAST", Program.NormalizeInput("go   east"));   // inner spacing is handled by the word splitter
        Assert.Equal("QUIT", Program.NormalizeInput(null));
        Assert.Equal(string.Empty, Program.NormalizeInput("   "));
    }
}
