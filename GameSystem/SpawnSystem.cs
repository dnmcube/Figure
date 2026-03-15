using System.Drawing;
using Domain;

namespace GameSystem;

public class SpawnSystem:ISystem, ISpawnSystem
{
    private List<IObserver> _observers = new();
    private bool firstSpawn = true;
    public Vector2Int FigureScale { get; private set; } = new Vector2Int(50,50);

    public void Update(World world, float deltaTime)
    {
      
        if (world.GameState == GameState.Spawning)
        {
            Random random = new Random();
            var figureTypes = Enum.GetValues<FigureType>();
            
            for (int boardPosX = 0; boardPosX < world.BoardSize.X; boardPosX++)
            {
                var rowCount = world.BoardSize.Y - world.BoardComponent.EntityOnBoard[boardPosX].Where(x => x != null).Count();
                for (int j = 0; j < rowCount; )
                {
                    int? id = null;
                    while (true)
                    {
                         id = random.Next(1, 65);
                        bool duplicateExists = world.BoardComponent.EntityOnBoard.Any(e => e
                            .Any(x => x.HasValue && x.Value.Id == id));

                        if (duplicateExists)
                            continue;
                        
                        break;
                    }



                    var entity = new Entity((int)id);
                    var figureType = figureTypes[random.Next(0, figureTypes.Length)];

                    if (world.BoardComponent.EntityOnBoard[boardPosX][j] == null)
                    {
                        world.BoardComponent.EntityOnBoard[boardPosX][j] = entity;
                        FigureTypeAdd(world, entity, figureType);
                        var scaleComponent = ScaleAdd(world, entity);

                        var onBoardPos = new Vector2Int(boardPosX, j);
                        var worldX = world.BoardComponent.BoardField[boardPosX][0].FieldCenter.X - scaleComponent.Scale.X / 2;

                        var positionComponent = PositionAdd(world, entity, worldX, onBoardPos);
                
                        Notify(entity.Id, positionComponent.WorldPosition, scaleComponent.Scale, figureType);

                        positionComponent.WorldPosition = world.BoardComponent.BoardField[boardPosX][j].FieldCenter;
                        positionComponent.WorldPosition.X -= scaleComponent.Scale.X / 2;
                        positionComponent.WorldPosition.Y -= scaleComponent.Scale.X / 2;
                        world.Animation.Add(entity, new AnimateComponent(positionComponent));
                    }

                    j++;

                }
            }

           
            world.GameState = GameState.Animation;

        }
    }

    private void FigureTypeAdd(World world, Entity entity, FigureType figureType)
    {
        world.Figures.Add(entity, new FigureComponent(figureType ));
    }
    
    private PositionComponent PositionAdd(World world, Entity entity, float worldX, Vector2Int onBoardPos)
    {
        var positionComponent = new PositionComponent(new Vector2( worldX, -100), onBoardPos);
        world.Positions.Add(entity, positionComponent);
        return positionComponent;
    }
    
    private ScaleComponent ScaleAdd(World world,Entity entity)
    {
        var scaleComponent = new ScaleComponent(FigureScale.X, FigureScale.Y);
        world.Scale.Add(entity, scaleComponent);
        return scaleComponent;
    }
    
    
    
   


    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(int entityId, Vector2 position, Vector2 scale, FigureType type)
    {
        foreach (var observer in _observers)
        {
            observer.UpdateSpawnData(entityId, position, scale, type);
        }
    }
}