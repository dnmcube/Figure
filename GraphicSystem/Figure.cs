using SFML.Graphics;

namespace GraphicSystem;

public class Figure
{
   public Figure(RectangleShape shape)
   {
      Shape = shape;
   }
   public RectangleShape Shape { get; set; }
   
}