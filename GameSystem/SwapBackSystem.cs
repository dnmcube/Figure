using Domain;

namespace GameSystem;

public class SwapBackSystem:ISystem
{
    public void Update(World world, float deltaTime)
    {
        if (world.GameState == GameState.SwapBack)
        {
            if (world.SwapBackEventComponent.Events.Count > 0)
            {
                for (int i = 0; i < world.SwapBackEventComponent.Events.Count; i++)
                {
                    var firstEntity = world.SwapBackEventComponent.Events[i].First;
                    var secondEntity = world.SwapBackEventComponent.Events[i].Second;
                    
                    var firstEntityIndex = world.Scale.EntityIndex[firstEntity.Id];
                    var secondEntityIndex = world.Scale.EntityIndex[secondEntity.Id];

                    var firstScale = world.Scale.Components[firstEntityIndex];
                    var secondScale = world.Scale.Components[secondEntityIndex];

                    var firstCell = world.SwapBackEventComponent.Events[i].FirstCell;
                    var secondCell = world.SwapBackEventComponent.Events[i].SecondCell;

                    
                    var firstPosition = world.Positions.Get(firstEntity);
                    var secondPosition = world.Positions.Get(secondEntity);

                    world.BoardComponent.EntityOnBoard[firstCell.X][firstCell.Y] = firstEntity;
                    world.BoardComponent.EntityOnBoard[secondCell.X][secondCell.Y] = secondEntity ;

                    
                    (secondPosition.Component, firstPosition.Component) =
                        (firstPosition.Component, secondPosition.Component);
                    
                    
                    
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

                    world.Animation.Add(firstEntity, new AnimateComponent(firstPosition.Component));
                    world.Animation.Add(secondEntity, new AnimateComponent(secondPosition.Component));
                }
                
                world.SwapBackEventComponent.Events.Clear();
                world.GameState = GameState.Animation;
            }
            else
            {
                world.GameState = GameState.Idle;
            }
        }
    }
    
   
}