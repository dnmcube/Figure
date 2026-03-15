namespace Domain;

public class EventStorage<T>
{
    public List<T> Events = new();

    public void Add(T ev)
    {
        Events.Add(ev);
    }

    public void Clear()
    {
        Events.Clear();
    }
}