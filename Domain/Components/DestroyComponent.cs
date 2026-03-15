namespace Domain;

public class DestroyComponent
{
    public float RemoveTimer { get; set; }
    public float Delay { get; set; }

    public DestroyComponent(float delay)
    {
        Delay = delay;
    }
}