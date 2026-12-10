# Un commit por lección (PowerShell). Ejecútalo en la raíz del proyecto,
# después de que dotnet build y dotnet test pasen.
$ErrorActionPreference = "Stop"
if (-not (Test-Path .git)) { git init -b main }

function Commit-Step([string]$Message, [string[]]$Paths) {
    git add -- $Paths
    git diff --cached --quiet
    if ($LASTEXITCODE -eq 0) { Write-Host "Nada que confirmar: $Message"; return }
    git status --short
    $answer = Read-Host "Confirmar '$Message'? [s/N]"
    if ($answer -notmatch '^[sSyY]$') { git reset -q; Write-Host "Omitido."; return }
    git commit -q -m $Message
}

$S = "src/AdventureGame"; $T = "tests/AdventureGame.Tests"
Commit-Step "Lesson 01: dungeon and player (solution, rooms, movement)" @(".gitignore","AdventureGame.slnx","$S/AdventureGame.csproj","$T/AdventureGame.Tests.csproj","$S/Room.cs","$S/Player.cs","$T/RoomTests.cs","$T/PlayerTests.cs")
Commit-Step "Lesson 02: items, take, drop and inventory" @("$S/Item.cs")
Commit-Step "Lesson 03: darkness and the Grue" @("$T/AssemblyInfo.cs","$T/GameRunner.cs")
Commit-Step "Lesson 04: command refactoring behind ICommand and CommandBase" @("$S/ICommand.cs","$S/CommandBase.cs","$S/GoCommand.cs","$S/LookCommand.cs","$S/TakeCommand.cs","$S/DropCommand.cs","$S/InventoryCommand.cs","$T/CommandTests.cs")
Commit-Step "Lesson 05: Lamp and illumination" @("$S/Lamp.cs","$S/UseCommand.cs","$T/ItemTests.cs")
Commit-Step "Lesson 06: doors, keys and locks" @("$S/Door.cs","$S/OpenCommand.cs")
Commit-Step "Lesson 07: lever and world state" @("$S/IInteractable.cs","$S/Lever.cs","$S/InteractCommand.cs")
Commit-Step "Lesson 08: goblin and health states" @("$S/Goblin.cs","$S/PlayerHealth.cs","$T/CreatureAndLeverTests.cs")
Commit-Step "Lesson 09: potion and weapon" @("$S/Potion.cs","$S/Weapon.cs")
Commit-Step "Lesson 10: treasure chest, IOpenable and victory" @("$S/IOpenable.cs","$S/TreasureChest.cs","$S/Dungeon.cs","$S/Program.cs","$T/DoorAndChestTests.cs","$T/DungeonTests.cs")
Commit-Step "Bonus: MAP command" @("$S/MapCommand.cs","$S/DungeonMap.cs","$T/MapTests.cs")
Commit-Step "Capstone: scenario tests, RTM, README, demo scripts and CI" @("$T/ScenarioTests.cs","RTM.md","README.md","VIDEO_GUIDE.md","demo",".github")
Write-Host "Listo. Ahora: git remote add origin https://github.com/Kadniel/AdventureGame.git ; git push -u origin main"
