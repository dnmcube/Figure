
using Domain;

namespace Domain;

public struct ScaleComponent
{
    public Vector2 Scale;
    public ScaleComponent(int x, int y)
    {
        this.Scale = new Vector2(x, y);
    }
}