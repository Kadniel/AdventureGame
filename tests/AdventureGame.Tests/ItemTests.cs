namespace AdventureGame.Tests;

public class ItemTests
{
    [Fact]
    public void Item_RejectsBlankNames()
    {
        Assert.Throws<ArgumentException>(() => new Item("  ", "Blank."));
    }

    [Fact]
    public void OrdinaryItem_CannotBeUsed()
    {
        Item coin = new Item("Old Coin", "A coin.");
        Player player = new Player(new Room("A", "Room A."));

        bool used = coin.TryUse(player, null, out string message);

        Assert.False(used);
        Assert.Equal("You cannot use the Old Coin.", message);
    }

    [Fact]
    public void Lamp_StartsOffAndKeepsItsSwitchStateWhenTakenAndDropped()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);
        Assert.False(d.MainLamp.IsOn);

        player.TryTake("Lamp", out _);
        d.MainLamp.TryUse(player, null, out _);
        player.TryDrop("Lamp", out _);
        Assert.True(d.MainLamp.IsOn);

        player.TryTake("Lamp", out _);
        Assert.True(d.MainLamp.IsOn);
    }

    [Fact]
    public void Lamp_TogglesWithoutDarknessMessageInALitRoom()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);
        player.TryTake("Lamp", out _);

        d.MainLamp.TryUse(player, null, out string on);
        d.MainLamp.TryUse(player, null, out string off);

        Assert.Equal("The Lamp is now on.", on);
        Assert.Equal("The Lamp is now off.", off);
    }

    [Fact]
    public void Lamp_TurningOffTheOnlyLightInADarkRoomReportsDarkness()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);
        player.TryTake("Lamp", out _);
        d.MainLamp.TryUse(player, null, out _);
        player.TryMove(Room.NORTH, out _);

        d.MainLamp.TryUse(player, null, out string off);

        Assert.Contains("The Lamp is now off.", off);
        Assert.Contains("The room falls dark.", off);
        Assert.False(Program.HasLight(player));
    }

    [Fact]
    public void Lamp_RejectsAnExplicitTargetWithoutChangingState()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);
        player.TryTake("Lamp", out _);

        bool used = d.MainLamp.TryUse(player, "GOBLIN", out string message);

        Assert.False(used);
        Assert.Equal("The Lamp does not accept a target.", message);
        Assert.False(d.MainLamp.IsOn);
    }

    [Fact]
    public void Potion_IsNotConsumedWhileHealthy()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Workshop);
        player.TryTake("Potion", out _);

        bool used = d.HealingPotion.TryUse(player, null, out string message);

        Assert.False(used);
        Assert.Equal("You are already Healthy. The Potion is not needed.", message);
        Assert.True(player.Carries(d.HealingPotion));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }

    [Fact]
    public void Potion_HealsWoundedPlayerAndIsConsumed()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Workshop);
        player.TryTake("Potion", out _);
        player.ReceiveGoblinAttack();

        bool used = d.HealingPotion.TryUse(player, null, out string message);

        Assert.True(used);
        Assert.Equal("You drink the Potion and recover. You are Healthy.", message);
        Assert.False(player.Carries(d.HealingPotion));
        Assert.Null(d.Workshop.FindItem("Potion"));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }

    [Fact]
    public void Potion_RejectsAnExplicitTargetWithoutChangingState()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Workshop);
        player.TryTake("Potion", out _);
        player.ReceiveGoblinAttack();

        bool used = d.HealingPotion.TryUse(player, "GOBLIN", out string message);

        Assert.False(used);
        Assert.Equal("The Potion does not accept a target.", message);
        Assert.True(player.Carries(d.HealingPotion));
        Assert.Equal(PlayerHealth.Wounded, player.Health);
    }

    [Fact]
    public void Potion_CannotHealWhenItIsNotCarried()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Workshop);
        player.ReceiveGoblinAttack();

        bool used = d.HealingPotion.TryUse(player, null, out string message);

        Assert.False(used);
        Assert.Equal("You must carry the Potion to use it.", message);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.NotNull(d.Workshop.FindItem("Potion"));
    }

    private static Player PlayerWithWeaponInWorkshop(Dungeon d)
    {
        Player player = new Player(d.Storage);
        player.TryTake("Weapon", out _);
        d.PassageLever.TryActivate(out _);
        player.TryMove(Room.NORTH, out _);
        return player;
    }

    [Fact]
    public void Weapon_DefeatsAndRemovesTheNamedGoblinAndOpensTheGuardedExit()
    {
        Dungeon d = new Dungeon();
        Player player = PlayerWithWeaponInWorkshop(d);

        bool used = d.Blade.TryUse(player, "goblin", out string message);

        Assert.True(used);
        Assert.Equal("You strike the Goblin with the Weapon. The Goblin is defeated.", message);
        Assert.Empty(d.Workshop.Goblins);
        Assert.True(player.Carries(d.Blade));
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Same(d.InnerHall, player.CurrentRoom);
    }

    [Fact]
    public void Weapon_WithoutTargetOrWithUnknownTargetChangesNothing()
    {
        Dungeon d = new Dungeon();
        Player player = PlayerWithWeaponInWorkshop(d);

        Assert.False(d.Blade.TryUse(player, null, out string missing));
        Assert.Equal("Specify a Goblin: USE WEAPON ON <goblin name>.", missing);

        Assert.False(d.Blade.TryUse(player, "ORC", out string unknown));
        Assert.Equal("There is no matching Goblin here. Nothing happens.", unknown);

        Assert.Single(d.Workshop.Goblins);
    }

    [Fact]
    public void Weapon_UsedInARoomWithoutGoblinReportsNothingHappens()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Storage);
        player.TryTake("Weapon", out _);

        bool used = d.Blade.TryUse(player, "GOBLIN", out string message);

        Assert.False(used);
        Assert.Equal("There is no matching Goblin here. Nothing happens.", message);
        Assert.Single(d.Workshop.Goblins);
    }

    [Fact]
    public void TryUse_IsPolymorphicThroughTheItemBaseType()
    {
        Dungeon d = new Dungeon();
        Player player = new Player(d.Gallery);
        player.TryTake("Lamp", out _);
        player.TryTake("Old Coin", out _);

        Item lamp = d.MainLamp;
        Item coin = d.OldCoin;

        Assert.True(lamp.TryUse(player, null, out string lampMessage));
        Assert.False(coin.TryUse(player, null, out string coinMessage));
        Assert.NotEqual(lampMessage, coinMessage);
    }
}
