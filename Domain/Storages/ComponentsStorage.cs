namespace Domain;

public class ComponentsStorage<T>
{
    public List<Entity> Entities = new();
    public List<T> Components = new();
    public Dictionary<int, int> EntityIndex = new();
    public void Add(Entity entity, T component)
    {
        Entities.Add(entity);
        Components.Add(component);

        EntityIndex[entity.Id] = Entities.Count - 1;
    }
    
    public void Remove(Entity entity)
    {
        if (!EntityIndex.TryGetValue(entity.Id, out int index))
            return;
        
        int lastIndex = Entities.Count - 1;
        var lastEntity = Entities[lastIndex];
        
        Entities[index] = lastEntity;
        Components[index] = Components[lastIndex];

        EntityIndex[lastEntity.Id] = index;

        Entities.RemoveAt(lastIndex);
        Components.RemoveAt(lastIndex);

        EntityIndex.Remove(entity.Id);
    }

    public void Clear()
    {
        Entities.Clear();
        Components.Clear();
        EntityIndex.Clear();
    }
    
    // public void RemoveAt(int index)
    // {
    //     int i = EntityIndex.Values.Where(x => x == index).First();
    //     EntityIndex.Remove()
    //         
    //     Entities.RemoveAt(index);
    //     Components.RemoveAt(index);
    //     
    // }
    
    public void Set(int index, T component)
    {
        Components[index] = component;
    }


    public (T Component, int Index) Get(Entity entity)
    {
        int index = EntityIndex[entity.Id];
        return (Components[index], index); 
    }
}