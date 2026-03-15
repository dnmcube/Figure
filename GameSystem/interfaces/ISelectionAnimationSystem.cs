namespace GameSystem;

public interface ISelectionAnimationSystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(int entityId, bool isSelected, float OutlineThickness);
}