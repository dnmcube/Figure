namespace GameSystem;


public interface IFindMatchSystem
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void Notify(int entityId);
}