using Domain;

namespace GameSystem;

public  class GravitySystem : ISystem
{

    public void Update(World world, float deltaTime)
    {

        if (world.GameState == GameState.Gravity)
        {
            for (int i = 0; i < world.BoardSize.X; i++)
            {
                var writeY = world.BoardSize.Y - 1;

                for (int j = world.BoardSize.Y - 1; j >= 0 ; j--)
                {
                     var entity = world.BoardComponent.EntityOnBoard[i][j];
                    if (entity != null)
                    {
                        if (j != writeY)
                        {
                            world.BoardComponent.EntityOnBoard[i][writeY] = entity;
                            world.BoardComponent.EntityOnBoard[i][j] = null;

                            var index = world.Positions.EntityIndex[entity.Value.Id];
                            var pos = world.Positions.Components[index];

                            var scale = world.Scale.Components[index];
                            

                            pos.WorldPosition.Y = world.BoardComponent.BoardField[i][writeY].FieldCenter.Y - scale.Scale.Y / 2;
                            pos.WorldPosition.X = world.BoardComponent.BoardField[i][writeY].FieldCenter.X - scale.Scale.X / 2;
                           
                            
                            pos.OnBoardPosition = new Vector2Int(world.BoardComponent.BoardField[i][writeY].X,world.BoardComponent.BoardField[i][writeY].Y);
                            
                            world.Animation.Add(entity.Value, new AnimateComponent(pos));
                        }

                        writeY--;
                    }
                }
            }


            world.GameState = GameState.Spawning;
            
        }

    }

   

  
}