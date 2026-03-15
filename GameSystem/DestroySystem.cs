using Domain;

namespace GameSystem;

public class 
    DestroySystem:ISystem, IDestroySystem
{
    private List<IObserver> _observers = new();
    public float DestroyStartDelay = 0.8f;
    public float DestroyStartTimer = 0f;

    public void Update(World world, float deltaTime)
    {
        if (world.GameState == GameState.Destroying)
        {
            DestroyStartTimer += deltaTime;

            if (DestroyStartTimer < DestroyStartDelay)
                return;

            MatchingTagToDestroy(world, deltaTime);
            
            
            
            
            for (int i = world.Destroy.Entities.Count - 1; i >= 0; i--)
            {
                var entity = world.Destroy.Entities[i];
                int entityId = entity.Id;
                var destroy = world.Destroy.Components[i];
                destroy.RemoveTimer += deltaTime ;
                
                if (destroy.RemoveTimer >= destroy.Delay)
                {
                    if(world.Selected.Entities.Contains(entity))
                        world.Selected.Remove(entity);
                    
                    if(IsSendActivateBonusRequest(world, entity))
                        continue;
                    
                    Notify(entityId);
                    world.DestroyEntity(world.Destroy.Entities[i]);
                }
            }

            if (world.Destroy.Entities.Count == 0 && world.LineWave.Entities.Count == 0 && world.Bomb.Entities.Count == 0)
            {
                world.GameState = GameState.Gravity;
                DestroyStartTimer = 0;
            }
        }
    }
    
    private bool IsSendActivateBonusRequest(World world, Entity entity)
    {
        if (world.Bonus.Entities.Contains(entity))
        {
            if (!world.BonusActivateRequest.Entities.Contains(entity))
            {
                world.BonusActivateRequest.Add(entity, new BonusActivateRequest());
                return true;
            }
        }

        return false;
    }

    private void MatchingTagToDestroy(World world, float deltaTime)
    {
         
        foreach (var entity in world.MatchTag.Entities)
        {
            var i = world.MatchTag.EntityIndex[entity.Id];
                
            var destory = new DestroyComponent( Math.Max(0.3f * i, 0f)); 
            destory.RemoveTimer = deltaTime * destory.Delay;
            
          
                
            if(!world.Destroy.Entities.Contains(entity))
                world.Destroy.Add(entity, destory);
        }
        world.MatchTag.Clear();
    }


    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(int entityId)
    {
        foreach (var observer in _observers)
        {
            observer.UpdateDestroyData(entityId);
        }
    }
}