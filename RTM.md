# Requirements Traceability Matrix (RTM)

GDD revision 1.7.0. Evidence names source files and the xUnit tests that exercise each requirement. `ScenarioTests` drive the real `Program.Main` through scripted console input.

**Verification status:** `dotnet test` reports 138 tests: 138 passed, 0 failed (local run and GitHub Actions run #2, commit 85b4280).

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | Implemented | `Room.cs`, `Dungeon.cs`; `DungeonTests.EveryRoomIsReachableFromTheEntranceOnceTheLeverIsPulled` | 7 rooms; `Room.Connect` links both directions atomically. |
| AGB-FR-002 | Implemented | `Program.ShowRoom`; `ScenarioTests.SuccessfulAdventure_FromEntranceToVictory` | Name, description, exits, items, doors, mechanisms, creatures, container. |
| AGB-FR-003 | Implemented | `Player.TryMove`, `GoCommand`; `PlayerTests.TryMove_ClosedDoorBlocksUntilOpened` | Closed doors block movement until opened. |
| AGB-FR-004 | Implemented | `Player.TryMove`; `PlayerTests.TryMove_FailuresLeaveLocationAndReturnDirectionUnchanged` | No exit / unsupported direction / closed door: player stays, message given. |
| AGB-FR-005 | Implemented | `Program.HasLight`, `Program.ShowRoom`; `ScenarioTests.Darkness_*`, `Lamp_ALampLeftInAnotherRoom*` | Dark room conceals description and contents; a Lamp in another room gives no light. |
| AGB-FR-006 | Implemented | `Program.Main` (Phase 2); `ScenarioTests.Grue_*` (14-case theory), `Lamp_*` | Syntax -> hazard -> execution. Safe: entry-route GO, carried off-Lamp `USE`, QUIT. |
| AGB-FR-007 | Implemented | `Lamp.cs`; `ItemTests.Lamp_*`, `ScenarioTests.Lamp_*` | Toggle, light carried or dropped, switch state kept, no auto-LOOK. |
| AGB-FR-008 | Implemented | `Room._items`, `Room.PlaceItem`; `RoomTests.PlaceAndRemoveItem_*` | Zero or more items per room. |
| AGB-FR-009 | Implemented | `Player.TryTake`, `TakeCommand`; `PlayerTests.TakeAndDrop_*` | Non-collectibles are rejected (`TryTake_ExplainsThatFixturesCannotBeCollected`). |
| AGB-FR-010 | Implemented | `Player.Inventory`, `InventoryCommand`; `SuccessfulAdventure_*` | Multiple items carried; INVENTORY lists them. |
| AGB-FR-011 | Implemented | `Player.TryDrop`, `DropCommand`; `TakeThenDropThenLeaveAndReturn*` | Dropped item reappears in the room and can be retaken. |
| AGB-FR-012 | Implemented | `UseCommand`, `Item.TryUse`; `Use_*` scenario tests | Only carried items; uncarried is rejected. |
| AGB-FR-013 | Implemented | `Lamp/Potion/Weapon.TryUse`; `ItemTests.*` | Potion not consumed when Healthy; Weapon needs `ON <goblin>`; Lamp/Potion reject a target. |
| AGB-FR-014 | Implemented | `Door`, `TreasureChest`, `Dungeon`; `DungeonTests.BaselineHasOneLockedDoorAndOneUnlockedClosedDoor` | Wooden Door (unlocked, closed), Iron Door (locked), Chest (locked). |
| AGB-FR-015 | Implemented | `Door.TryOpen`, `TreasureChest.TryOpen`, `Player.Carries`; `DoorAndChestTests.*` | Key compared by identity; key retained; Iron Key does not open the Chest. |
| AGB-FR-016 | Implemented | `IOpenable`, `OpenCommand`; `OpenDoor_ReportsAlreadyOpen*`, `Open_ChestAlreadyOpen*` | Open unlocked object; repeat gives feedback, no change. |
| AGB-FR-017 | Implemented | `Lever`, `IInteractable`, `InteractCommand`; `CreatureAndLeverTests.Lever_*` | Passage created once; repeat is a no-op with feedback. |
| AGB-FR-018 | Implemented | `Room._goblins`; `RoomTests.PlaceGoblin_*` | Rooms hold zero or more creatures. |
| AGB-FR-019 | Implemented | `Goblin`, Grue logic in `Program` | Grue (darkness-driven) vs Goblin (exit-driven) behave differently. |
| AGB-FR-020 | Implemented | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`; `Goblin_*` tests | Healthy -> Wounded, Wounded -> Defeated; defeated Goblin is removed. |
| AGB-FR-021 | Implemented | `TreasureChest`, `Dungeon`; `DoorAndChestTests.Chest_StartsLocked*` | Locked chest in Inner Hall holds the Treasure. |
| AGB-FR-022 | Implemented | `TreasureChest.TryOpen`; `Treasure_MovesFromChestToRoomToInventory*` | Treasure is not in the room until the chest opens. |
| AGB-FR-023 | Implemented | `Program.Main` (Phase 4); `SuccessfulAdventure_*`, `VictoryRequiresTaking*` | Victory on `Carries(Treasure)`, not on opening. |
| AGB-FR-024 | Implemented | `Player.Defeat`, `IsDefeated`, `Program.Main`; `Grue_*`, `Goblin_First*` | Grue and Goblin share one termination check. |
| AGB-FR-025 | Implemented | `Program.Main` QUIT branch; `Quit_*` tests | Safe in lit and unlit rooms; end of input acts as QUIT. |
| AGB-RULE-001 | Implemented | `Dungeon.cs`; `DungeonTests.EveryItemIsInExactlyOneLocationAtStart` | Each object built once, placed once. |
| AGB-RULE-002 | Implemented | `Player.TryTake/TryDrop`; `PlayerTests.TakeAndDrop_TransferTheSameItemReference` | Same reference moves between room and inventory. |
| AGB-RULE-003 | Implemented | Private setters; `ScenarioTests.WorldStatePersists_*` | Doors, Goblin removal, lever passage, items persist. |
| AGB-RULE-004 | Implemented | `Item.TryUse` default; `OpenCommand`/`InteractCommand` fixture messages; `Objects_RejectActions*` | Unsupported actions rejected when execution is reached. |
| AGB-RULE-005 | Implemented | `IOpenable` (Door vs Chest); `Item.TryUse` overrides | Same verb, different behavior. |
| AGB-NFR-001 | Implemented | `Program.cs` console loop | Text interface. |
| AGB-NFR-002 | Implemented | Every command prints feedback; `LitRoomRejects*` | Grue defeat message is always clear. |
| AGB-NFR-003 | Implemented | `CommandBase.HasValidArguments`; `LitRoomRejectsUnknownMalformed*`, `Grue_UnknownVerb*` | No crashes on bad input. |
| AGB-NFR-004 | Implemented | `demo/*.txt`, README playthrough; `ScenarioTests` | Repeatable scripted runs for every checklist in GDD section 9. |
| AGB-NFR-005 | Implemented | `README.md`, `.github/workflows/dotnet.yml` | Clone, restore, build, test, run instructions + CI. |
| AGB-NFR-006 | Implemented | `DescribeInterruptedAttempt` in each command; `Grue_NarrationReflectsTheAttemptedAction` | Context-sensitive text; reveals nothing hidden. |

## Bonus

| Feature | Evidence | Notes |
|---|---|---|
| MAP command | `MapCommand.cs`, `DungeonMap.cs`, `MapTests.cs`, `demo/06-map-bonus.txt` | ASCII map of visited rooms; shows doors; Lever passage appears automatically; Grue-interruptible in darkness. |
