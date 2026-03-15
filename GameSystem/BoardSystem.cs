
using Domain;

namespace GameSystem;

public class BoardSystem:IBoardSystem
{

    private List<IObserver> _observers = new();
    
   

    public  void CreateBoard(World world)
    {
        
        
        int x = world.BoardSize.X;
        int y =  world.BoardSize.Y;
       
        
        world.BoardComponent.BoardField = new BoardFieldComponent[x][];
        world.BoardComponent.EntityOnBoard = new Entity?[x][];
        
        for (int i = 0; i < world.BoardComponent.BoardField.Length; i++)
        {
            world.BoardComponent.BoardField[i] = new BoardFieldComponent[y];
            world.BoardComponent.EntityOnBoard[i] = new Entity?[y];
        }
        
        for (int i = 0; i < x; i++)
        for (int j = 0; j < y; j++)
        {
           var fieldComponent =   new BoardFieldComponent();
           fieldComponent.X = i;
           fieldComponent.Y = j;
           fieldComponent.FieldCenter = GetFieldCenter(world, i, j);
           
           fieldComponent.WorldPosition = new Vector2 (i == 0 ? 0 : (i * world.BoardComponent.CellSize.X), j == 0 ? 0 : j * world.BoardComponent.CellSize.Y);
              
           world.BoardComponent.BoardField[i][j] = fieldComponent;
           
           Notify(new Vector2Int(i,j), fieldComponent.WorldPosition, world.BoardComponent.CellSize);
        }
        
      
    }


    private  Vector2 GetFieldCenter(World world, int posX, int posY)
    {
        var cX = (world.BoardComponent.CellSize.X * (posX)) ;// + cellOffsetX;
        var cY = (world.BoardComponent.CellSize.Y * (posY)) ;// + cellOffsetX;

        cX += (world.BoardComponent.CellSize.X / 2);
        cY += (world.BoardComponent.CellSize.Y / 2);
        
        return new Vector2(cX, cY);
    }

    public void Subscribe(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(Vector2Int index, Vector2 position, Vector2 scale)
    {
        foreach (var observer in _observers)
        {
            observer.UpdateBoardFieldData(index, position, scale);
        }
    }
}