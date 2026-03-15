namespace Domain;

public record struct BoardComponent
{
    public BoardFieldComponent[][] BoardField;
    public Entity?[][] EntityOnBoard;
    
    public  Vector2 CellSize { get;  }

    // public float CellOffsetX => CellSize.X / 2 /2;
    //
    // public float CellOffsetY => CellSize.Y / 2 /2;

    public BoardComponent(int cellSizeX, int cellSizeY)
    {
        CellSize = new Vector2(cellSizeX, cellSizeY);
    }
    
}