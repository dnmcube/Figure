using Domain;
using SFML.Graphics;
using SFML.System;

namespace GraphicSystem;

public class Position
{
    
    public RectangleShape UpdateFigurePosition(int entityId, Vector2 position, RectangleShape figure)
    {
        var fig = figure;
        fig.Position = new Vector2f(position.X, position.Y);
        
        // if (fig.Size.X == 80)
        // {
            fig.Position = new Vector2f(position.X, position.Y);
        // }
        
        return fig;
    }
}