using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Graphics;

public class TextureAtlas
{
    private Texture2D _texture;

    public Texture2D Texture => _texture;
    
    private Point _frameSize;
    private Point _gridSize;

    public TextureAtlas(Texture2D texture, Point frameSize)
    {
        _texture = texture;
        _frameSize = frameSize;
        _gridSize = new Point(texture.Width / frameSize.X, texture.Height / frameSize.Y);
    }

    public Vector4 GetUVBounds(int id)
    {
        var column = id % _gridSize.X;
        var row = id / _gridSize.X;
        
        return new Vector4(
            (float)column * _frameSize.X / _texture.Width,
            (float)row * _frameSize.Y / _texture.Height,
            (float)(column + 1) * _frameSize.X /_texture.Width,
            (float)(row + 1) * _frameSize.Y / _texture.Height
            );
    }
}