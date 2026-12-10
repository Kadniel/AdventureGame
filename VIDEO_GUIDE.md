# Recording checklist (outline only — do not read from a script)

## Demo video (5–7 min)
1. <1 min: `git clone`, `dotnet restore`, `build`, `test`, `run`.
2. 4–6 min: run the `demo/` scripts in GDD 9 order; narrate what each checklist item proves. Show the MAP bonus and explain it.

## Code walkthrough (10–15 min, face on camera)
- 5 min OOP: encapsulation (`Player`, `Door`), inheritance (`Item`→`Lamp`), abstract `CommandBase`, interfaces (`ICommand`, `IOpenable`, `IInteractable`), polymorphism.
- 5 min lifecycle 1: `USE WEAPON ON GOBLIN` — `Program.Main` → `FindCommand` → `UseCommand.HasValidArguments` → Grue check → `UseCommand.Execute` → `Player.FindItem` → `Weapon.TryUse` → `Room.RemoveGoblin` → back to `Main` (defeat/victory check).
- 5 min lifecycle 2: `OPEN TREASURE CHEST` — `Main` → `OpenCommand.Execute` → `Room.FindOpenable` → `TreasureChest.TryOpen` → `Room.PlaceItem` → back to `Main`. Neither lifecycle may be QUIT.
- Enable and review YouTube captions; test links in a private window.
