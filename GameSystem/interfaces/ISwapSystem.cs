using Domain;

namespace GameSystem;

public interface ISwapSystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(int entityId, Vector2 position);
}