using Domain;

namespace GameSystem;

public interface IDestroySystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(int entityId);
}