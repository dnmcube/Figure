namespace Domain;

public struct BonusComponent
{
    public BonusType BonusType;
    
    
    public BonusComponent(BonusType bonusType)
    {
        this.BonusType = bonusType;
    }
}