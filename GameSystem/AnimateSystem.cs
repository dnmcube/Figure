using Domain;

namespace GameSystem;

public class AnimateSystem:ISystem, IAnimationSystem
{
    private List<IObserver> _observers = new();

    public void Update(World world, float deltaTime)
    {

        if (world.GameState == GameState.Animation)
        {
            bool IsAllAnimationNotComplited = true;
            for (int i = 0; i < world.Animation.Entities.Count ; i++)
            {
                var entity = world.Animation.Entities[i];
                var targetPositionComponent = world.Animation.Components[i].Position;

                var index = world.Positions.EntityIndex[entity.Id];
                var currentPositionComponent = world.Positions.Components[index];
                
                currentPositionComponent.WorldPosition.Y =
                    MoveTowards(currentPositionComponent.WorldPosition.Y, targetPositionComponent.WorldPosition.Y, 200 );
                
                currentPositionComponent.WorldPosition.X =
                    MoveTowards(currentPositionComponent.WorldPosition.X, targetPositionComponent.WorldPosition.X, 200 );


                currentPositionComponent.OnBoardPosition = targetPositionComponent.OnBoardPosition;
                
                
                
                Notify(entity.Id, currentPositionComponent.WorldPosition);
                world.Positions.Components[index] = currentPositionComponent;

                bool finished =
                    currentPositionComponent.WorldPosition.X == targetPositionComponent.WorldPosition.X &&
                    currentPositionComponent.WorldPosition.Y == targetPositionComponent.WorldPosition.Y;
                
                if (!finished)
                {
                    IsAllAnimationNotComplited = false;
                }
          
            }

            if (IsAllAnimationNotComplited)
            {
                 world.Animation.Clear();
                 world.GameState = GameState.Matching;
                // world.GameState = GameState.Idle;

            }

        }
    }
    
    // public float MoveTowards(float current, float target, float maxDelta)
    // {
    //     if (Math.Abs(target - current) <= maxDelta)
    //         return target;
    //
    //     return current + MathF.Sign(target - current) * maxDelta;
    // }

    public float MoveTowards(float current, float target, float maxStep)
    {
        float delta = target - current;
        if (Math.Abs(delta) <= 1f)
            return target;
    
        return  current + (delta / maxStep);
    }
    
    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(int entityId,  Vector2 position)
    {
        foreach (var observer in _observers)
        {
            observer.UpdatePositionData(entityId, position);
        }
    }
}