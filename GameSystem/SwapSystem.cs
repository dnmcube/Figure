using Domain;

namespace GameSystem;

public class SwapSystem:ISystem, ISwapSystem
{
    private List<IObserver> _observers = new();

    public void Update(World world, float deltaTime)
    {
        if (world.GameState == GameState.Swap)
        {
            for (int i = 0; i < world.SwapEventComponent.Events.Count; i++)
            {
                var firstEntity = world.SwapEventComponent.Events[i].First;
                var secondEntity = world.SwapEventComponent.Events[i].Second;

                var firstEntityIndex = world.Scale.EntityIndex[firstEntity.Id];
                var secondEntityIndex = world.Scale.EntityIndex[secondEntity.Id];

                var firstScale = world.Scale.Components[firstEntityIndex];
                var secondScale = world.Scale.Components[secondEntityIndex];
                
                var firstCell = world.SwapEventComponent.Events[i].FirstCell;
                var secondCell = world.SwapEventComponent.Events[i].SecondCell;
                
                world.SwapBackEventComponent.Add(new SwapBackEventComponent(firstEntity,secondEntity, firstCell,secondCell ));
                

                var firstPosition = world.Positions.Get(firstEntity);
                var secondPosition = world.Positions.Get(secondEntity);
                

                world.BoardComponent.EntityOnBoard[firstCell.X][firstCell.Y] = secondEntity;
                world.BoardComponent.EntityOnBoard[secondCell.X][secondCell.Y] = firstEntity;
                    
                
                (secondPosition.Component, firstPosition.Component) = (firstPosition.Component, secondPosition.Component);

                firstPosition.Component.WorldPosition.X =
                    world.BoardComponent.BoardField[firstPosition.Component.OnBoardPosition.X][
                        firstPosition.Component.OnBoardPosition.Y].FieldCenter.X - firstScale.Scale.X / 2; 
                firstPosition.Component.WorldPosition.Y =
                    world.BoardComponent.BoardField[firstPosition.Component.OnBoardPosition.X][
                        firstPosition.Component.OnBoardPosition.Y].FieldCenter.Y - firstScale.Scale.Y / 2; 
                
                
                
                secondPosition.Component.WorldPosition.X =
                    world.BoardComponent.BoardField[secondPosition.Component.OnBoardPosition.X][
                        secondPosition.Component.OnBoardPosition.Y].FieldCenter.X - secondScale.Scale.X / 2; 
                secondPosition.Component.WorldPosition.Y =
                    world.BoardComponent.BoardField[secondPosition.Component.OnBoardPosition.X][
                        secondPosition.Component.OnBoardPosition.Y].FieldCenter.Y - secondScale.Scale.Y / 2; 
                
                
                world.Animation.Add(firstEntity,  new AnimateComponent(firstPosition.Component));
                world.Animation.Add(secondEntity,  new AnimateComponent(secondPosition.Component));

            }

            world.SwapEventComponent.Events.Clear();
            world.GameState = GameState.Animation;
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

    public void Notify(int entityId, Vector2 position)
    {
        foreach (var observer in _observers)
        {
            observer.UpdatePositionData(entityId, position);
        }
    }
}