namespace Domain;

public record struct BonusCreateRequest(BonusType BonusType, LineType LineType)
{
    public BonusType BonusType = BonusType;
    public LineType LineType = LineType;
}
