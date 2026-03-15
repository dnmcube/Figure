using System.Security.Cryptography;
using Domain;
using SFML.Graphics;
using SFML.System;


namespace GraphicSystem;

public  class GameObject
{
    
    public  RectangleShape CreateSquere(Vector2f position, Vector2f scale, SFML.Graphics.Color? fillColor = null)
    {
        RectangleShape square = new RectangleShape(new Vector2f(scale.X, scale.Y));
        square.FillColor = fillColor ?? SFML.Graphics.Color.Transparent;
        square.OutlineColor = SFML.Graphics.Color.Black;
        square.OutlineThickness = -1f;
        
        square.Position = position;
        
        return square;
    }

    public  Sprite SpriteCreate(Vector2f position, Vector2f scale)
    { 
        
        Texture texture = new Texture("player.png");
        Sprite sprite = new Sprite(texture);
        sprite.Scale = scale;
        sprite.Position = position;
        
        return sprite;
    }


    public (RectangleShape,RectangleShape) Line(float width, float height, Vector2f pos)
    {
        var top = new RectangleShape(new Vector2f(width, 10));
        top.Position = new Vector2f(pos.X, pos.Y);
        top.FillColor = Color.Yellow;

        var left = new RectangleShape(new Vector2f(10, height));
        left.Position = new Vector2f(pos.X, pos.Y);
        left.FillColor = Color.Yellow;
        return (top, left);
    }
    
    
    public Color GetVizualType(FigureType color)
    {
        switch (color)
        {
            case FigureType.Apple : return Color.Blue;
            case FigureType.Melon : return Color.Cyan;
            case FigureType.Pear : return Color.Magenta;
            case FigureType.Watermelon : return Color.Green;
            case FigureType.Qarnet : return Color.Red;
            default: throw new ApplicationException($"{color} такой фигуры нету");
        }
    }

  
}