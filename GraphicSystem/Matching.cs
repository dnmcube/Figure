using SFML.Graphics;

namespace GraphicSystem;

public class Matching
{
    
    
    public RectangleShape UpdateMatchFieldData(RectangleShape shape)
    {
        shape.OutlineColor = Color.Black;
        shape.OutlineThickness = 10;

        return shape;
    }
}