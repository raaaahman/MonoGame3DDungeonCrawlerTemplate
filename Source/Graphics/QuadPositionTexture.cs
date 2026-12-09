using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Graphics;

namespace Graphics;

public struct QuadPositionTexture
{
    private VertexPositionTexture[] _vertices;
    public VertexPositionTexture[] Vertices => _vertices;

    public readonly int VerticesCount => _vertices?.Length ?? 0;

    
    public readonly PrimitiveType PrimitiveType = PrimitiveType.TriangleList;
    public readonly int PrimitiveCount = 2;

    public readonly int[] IndexData = [0,1,2,2,3,0];
    
    private Matrix _localToWorldTransform;

    /// <summary>
    /// Matrix representing the world rotation, scale and translation of the current quad.
    /// Used to transform the quad coordinates to world coordinates.
    /// </summary>
    public Matrix LocalToWorldTransform
    {
        get => _localToWorldTransform;
        set
        {
            _localToWorldTransform = value;
            UpdateVertices(_localToWorldTransform, _textureBounds);
        }
    }
    
    private Vector4 _textureBounds;

    /// <summary>
    /// UV coordinates of the displayed region of the texture atlas, as a ratio of the texture atlas size.
    /// (0,0) is the top left of the texture and (1,1) is the bottom right of the texture atlas.
    /// X is the left value of the displayed region.
    /// Y is the top value of the displayed region.
    /// Z is the right value of the displayed region.
    /// W is the bottom value of the displayed region.
    /// (X,Y) is the top left of the displayed region.
    /// (Z,Y) is the top right of the displayed region.
    /// (X,W) is the bottom left of the displayed region/
    /// (Z,W) is the bottom right of the displayed region.
    /// </summary>
    public Vector4 TextureBounds
    {
        get => _textureBounds;
        set
        {
            _textureBounds = value;
            UpdateVertices(_localToWorldTransform, _textureBounds);
        }
    }
    

    public QuadPositionTexture(Matrix localToWorldTransform, Vector4 textureBounds)
    {
        _vertices = new VertexPositionTexture[4];
        
        _localToWorldTransform = localToWorldTransform;
        _textureBounds = textureBounds;
        
        UpdateVertices(_localToWorldTransform, _textureBounds);
    }

    public QuadPositionTexture(Matrix localToWorldTransform, Texture2DRegion region) : this(
        localToWorldTransform,
        new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV))
    {
    }

    private void UpdateVertices(Matrix localToWorldTransform, Vector4 textureBounds)
    {
        _vertices[0].Position = localToWorldTransform.Translation + Vector3.Normalize(localToWorldTransform.Left) * 0.5f + Vector3.Normalize(localToWorldTransform.Up) * 0.5f;
        _vertices[0].TextureCoordinate = new Vector2(textureBounds.X, textureBounds.Y);
        _vertices[1].Position = localToWorldTransform.Translation + Vector3.Normalize(localToWorldTransform.Right) * 0.5f + Vector3.Normalize(localToWorldTransform.Up) * 0.5f;
        _vertices[1].TextureCoordinate = new Vector2(textureBounds.Z, textureBounds.Y);
        _vertices[2].Position = localToWorldTransform.Translation + Vector3.Normalize(localToWorldTransform.Right) * 0.5f + Vector3.Normalize(localToWorldTransform.Down) * 0.5f;
        _vertices[2].TextureCoordinate = new Vector2(textureBounds.Z, textureBounds.W);
        _vertices[3].Position = localToWorldTransform.Translation + Vector3.Normalize(localToWorldTransform.Left) * 0.5f + Vector3.Normalize(localToWorldTransform.Down) * 0.5f;
        _vertices[3].TextureCoordinate = new Vector2(textureBounds.X, textureBounds.W);
    }
}