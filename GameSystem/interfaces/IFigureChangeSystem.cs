using Domain;

namespace GameSystem;

public interface IFigureChangeSystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(int entityId, BonusType bonusType, Vector2 scale,  Vector2 position);
}