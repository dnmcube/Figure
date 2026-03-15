namespace Domain;

public record struct BonusLineTag
{
    public LineType LineType;

    public BonusLineTag(LineType lineType)
    {
        LineType = lineType;
    }
}