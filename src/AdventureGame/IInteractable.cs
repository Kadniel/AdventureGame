namespace AdventureGame;

/// <summary>Capability: a fixed world mechanism that responds to INTERACT.</summary>
public interface IInteractable
{
    string Name { get; }
    string Status { get; }
    bool TryInteract(out string message);
}
