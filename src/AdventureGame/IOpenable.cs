namespace AdventureGame;

/// <summary>Capability: responds to OPEN. A Door opens a passage; a TreasureChest releases treasure.</summary>
public interface IOpenable
{
    string Name { get; }
    bool TryOpen(Player player, out string message);
}
