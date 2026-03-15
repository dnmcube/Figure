using Domain;

namespace GameSystem;

public class CalculateSystem
{
     public Vector2Int PlayngFieldScale { get; private set; }
     public Vector2Int WindowSize { get; private set; }
     public Vector2Int PlayingFieldSize { get; private set; }
     
     public Vector2Int FigureScale { get; private set; }

    
    public CalculateSystem(Vector2Int playngFieldScale, Vector2Int windowSize, Vector2Int playingFieldSize, Vector2Int figureScale)
    {
        PlayngFieldScale = playngFieldScale;
        WindowSize = windowSize;
        PlayingFieldSize = playingFieldSize;
        FigureScale = figureScale;
    }

   
    
    public  Vector2Int PlayngFieldPositionCalc(int x, int y)
    {
        
        int _x = x == 0 ? 0 : (x * PlayngFieldScale.X);
        int _y = y == 0 ? 0 : (y * PlayngFieldScale.Y);

        return new Vector2Int(_x, _y);
    }
    
    public  Vector2 FigurePositionCalc(int x, int y)
    {
        var X_koef = (PlayngFieldScale.X - FigureScale.X) / 2;
        var Y_koef = (PlayngFieldScale.Y - FigureScale.Y) / 2;
        int _x = x == 0 ? X_koef +  0 : (X_koef + x * PlayngFieldScale.X);
        int _y = y == 0 ? Y_koef + 0 : (Y_koef + y * PlayngFieldScale.Y);

        return new Vector2(_x, _y);
    }

    public string FigureParsePositionToKey(int x, int y)
    {
        string s = x.ToString()+ y.ToString();
        return s;
    }
    
    public (int posX, int posY) FigureParseKeyToPosition(string key)
    {
        return (int.Parse(key[0].ToString()), int.Parse(key[1].ToString()));
    }
}