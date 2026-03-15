using Domain;

namespace GameSystem;

public class BonusSystemActivate : ISystem
{
    public void Update(World world, float deltaTime)
    {
        for (int i = world.BonusActivateRequest.Entities.Count - 1; i >= 0 ; i--)
        {
            var entityRequest = world.BonusActivateRequest.Entities[i];
            
            var indexBonus = world.Bonus.EntityIndex[entityRequest.Id];

            var entityBonus = world.Bonus.Entities[indexBonus];
            var bonusType = world.Bonus.Components[indexBonus].BonusType;

            switch (bonusType)
            {
                case BonusType.Line:
                {
                    var indexBonusLine = world.BonusLine.EntityIndex[entityBonus.Id];
                    var entityBonusLine = world.BonusLine.Entities[indexBonusLine];

                    var lineType = world.BonusLine.Components[indexBonusLine].LineType;

                     // var positionEntity = world.Positions.EntityIndex[entityBonusLine.Id];
                     var positionIndex = world.Positions.EntityIndex[entityBonusLine.Id];
                     var posititon = world.Positions.Components[positionIndex];
                  
                    // if(lineType == LineType.Horizontal)
                         world.LineWave.Add(entityBonus, new LineWaveComponent( lineType,  posititon.OnBoardPosition, posititon.WorldPosition));
                  
                    world.BonusLine.Remove(entityBonusLine);
                    // DestroyEntityAdd(world, entityBonus,  0, deltaTime);
                    break;
                }
                case BonusType.Bomb:
                {
                    world.Bomb.Add(entityBonus, new BombComponent());
                    break;
                }
            }
            
            world.Bonus.Remove(entityBonus);
            world.BonusActivateRequest.Remove(entityRequest);
        }
        
      
        
    }

    private void DestroyEntityAdd(World world, Entity entity, float delay, float deltaTime)
    {
        var destory = new DestroyComponent( delay); 
        destory.RemoveTimer = deltaTime * destory.Delay;
                
        if(!world.Destroy.Entities.Contains(entity))
            world.Destroy.Add(entity, destory);
    }
}
