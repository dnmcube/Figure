using Domain;

namespace GameSystem;

public class CreateBonusSystem:ISystem, IFigureChangeSystem
{
    
    private List<IObserver> _observers = new();
    
    public void Update(World world, float deltaTime)
    {
       

            for (int i = world.BonusCreateRequest.Entities.Count-1; i >=0 ; i--)
            {
                var bonusCreateRequest = world.BonusCreateRequest.Components[i];
               
                var bonusEntity = world.BonusCreateRequest.Entities[i];
                
                var indexEntity = world.Positions.EntityIndex[bonusEntity.Id];
                var position = world.Positions.Components[indexEntity];
                var scale = world.Scale.Components[indexEntity];

                var centerPosition =
                    world.BoardComponent.BoardField[position.OnBoardPosition.X][position.OnBoardPosition.Y];
                
                if (bonusCreateRequest.BonusType == BonusType.Bomb)
                {
                    scale.Scale.X = 30;
                    scale.Scale.Y = 30;
                    world.Scale.Components[indexEntity] = scale;
                   
                    position.WorldPosition.X =  centerPosition.FieldCenter.X - scale.Scale.X / 2;
                    position.WorldPosition.Y = centerPosition.FieldCenter.Y - scale.Scale.Y / 2;
                    world.Positions.Components[indexEntity] = position;
                }
                
                if (bonusCreateRequest.BonusType == BonusType.Line)
                {
                    if (bonusCreateRequest.LineType == LineType.Horizontal)
                    {
                        scale.Scale.X = 80;
                        scale.Scale.Y = 50;
                        position.WorldPosition.X = centerPosition.FieldCenter.X - scale.Scale.X / 2;
                        position.WorldPosition.Y = centerPosition.FieldCenter.Y - scale.Scale.Y / 2;
                    }
                    
                    if (bonusCreateRequest.LineType == LineType.Vertical)
                    {
                        scale.Scale.X = 50;
                        scale.Scale.Y = 80;
                        position.WorldPosition.X = centerPosition.FieldCenter.X - scale.Scale.X / 2;
                        position.WorldPosition.Y = centerPosition.FieldCenter.Y - scale.Scale.Y / 2;
                    }

                    world.Scale.Components[indexEntity] = scale;
                    world.Positions.Components[indexEntity] = position;
                }


                CheckAndAddBonus(world, bonusEntity, bonusCreateRequest.BonusType, bonusCreateRequest.LineType);
                Notify(bonusEntity.Id, bonusCreateRequest.BonusType, new Vector2(scale.Scale.X , scale.Scale.Y), position.WorldPosition);
                
                world.BonusCreateRequest.Remove(bonusEntity);
            }
            
            world.BonusCreateRequest.Clear();
    }
    
    private void CheckAndAddBonus(World world, Entity bonus, BonusType bonusType, LineType lineType)
    {
        switch (bonusType)
        {
            case BonusType.Bomb:
            {
                world.BonusBomb.Add(bonus, new BonusBombTag());   
                break;
            }
            case BonusType.Line:
            {
                world.BonusLine.Add(bonus, new BonusLineTag(lineType));   
                break;
            }
        }
        
        bool hasBonus = world.Bonus.Entities.Contains(bonus);
        if(!hasBonus )
        {
            world.Bonus.Add(bonus, new BonusComponent(bonusType));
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

    public void Notify(int entityId, BonusType bonusType, Vector2 scale, Vector2 position)
    {
        foreach (var observer in _observers)
        {
            observer.BonusFigure(entityId, bonusType, scale, position);
        }
    }
}