namespace AdventureGame.Tests;

/// <summary>
/// Console-driven tests: each feeds scripted commands to the real Program.Main and checks the
/// transcript. They mirror the GDD section 9 demonstration checklists (9.1 - 9.6).
/// Terminal outcomes (defeat, victory, quit) each need their own run.
/// </summary>
public class ScenarioTests
{
    private const string Grue = "A Grue devours you. You have been defeated.";
    private const string Quit = "You leave the dungeon.";
    private const string Dark = "It is dark. You cannot see the room or its contents.";

    // ============================ 9.1 Successful adventure ============================

    [Fact]
    public void SuccessfulAdventure_FromEntranceToVictory()
    {
        string output = GameRunner.Play(
            "LOOK",
            "GO EAST",                // closed unlocked Wooden Door blocks movement
            "GO NORTH",               // invalid movement: no exit
            "OPEN WOODEN DOOR",       // opens without a key
            "OPEN WOODEN DOOR",       // already open
            "GO EAST",
            "GO EAST",                // closed locked Iron Door blocks movement
            "OPEN IRON DOOR",         // locked, no key
            "TAKE LAMP",
            "TAKE OLD COIN",
            "INVENTORY",
            "DROP OLD COIN",
            "USE LAMP",
            "GO NORTH",               // safely explore the dark Archive
            "LOOK",
            "TAKE IRON KEY",
            "GO SOUTH",
            "OPEN IRON DOOR",         // unlock and open; key retained
            "INVENTORY",
            "GO EAST",
            "GO NORTH",               // no passage before the lever
            "TAKE LEVER",             // not collectible
            "INTERACT LEVER",
            "INTERACT LEVER",         // already enabled
            "TAKE WEAPON",
            "GO NORTH",
            "TAKE POTION",
            "USE POTION",             // healthy: not consumed
            "GO EAST",                // goblin wounds the player
            "USE POTION",             // heal and consume
            "USE WEAPON ON GOBLIN",
            "GO EAST",
            "TAKE TREASURE",          // inaccessible before opening the chest
            "OPEN TREASURE CHEST",    // locked
            "TAKE CHEST KEY",
            "OPEN TREASURE CHEST",
            "INVENTORY",
            "TAKE TREASURE");

        GameRunner.AssertInOrder(output,
            "Entrance: A dry stone chamber with daylight spilling through the doorway.",
            "The Wooden Door is closed. You cannot pass.",
            "There is no exit NORTH from Entrance.",
            "You open the Wooden Door.",
            "The Wooden Door is already open.",
            "You move EAST to Gallery.",
            "The Iron Door is closed. You cannot pass.",
            "The Iron Door is locked. You need its key.",
            "You take the Lamp.",
            "You take the Old Coin.",
            "You drop the Old Coin.",
            "The Lamp is now on.",
            "You move NORTH to Archive.",
            "Archive: An archive whose shelves hold dust-covered chronicles.",
            "You take the Iron Key.",
            "You move SOUTH to Gallery.",
            "You unlock and open the Iron Door.",
            "You move EAST to Storage.",
            "There is no exit NORTH from Storage.",
            "The LEVER cannot be taken.",
            "You pull the Lever. A new passage opens to the NORTH.",
            "The Lever has already opened the passage.",
            "You take the Weapon.",
            "You move NORTH to Workshop.",
            "You take the Potion.",
            "The Potion is not needed.",
            "The Goblin blocks your path and strikes you. You are Wounded.",
            "You drink the Potion and recover. You are Healthy.",
            "You strike the Goblin with the Weapon. The Goblin is defeated.",
            "You move EAST to Inner Hall.",
            "There is no TREASURE in Inner Hall.",
            "The Treasure Chest is locked. You need its key.",
            "You take the Chest Key.",
            "You unlock and open the Treasure Chest. The Treasure is now in Inner Hall.",
            "You take the Treasure.",
            "You recovered the Treasure. Victory!");

        Assert.DoesNotContain(Quit, output);
        Assert.DoesNotContain("A Grue", output);
        Assert.Contains("  - Iron Key:", output);
        Assert.Contains("  - Chest Key:", output);
    }

