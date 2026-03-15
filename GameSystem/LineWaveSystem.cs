using Domain;

namespace GameSystem;

public class LineWaveSystem:ISystem, ILineWaveSystem
{
    private float stepDelay = 0;
    private List<IObserver> _observers = new();

  
    
    private int LastFirstX;
    private int LastSecondX;

    private int LastFirstY;
    private int LastSecondY;
    
    public void Update(World world, float deltaTime)
    {

        for (int i = world.LineWave.Entities.Count - 1; i >= 0; i--)
        {
                var entityLineWay = world.LineWave.Entities[i];
                
                var lineWay = world.LineWave.Components[i];

                if (lineWay.LineType == LineType.Horizontal)
                {
                    lineWay.FirstWorldPosition.X += (200 * deltaTime);
                    lineWay.SecondWorldPosition.X -= (200 * deltaTime);
                }
                
                if (lineWay.LineType == LineType.Vertical)
                {
                    lineWay.FirstWorldPosition.Y += (200 * deltaTime);
                    lineWay.SecondWorldPosition.Y -= (200 * deltaTime);
                }

                lineWay.StepTimer += deltaTime;
                
                if (lineWay.StepTimer >= lineWay.StepDelay)
                {
                    int firstX = (int)((lineWay.FirstWorldPosition.X ) / world.BoardComponent.CellSize.X );
                    int firstY = (int)((lineWay.FirstWorldPosition.Y ) / world.BoardComponent.CellSize.Y);
                    
                    int secondX = (int)((lineWay.SecondWorldPosition.X + 60) / world.BoardComponent.CellSize.X);
                    int secondY = (int)((lineWay.SecondWorldPosition.Y + 60) / world.BoardComponent.CellSize.Y);


                    if (lineWay.LineType == LineType.Horizontal)
                    {
                        HorizontalLine(world, new Vector2Int(firstX, firstY),
                            new Vector2Int(secondX, secondY), deltaTime, 0);
                    }

                    if (lineWay.LineType == LineType.Vertical)
                    {
                        VerticalLine(world, new Vector2Int(firstX, firstY),
                            new Vector2Int(secondX, secondY), deltaTime, 0);
                    }

                    Notify(entityLineWay, new[] { lineWay.FirstWorldPosition, lineWay.SecondWorldPosition });
                    
                    lineWay.StepTimer -= lineWay.StepDelay;
                }
                
                world.LineWave.Components[i] = lineWay;
                
                
                if (lineWay.LineType == LineType.Horizontal &&  lineWay.FirstWorldPosition.X > world.WindowSize.X && 
                    lineWay.SecondWorldPosition.X < -150)
                {
                    world.LineWave.Remove(entityLineWay);
                }
                
                if (lineWay.LineType == LineType.Vertical &&  lineWay.FirstWorldPosition.Y > world.WindowSize.Y && 
                    lineWay.SecondWorldPosition.Y < -150)
                {
                    world.LineWave.Remove(entityLineWay);
                }
        }
    
       
    }
    

    private void HorizontalLine(World world, Vector2Int first, Vector2Int second, float deltaTime, float delay)
    {
        if (first.X <= world.BoardComponent.EntityOnBoard.Length-1)
        {
            var Value = world.BoardComponent.EntityOnBoard[first.X];

            if (first.X != LastFirstX)
            {
                LastFirstX = first.X;
                var entity = Value[first.Y];

                if (entity != null)
                    DestroyEntityAdd(world, (Entity)entity, delay, deltaTime);
            }
        }
            


        if (second.X >= 0)
        {
            var Value = world.BoardComponent.EntityOnBoard[second.X];

            if (second.X != LastSecondX)
            {
                // Console.WriteLine(secondX);
                LastSecondX = second.X;
                var entity = Value[second.Y];

                if (entity != null)
                    DestroyEntityAdd(world, (Entity)entity, delay, deltaTime);
            }
        }
    }
    
    private void VerticalLine(World world, Vector2Int first, Vector2Int second, float deltaTime, float delay)
    {
        if (first.Y <= world.BoardComponent.EntityOnBoard[0].Length - 1)
        {
            if (first.Y != LastFirstY)
            {
                LastFirstY = first.Y;

              
                    var column = world.BoardComponent.EntityOnBoard[first.X];
                    var entity = column[first.Y];

                    if (entity != null)
                        DestroyEntityAdd(world, (Entity)entity, delay, deltaTime);
            }
        }

        if (second.Y >= 0)
        {
            if (second.Y != LastSecondY)
            {
                LastSecondY = second.Y;

                // if (second.X >= 0 && second.X < world.BoardComponent.EntityOnBoard.Length)
                // {
                    var column = world.BoardComponent.EntityOnBoard[second.X];
                    var entity = column[second.Y];

                    if (entity != null)
                        DestroyEntityAdd(world, (Entity)entity, delay, deltaTime);
                // }
            }
        }
    }
    
    
    private void DestroyEntityAdd(World world, Entity entity, float delay, float deltaTime)
    {
        var destory = new DestroyComponent( delay); 
        destory.RemoveTimer += deltaTime ;

        if (!world.Destroy.Entities.Contains(entity))
        {
            world.Destroy.Add(entity, destory);
        }
        else
        {
            var index =  world.Destroy.EntityIndex[entity.Id];

            world.Destroy.Components[index] = destory;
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

    public void Notify(Entity entity,  Vector2[] positions)
    {
        foreach (var observer in _observers)
        {
            observer.UpdateBonusLineDestructors(entity, positions);
        }
    }
}