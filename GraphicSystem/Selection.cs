using SFML.Graphics;

namespace GraphicSystem;

public class Selection
{
    
    
    public RectangleShape SelectedEntity(int entityId, bool isSelect, float outlineThickness, RectangleShape figure)
    {
       
        figure.OutlineColor = SFML.Graphics.Color.Black;

        if (isSelect)
        {

            figure.OutlineThickness = outlineThickness;
        }
        else
        {
            figure.OutlineThickness = -1;
        }

        return figure;
    }
}