    [Fact]
    public void VictoryRequiresTakingTheTreasureNotMerelyOpeningTheChest()
    {
        string[] script = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToStorage,
            new[] { "TAKE WEAPON" }, GameRunner.ToWorkshop,
            new[] { "USE WEAPON ON GOBLIN", "GO EAST", "TAKE CHEST KEY", "OPEN TREASURE CHEST", "QUIT" });

        string output = GameRunner.Play(script);

        Assert.Contains("You unlock and open the Treasure Chest.", output);
        Assert.Contains(Quit, output);
        Assert.DoesNotContain("Victory!", output);
    }

    [Fact]
    public void WorldStatePersists_ItemsDoorsGoblinAndLever()
    {
        string[] script = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToStorage,
            new[] { "TAKE WEAPON" }, GameRunner.ToWorkshop,
            new[]
            {
                "USE WEAPON ON GOBLIN", "GO EAST",   // Inner Hall (first time)
                "GO WEST", "LOOK",                   // goblin still absent
                "GO EAST",                           // formerly guarded exit still traversable
                "GO WEST", "GO SOUTH",               // back to Storage through the lever passage
                "LOOK",                              // lever still shown as activated
                "GO WEST",                           // Iron Door still open
                "GO EAST", "GO WEST", "QUIT"
            });

        string output = GameRunner.Play(script);

        Assert.Equal(2, GameRunner.Count(output, "You move EAST to Inner Hall."));
        Assert.Equal(1, GameRunner.Count(output, "  Creature: Goblin"));   // only on the first arrival
        Assert.Contains("  Mechanism: Lever (activated)", output);
        Assert.Contains("You move WEST to Gallery.", output);
        Assert.Equal(1, GameRunner.Count(output, "You move SOUTH to Storage."));
        Assert.DoesNotContain("A Grue", output);
    }

    [Fact]
    public void TakeThenDropThenLeaveAndReturnRecoversTheDroppedItem()
    {
        string output = GameRunner.Play(
            "OPEN WOODEN DOOR", "GO EAST",
            "TAKE OLD COIN", "DROP OLD COIN",
            "GO WEST", "GO EAST",
            "LOOK", "TAKE OLD COIN", "QUIT");

        GameRunner.AssertInOrder(output,
            "You take the Old Coin.",
            "You drop the Old Coin.",
            "You move WEST to Entrance.",
            "You move EAST to Gallery.",
            "Spare Lamp, Old Coin",   // the dropped item is listed again, at the end
            "You take the Old Coin.");
    }

    // ============================ 9.2 Darkness and Grue ============================

    [Fact]
    public void Darkness_EnteringWithoutLightHidesContentsAndRetreatThroughTheEntryExitIsSafe()
    {
        string output = GameRunner.Play(
            "OPEN WOODEN DOOR", "GO EAST", "GO NORTH",
            "LOOK EXTRA",    // malformed: safe
            "FLY NORTH",     // unknown verb: safe
            "GO",            // malformed: safe
            "GO SOUTH",      // actual entry exit: safe
            "QUIT");

        GameRunner.AssertInOrder(output,
            "You move NORTH to Archive.",
            Dark,
            "LOOK takes no arguments.",
            "Unknown command.",
            "Use GO followed by one direction.",
            "You move SOUTH to Gallery.",
            Quit);

        Assert.DoesNotContain("A Grue", output);
        Assert.DoesNotContain("Archive: An archive", output);
        Assert.DoesNotContain("Brass Token", output);
    }

    [Theory]
    [InlineData("GO EAST")]            // no eastern exit: Grue before the movement failure
    [InlineData("GO UP")]              // unsupported direction is still well-formed
    [InlineData("GO WEST")]            // available exit, but not the actual entry route
    [InlineData("GO NORTH")]
    [InlineData("TAKE EXCALIBUR")]     // absent item
    [InlineData("TAKE BRASS TOKEN")]   // otherwise-successful action: no world change
    [InlineData("DROP MICROPHONE")]    // item not carried
    [InlineData("INVENTORY")]
    [InlineData("LOOK")]
    [InlineData("USE OLD COIN")]
    [InlineData("USE LAMP ON GOBLIN")]
    [InlineData("OPEN IRON DOOR")]
    [InlineData("INTERACT LEVER")]
    [InlineData("MAP")]
    public void Grue_DefeatsPlayerBeforeAnyWellFormedAttemptInUnlitDarkness(string attempt)
    {
        string output = GameRunner.Play("OPEN WOODEN DOOR", "GO EAST", "GO NORTH", attempt, "QUIT");

        Assert.Contains(Grue, output);
        Assert.DoesNotContain(Quit, output);
        Assert.DoesNotContain("You take", output);
        Assert.DoesNotContain("You remain in", output);
        Assert.DoesNotContain("There is no exit", output);
        Assert.DoesNotContain("You are not carrying", output);
        Assert.DoesNotContain("Inventory", output);
        Assert.DoesNotContain("Dungeon map", output);
    }

    [Fact]
    public void Grue_NarrationReflectsTheAttemptedAction()
    {
        string go = GameRunner.Play("OPEN WOODEN DOOR", "GO EAST", "GO NORTH", "GO UP");
        string take = GameRunner.Play("OPEN WOODEN DOOR", "GO EAST", "GO NORTH", "TAKE EXCALIBUR");
        string drop = GameRunner.Play("OPEN WOODEN DOOR", "GO EAST", "GO NORTH", "DROP MICROPHONE");
        string inventory = GameRunner.Play("OPEN WOODEN DOOR", "GO EAST", "GO NORTH", "INVENTORY");

        Assert.Contains("You rush blindly ahead", go);
        Assert.Contains("You reach into the blackness", take);
        Assert.Contains("You drop one of your belongings", drop);
        Assert.Contains("You rummage through your belongings", inventory);
    }

    [Fact]
    public void Grue_OnlyTheActualEntryRouteIsSafe_AnotherAvailableExitIsFatal()
    {
        // Archive is entered from the WEST (Cellar), then the lamp is switched off.
        string[] enterFromCellar = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToLitArchive,
            new[] { "GO WEST", "GO EAST", "USE LAMP" });

        string safe = GameRunner.Play(GameRunner.Script(enterFromCellar, new[] { "GO WEST", "QUIT" }));
        string fatal = GameRunner.Play(GameRunner.Script(enterFromCellar, new[] { "GO SOUTH", "QUIT" }));

        Assert.Contains("The room falls dark.", safe);
        Assert.Contains("You move WEST to Cellar.", safe);
        Assert.DoesNotContain("A Grue", safe);

        Assert.Contains(Grue, fatal);
        Assert.DoesNotContain("You move SOUTH to Gallery.", fatal);
    }

    [Fact]
    public void Lamp_CarriedSwitchedOffLampCanBeReactivatedSafelyAndActivationDoesNotRedescribeTheRoom()
    {
        string[] enterDarkWithOffLamp = GameRunner.Script(
            GameRunner.ToGallery, new[] { "TAKE LAMP", "GO NORTH", "USE LAMP" });

        string withoutLook = GameRunner.Play(GameRunner.Script(enterDarkWithOffLamp, new[] { "QUIT" }));
        string withLook = GameRunner.Play(GameRunner.Script(enterDarkWithOffLamp, new[] { "LOOK", "QUIT" }));

        Assert.Contains("The Lamp is now on.", withoutLook);
        Assert.DoesNotContain("A Grue", withoutLook);
        Assert.DoesNotContain("Archive: An archive", withoutLook);

        Assert.Contains("Archive: An archive whose shelves hold dust-covered chronicles.", withLook);
        Assert.Contains("Items: Brass Token, Iron Key", withLook);
    }

    [Fact]
    public void Lamp_TurningOffTheOnlyLightCompletesNormallyAndCanBeSafelyRestored()
    {
        string output = GameRunner.Play(GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToLitArchive,
            new[] { "USE LAMP", "USE LAMP", "LOOK", "QUIT" }));

        GameRunner.AssertInOrder(output,
            "You move NORTH to Archive.",
            "The Lamp is now off.",
            "The room falls dark.",
            "The Lamp is now on.",
            "Archive: An archive whose shelves hold dust-covered chronicles.",
            Quit);

        Assert.DoesNotContain("A Grue", output);
    }

    [Fact]
    public void Lamp_DroppedSwitchedOnLampKeepsTheRoomLitAndKeepsItsSwitchStateWhenRecovered()
    {
        string output = GameRunner.Play(GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToLitArchive,
            new[]
            {
                "DROP LAMP", "LOOK",
                "USE LAMP",           // not carried: ordinary failure, no Grue
                "TAKE LAMP", "LOOK",  // still lit: switch state preserved
                "QUIT"
            }));

        GameRunner.AssertInOrder(output,
            "You drop the Lamp.",
            "Archive: An archive whose shelves hold dust-covered chronicles.",
            "You are not carrying LAMP.",
            "You take the Lamp.",
            "Archive: An archive whose shelves hold dust-covered chronicles.",
            Quit);

        // Once on arrival and once per LOOK.
        Assert.Equal(3, GameRunner.Count(output, "Archive: An archive whose shelves"));
        Assert.DoesNotContain("A Grue", output);
    }

    [Fact]
    public void Lamp_ALampLeftInAnotherRoomDoesNotIlluminateTheDarkRoom()
    {
        string output = GameRunner.Play(GameRunner.Script(
            GameRunner.ToGallery,
            new[] { "TAKE LAMP", "USE LAMP", "DROP LAMP", "GO NORTH", "LOOK" }));

        GameRunner.AssertInOrder(output,
            "You drop the Lamp.",
            "You move NORTH to Archive.",
            Dark,
            Grue);

        Assert.DoesNotContain("Archive: An archive", output);
    }

    [Theory]
    [InlineData("TAKE SPARE LAMP")]
    [InlineData("USE SPARE LAMP")]
    public void Grue_DroppedSwitchedOffLampInUnlitDarknessProvidesNoSafeTakeOrUse(string attempt)
    {
        // The Spare Lamp is dropped (off) while the main Lamp lights Archive; then the main Lamp is switched off.
        string output = GameRunner.Play(GameRunner.Script(
            GameRunner.ToGallery,
            new[]
            {
                "TAKE LAMP", "TAKE SPARE LAMP", "USE LAMP", "GO NORTH",
                "DROP SPARE LAMP", "USE LAMP", attempt, "QUIT"
            }));

        GameRunner.AssertInOrder(output,
            "You drop the Spare Lamp.",
            "The Lamp is now off.",
            "The room falls dark.",
            Grue);

        Assert.Equal(1, GameRunner.Count(output, "You take the Spare Lamp."));
        Assert.DoesNotContain("The Spare Lamp is now on.", output);
        Assert.DoesNotContain(Quit, output);
    }

    [Fact]
    public void Grue_UnknownVerbAndMalformedCommandsAreRejectedSafelyInDarkness()
    {
        string output = GameRunner.Play(
            "OPEN WOODEN DOOR", "GO EAST", "GO NORTH",
            "FLY NORTH", "LOOK EXTRA", "USE", "OPEN", "GO NORTH NOW", "QUIT");

        Assert.DoesNotContain("A Grue", output);
        Assert.Contains("Unknown command.", output);
        Assert.Contains("LOOK takes no arguments.", output);
        Assert.Contains("Use USE <object> [ON <target>].", output);
        Assert.Contains("Use OPEN followed by an object name.", output);
        Assert.Contains("Use GO followed by one direction.", output);
        Assert.Contains(Quit, output);
    }

    // ============================ 9.3 Goblin defeat ============================

    [Fact]
    public void Goblin_FirstGuardedAttemptWoundsAndSecondEndsTheGame()
    {
        string[] toWorkshop = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToStorage, GameRunner.ToWorkshop);

        string output = GameRunner.Play(GameRunner.Script(toWorkshop, new[] { "GO EAST", "GO EAST", "QUIT" }));

        GameRunner.AssertInOrder(output,
            "You move NORTH to Workshop.",
            "The Goblin blocks your path and strikes you. You are Wounded.",
            "You remain in Workshop.",
            "The Goblin attacks again. You have been defeated.");

        Assert.Equal(1, GameRunner.Count(output, "You remain in Workshop."));
        Assert.DoesNotContain(Quit, output);
        Assert.DoesNotContain("You move EAST to Inner Hall.", output);
    }

    [Fact]
    public void Goblin_WoundedPlayerCanStillUseUnguardedExits()
    {
        string[] toWorkshop = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToStorage, GameRunner.ToWorkshop);

        string output = GameRunner.Play(GameRunner.Script(toWorkshop, new[] { "GO EAST", "GO SOUTH", "QUIT" }));

        Assert.Contains("You are Wounded.", output);
        Assert.Contains("You move SOUTH to Storage.", output);
        Assert.Contains(Quit, output);
    }

    // ============================ 9.4 Command and object interaction ============================

    [Fact]
    public void Commands_AreCaseInsensitiveAndAcceptMultiwordNames()
    {
        string output = GameRunner.Play(
            "oPeN wOoDeN dOoR", "gO eAsT", "  tAkE   oLd   cOiN  ", "QUIT");

        Assert.Contains("You open the Wooden Door.", output);
        Assert.Contains("You move EAST to Gallery.", output);
        Assert.Contains("You take the Old Coin.", output);
    }

    [Fact]
    public void LitRoomRejectsUnknownMalformedAndUnsupportedInputWithoutHazards()
    {
        string output = GameRunner.Play(
            "FLY NORTH", "GO", "LOOK EXTRA", "INVENTORY NOW", "TAKE", "DROP", "OPEN", "INTERACT",
            "GO NORTH NOW", "GO UP", "QUIT NOW", "MAP NOW", "QUIT");

        Assert.Contains("Unknown command.", output);
        Assert.Contains("Use GO followed by one direction.", output);
        Assert.Contains("LOOK takes no arguments.", output);
        Assert.Contains("INVENTORY takes no arguments.", output);
        Assert.Contains("Use TAKE followed by an item name.", output);
        Assert.Contains("Use DROP followed by an item name.", output);
        Assert.Contains("Use OPEN followed by an object name.", output);
        Assert.Contains("Use INTERACT followed by an object name.", output);
        Assert.Contains("Unknown direction UP.", output);
        Assert.Contains("QUIT takes no arguments.", output);
        Assert.Contains("MAP takes no arguments.", output);
        Assert.DoesNotContain("A Grue", output);
        Assert.Contains(Quit, output);
    }

    [Fact]
    public void Use_MalformedStructuresAreRejected()
    {
        string output = GameRunner.Play(
            "USE", "USE ON GOBLIN", "USE WEAPON ON", "USE WEAPON ON GOBLIN ON ORC", "QUIT");

        Assert.Equal(4, GameRunner.Count(output, "Use USE <object> [ON <target>]."));
    }

    [Fact]
    public void Use_UncarriedItemAndTargetedLampOrPotionAreRejectedWithoutStateChange()
    {
        string output = GameRunner.Play(
            "USE LAMP",                          // the lamp is still in Gallery
            "OPEN WOODEN DOOR", "GO EAST",
            "TAKE LAMP", "TAKE OLD COIN",
            "USE LAMP ON GOBLIN",                // lamp rejects a target
            "USE OLD COIN",                      // ordinary item: unsupported
            "USE LAMP",                          // proves the lamp was still off
            "QUIT");

        GameRunner.AssertInOrder(output,
            "You are not carrying LAMP.",
            "The Lamp does not accept a target.",
            "You cannot use the Old Coin.",
            "The Lamp is now on.");
    }

    [Fact]
    public void Use_WeaponWithoutTargetOrWithUnavailableTargetChangesNothing()
    {
        string[] toStorage = GameRunner.Script(GameRunner.ToGallery, GameRunner.ToStorage);

        string output = GameRunner.Play(GameRunner.Script(
            toStorage,
            new[] { "TAKE WEAPON", "USE WEAPON", "USE WEAPON ON GOBLIN", "INVENTORY", "QUIT" }));

        Assert.Contains("Specify a Goblin: USE WEAPON ON <goblin name>.", output);
        Assert.Contains("There is no matching Goblin here. Nothing happens.", output);
        Assert.Contains("  - Weapon:", output);
    }

    [Fact]
    public void Objects_RejectActionsTheyDoNotSupportAndMissingObjects()
    {
        string[] toStorage = GameRunner.Script(GameRunner.ToGallery, GameRunner.ToStorage);

        string output = GameRunner.Play(GameRunner.Script(
            toStorage,
            new[]
            {
                "OPEN LEVER",            // lever does not support OPEN
                "INTERACT IRON DOOR",    // door does not support INTERACT
                "OPEN MICROPHONE",
                "INTERACT MICROPHONE",
                "QUIT"
            }));

        Assert.Contains("The LEVER cannot be opened.", output);
        Assert.Contains("The IRON DOOR does not respond to INTERACT.", output);
        Assert.Contains("There is no MICROPHONE to open in Storage.", output);
        Assert.Contains("You cannot interact with MICROPHONE here.", output);
    }

    [Fact]
    public void Open_CarryingOnlyTheIncompatibleIronKeyLeavesTheChestLocked()
    {
        string[] throughGoblin = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToStorage,
            new[] { "TAKE WEAPON" }, GameRunner.ToWorkshop,
            new[] { "USE WEAPON ON GOBLIN", "GO EAST" });

        string output = GameRunner.Play(GameRunner.Script(
            throughGoblin, new[] { "INVENTORY", "OPEN TREASURE CHEST", "LOOK", "QUIT" }));

        Assert.Contains("  - Iron Key:", output);
        Assert.Contains("The Treasure Chest is locked. You need its key.", output);
        Assert.Contains("Container: Treasure Chest (locked)", output);
        Assert.Contains(Quit, output);
    }

    [Fact]
    public void Open_ChestAlreadyOpenReportsFeedbackWithoutStateChange()
    {
        string[] throughGoblin = GameRunner.Script(
            GameRunner.ToGallery, GameRunner.ToStorage,
            new[] { "TAKE WEAPON" }, GameRunner.ToWorkshop,
            new[] { "USE WEAPON ON GOBLIN", "GO EAST", "TAKE CHEST KEY", "OPEN TREASURE CHEST" });

        string output = GameRunner.Play(GameRunner.Script(
            throughGoblin, new[] { "OPEN TREASURE CHEST", "LOOK", "QUIT" }));

        Assert.Contains("The Treasure Chest is already open.", output);
        Assert.Contains("Container: Treasure Chest (open)", output);
        Assert.Equal(1, GameRunner.Count(output, "Items: Treasure"));
    }

    // ============================ 9.6 Voluntary termination ============================

    [Fact]
    public void Quit_InALitRoomEndsTheGameNormally()
    {
        string output = GameRunner.Play("QUIT", "LOOK");

        Assert.Contains(Quit, output);
        Assert.Equal(1, GameRunner.Count(output, "Entrance: A dry stone chamber"));
    }

    [Fact]
    public void Quit_InUnlitDarknessIsSafeAndEndsTheGameNormally()
    {
        string output = GameRunner.Play("OPEN WOODEN DOOR", "GO EAST", "GO NORTH", "QUIT");

        Assert.Contains(Dark, output);
        Assert.Contains(Quit, output);
        Assert.DoesNotContain("A Grue", output);
    }

    [Fact]
    public void EndOfInput_IsTreatedAsQuit()
    {
        string output = GameRunner.Play("LOOK");

        Assert.Contains(Quit, output);
    }

    [Fact]
    public void BlankInput_PromptsForACommandWithoutHazards()
    {
        string output = GameRunner.Play("", "   ", "QUIT");

        Assert.Equal(2, GameRunner.Count(output, "Enter a command:"));
        Assert.Contains(Quit, output);
    }
}
