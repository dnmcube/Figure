namespace Domain;

public record struct FigureComponent
{
    public FigureType FigureType;
    public FigureComponent(FigureType figureType )
    {
        FigureType = figureType;
    }
}