namespace AdventureGame;

/// <summary>
/// The designer-built baseline world. Every physical object is constructed once and placed in
/// exactly one location (AGB-RULE-001).
///
///                [Cellar] -- [Archive]            (Archive is normally dark)
///                                |
///   [Entrance] =D= [Gallery] ===D=== [Storage]    (D = Wooden Door / Iron Door)
///                                        |  (Lever-enabled passage)
///                                    [Workshop] -- [Inner Hall]
///                                      (Goblin guards EAST)
/// </summary>
public class Dungeon
{
    public Room Entrance { get; }
    public Room Gallery { get; }
    public Room Archive { get; }
    public Room Cellar { get; }
    public Room Storage { get; }
    public Room Workshop { get; }
    public Room InnerHall { get; }

    public Item OldCoin { get; }
    public Item CopperRing { get; }
    public Item BrassToken { get; }
    public Item IronKey { get; }
    public Item ChestKey { get; }
    public Item Treasure { get; }
    public Lamp MainLamp { get; }
    public Lamp SpareLamp { get; }
    public Weapon Blade { get; }
    public Potion HealingPotion { get; }

    public Door WoodenDoor { get; }
    public Door IronDoor { get; }
    public Lever PassageLever { get; }
    public Goblin Guard { get; }
    public TreasureChest Chest { get; }

    public Dungeon()
    {
        Entrance = new Room("Entrance", "A dry stone chamber with daylight spilling through the doorway.");
        Gallery = new Room("Gallery", "A long gallery lined with faded banners.");
        Archive = new Room("Archive", "An archive whose shelves hold dust-covered chronicles.", false);
        Cellar = new Room("Cellar", "A damp cellar that smells of old earth. Nothing stirs here.");
        Storage = new Room("Storage", "A small storeroom with stacked wooden crates.");
        Workshop = new Room("Workshop", "A quiet workshop lined with tools and benches.");
        InnerHall = new Room("Inner Hall", "A quiet hall behind the workshop.");

        // Storage NORTH <-> Workshop SOUTH is NOT connected here: the Lever creates it during play.
        Entrance.Connect(Room.EAST, Gallery);
        Gallery.Connect(Room.NORTH, Archive);
        Gallery.Connect(Room.EAST, Storage);
        Archive.Connect(Room.WEST, Cellar);
        Workshop.Connect(Room.EAST, InnerHall);

        OldCoin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
        CopperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
        BrassToken = new Item("Brass Token", "A square brass token etched with a small tower.");
        MainLamp = new Lamp("Lamp", "A sturdy oil lamp with a metal switch.");
        SpareLamp = new Lamp("Spare Lamp", "A dented tin lamp that still works.");
        IronKey = new Item("Iron Key", "A cold iron key with a square bow.");
        Blade = new Weapon("Weapon", "A balanced sword suited to fighting a Goblin.");
        HealingPotion = new Potion("Potion", "A small vial of restorative medicine.");
        ChestKey = new Item("Chest Key", "A small brass key with a carved handle.");
        Treasure = new Item("Treasure", "An ornate golden relic worth the journey.");

        Gallery.PlaceItem(OldCoin);
        Gallery.PlaceItem(CopperRing);
        Gallery.PlaceItem(MainLamp);
        Gallery.PlaceItem(SpareLamp);
        Archive.PlaceItem(BrassToken);
        Archive.PlaceItem(IronKey);
        Storage.PlaceItem(Blade);
        Workshop.PlaceItem(HealingPotion);
        InnerHall.PlaceItem(ChestKey);

        // One unlocked-but-closed door and one locked door; each Door is shared by both rooms.
        WoodenDoor = new Door("Wooden Door");
        IronDoor = new Door("Iron Door", IronKey);
        Entrance.AttachDoor(Room.EAST, WoodenDoor);
        Gallery.AttachDoor(Room.EAST, IronDoor);

        PassageLever = new Lever("Lever", Storage, Workshop, Room.NORTH);
        Storage.PlaceInteractable(PassageLever);

        Guard = new Goblin("Goblin", Room.EAST);
        Workshop.PlaceGoblin(Guard);

        // The Treasure is held by the Chest and is NOT placed in the room.
        Chest = new TreasureChest("Treasure Chest", ChestKey, Treasure);
        InnerHall.PlaceChest(Chest);
    }
}
