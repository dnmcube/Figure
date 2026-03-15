namespace Domain;

public record struct LineWaveComponent
{

    public Vector2Int FirstDestructorCell;
    public Vector2Int SecondDestructorCell;
    public Vector2 FirstWorldPosition;
    public Vector2 SecondWorldPosition;
    

    public LineType LineType;
    // public int Direction; 
    public float Timer;
    public float StepTimer;
    public float StepDelay = 0.05f;
    
    public LineWaveComponent(  LineType lineType, Vector2Int destructorCell, Vector2 worldPosition)
    {
        LineType = lineType;
        FirstDestructorCell = destructorCell;
        SecondDestructorCell = destructorCell;

        FirstWorldPosition = worldPosition;
        SecondWorldPosition = worldPosition;
    }
}