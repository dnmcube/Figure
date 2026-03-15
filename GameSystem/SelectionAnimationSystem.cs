
namespace GameSystem;

public class SelectionAnimationSystem:ISystem,ISelectionAnimationSystem
{
    
    private List<IObserver> _observers = new();
    private float outlineThickness = 0;
    
    public void Update(World world, float deltaTime)
    {
        foreach(var entity in world.Selected.Entities)
        {
            var selectedComponent = world.Selected.Get(entity);
            bool isSelect = selectedComponent.Component.IsSelected; 
            
            selectedComponent.Component.PulseTime += deltaTime;
            
            outlineThickness = 6f + MathF.Sin( selectedComponent.Component.PulseTime * 6f) * 3f;
            
            world.Selected.Components[selectedComponent.Index] = selectedComponent.Component;
            
            Notify(entity.Id, isSelect, outlineThickness);
        }
    }

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(int entityId, bool isSelected , float outlineThickness)
    {
        foreach (var observer in _observers)
        {
            observer.SelectedEntity(entityId, isSelected, outlineThickness);
        }
    }
}