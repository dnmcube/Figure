using Domain;

namespace GameSystem;

public interface ISpawnSystem
{
        void Subscribe(IObserver observer);
        void Unsubscribe(IObserver observer);
        void Notify(int entityId, Vector2 position, Vector2 scale,  FigureType type);
}