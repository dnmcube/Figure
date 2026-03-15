using Domain;

namespace GameSystem;

public interface ILineWaveSystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(Entity entity, Vector2[] positions);
}