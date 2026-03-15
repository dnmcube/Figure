using Domain;

namespace GameSystem;

public interface IBoardSystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(Vector2Int index, Vector2 position, Vector2 scale);
}