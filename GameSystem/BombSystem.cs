using Domain;

namespace GameSystem;

public class BombSystem:ISystem
{
    public void Update(World world, float deltaTime)
    {
        for (int i = world.Bomb.Entities.Count - 1; i >= 0; i--)
        {
           var entityBomb = world.Bomb.Entities[i]; 
           var bombComponent = world.Bomb.Components[i]; 
           
           bombComponent.Timer += deltaTime;
           if (bombComponent.Timer < bombComponent.Delay)
           {
               world.Bomb.Components[i] = bombComponent;
               continue;
           }
           
           var positionIndex = world.Positions.EntityIndex[entityBomb.Id];
           var position = world.Positions.Components[positionIndex];

           var x = position.OnBoardPosition.X;
           var y = position.OnBoardPosition.Y;

          
           
           int iter = 0;
           for (int dx = -1; dx <= 1; dx++)
           {
               for (int dy = -1; dy <= 1; dy++)
               {
                   int nx = x + dx;
                   int ny = y + dy;

                  
                   if (nx < 0 || nx >= world.BoardSize.X) continue;
                   if (ny < 0 || ny >= world.BoardSize.Y) continue;

                   var entity = world.BoardComponent.EntityOnBoard[nx][ny];

                   if (entity != null)
                   {
                       DestroyEntityAdd(world, entity.Value, 0.1f * iter, deltaTime);
                       iter++;
                   }
               }
           }
           
           world.Bomb.Remove(entityBomb);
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
    
}