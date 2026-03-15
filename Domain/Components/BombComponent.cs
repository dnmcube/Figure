namespace Domain;

public record struct BombComponent
{
    public float Timer;
    public float Delay;

    public BombComponent(float delay = 0.25f)
    {
        Delay = delay;
        Timer = 0f;
    }
}
    
