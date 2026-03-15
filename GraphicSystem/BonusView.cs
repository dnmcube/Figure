using Domain;
using SFML.Graphics;
using SFML.System;

namespace GraphicSystem;

public class BonusView
{
    
    public RectangleShape BonusFigure(int entityId, BonusType bonusType, RectangleShape figures, Vector2 scale, Vector2 position)
    {
        var fig = figures;
        fig.Size = new Vector2f(scale.X, scale.Y);
        fig.Position = new Vector2f(position.X  , position.Y );
        
        switch (bonusType)
        {
            case BonusType.Bomb:
            { 
                fig.OutlineThickness = -10f;
                break;
            }
            
            case BonusType.Line:
            {
               
                fig.OutlineThickness = -5f;
                // fig.Size = new Vector2f(80, 50);
                // fig.Position = new Vector2f(fig.Position.X - 15, fig.Position.Y);
                fig.OutlineColor = Color.Black;
                // Figures[entityId].Shape = fig;

                break;
            }
        }
       return fig;
    }
}