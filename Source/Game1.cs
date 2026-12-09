using System;
using System.Linq;
using Data;
using Graphics;
using GameScreens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Input;
using MonoGame.Extended.Screens;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using Vector3 = Microsoft.Xna.Framework.Vector3;

namespace DungeonCrawlerTest;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private readonly ScreenManager _screenManager;
    private DungeonScreen _dungeonScreen;
    private FirstPersonFloorCamera camera;

    private int mapWidth;
    private int mapHeight;
    private int[] mapCellLiberties;
    private Point playerGridPosition;
    // Rotation in radians, clockwise with North = 0;
    private float playerRotation;

    private float fieldOfView = 72;
    private Matrix viewMatrix, translationMatrix;

    private VertexPositionColor[] triangleVertices;
    private VertexPositionTexture[] quadVertices1;
    private VertexPositionTexture[] quadVertices2;
    private VertexPositionTexture[] quadVertices3;
    private VertexPositionTexture[] quadVertices4;
    private QuadPositionTexture[] quadList;
    private VertexBuffer vertexBuffer;

    private BasicEffect basicEffect;

    private Vector2 _center;
    private Texture2D _wallTexture;
    private Texture2D _floorTexture;
    private QuadPositionTexture[] wallsList;

    private Texture2DAtlas atlas;
    private IndexBuffer indexBuffer;
    private int[] mapCellHeights;
    private int[] mapCellTextures;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.AllowUserResizing = true;
        
        _screenManager = new ScreenManager();
        Components.Add(_screenManager);
    }

    protected override void Initialize()
    {
        mapCellLiberties =
        [
            0, 0, 0, 0, 5, 0, 0, 5, 0,
            6, 14, 14, 10, 9, 0, 6, 13, 0,
            11, 15, 13, 0, 0, 0, 7, 13, 0,
            0, 3, 11, 14, 14, 14, 15, 13, 0,
            0, 0, 0, 7, 15, 11, 11, 11, 10,
            12, 0, 0, 7, 13, 0, 0, 0, 0,
            15, 10, 10, 15, 15, 14, 12, 0, 0,
            9, 0, 0, 7, 15, 11, 11, 10, 10,
            0, 0, 6, 15, 13, 0, 0, 0, 0
        ];

        base.Initialize();

        _dungeonScreen = new DungeonScreen(this);
        _screenManager.ShowScreen(_dungeonScreen);
    }

    protected override void LoadContent()
    {
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif
        
        KeyboardExtended.Update();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        base.Draw(gameTime);
    }

    private void CreateGeometryFromLiberties(int[] cellLiberties, int mapWidth, int mapHeight)
    {
        // Up to 6 faces per cell, two triangles per face, 3 vertice per triangle.
        /**
        var vertexCount = GetTriangleCount() * 3;
        vertexBuffer = new VertexBuffer(GraphicsDevice, VertexPositionTexture.VertexDeclaration, vertexCount, BufferUsage.None); 
        indexBuffer = new IndexBuffer(GraphicsDevice, typeof(short), vertexCount, BufferUsage.None);
        **/
        
        for (var i = 0; i < cellLiberties.Length; i++)
        {
            var tileCenter = new Vector3(i % mapWidth - mapWidth / 2, 0, i / mapHeight - mapHeight / 2);
            var region = atlas.GetRegion(18);
            
            quadList[i * 6] =
                new QuadPositionTexture(
                    Matrix.CreateRotationX(MathF.PI / 2) * Matrix.CreateTranslation(tileCenter  + Vector3.Up * 0.5f),
                    new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV)
                );
            
            // vertexBuffer.SetData(i * 6 * VertexPositionTexture.VertexDeclaration.VertexStride, quadList[i * 6].Vertices, 0, 4, VertexPositionTexture.VertexDeclaration.VertexStride);
            // indexBuffer.SetData(i * 6 * sizeof(short), quadList[i * 6].IndexData, 0, 4);

            region = atlas.GetRegion(0);
            if ((cellLiberties[i] & (int)Direction.North) == 0)
            {
                quadList[i * 6 + 1] =
                    new QuadPositionTexture( 
                        Matrix.CreateRotationY(MathF.PI) * Matrix.CreateTranslation(tileCenter + Vector3.Forward * 0.5f),
                        new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV)
                    );    
                
                // vertexBuffer.SetData((i * 6 + 1) * VertexPositionTexture.VertexDeclaration.VertexStride, quadList[i * 6 + 1].Vertices, 0, 4, VertexPositionTexture.VertexDeclaration.VertexStride);
                // indexBuffer.SetData(i * 6 * sizeof(short), quadList[i * 6 + 1].IndexData, 0, 4);
            }
            else
            {
                quadList[i * 6 + 1] = new QuadPositionTexture();
            }
            
            
            
            if ((cellLiberties[i] & (int)Direction.East) == 0)
            {
                quadList[i * 6 + 2] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationY(MathF.PI / 2) * Matrix.CreateTranslation(tileCenter + Vector3.Right * 0.5f),
                        new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV)
                    );
                
                // vertexBuffer.SetData((i * 6 + 2) * VertexPositionTexture.VertexDeclaration.VertexStride, quadList[i * 6 + 2].Vertices, 0, 4, VertexPositionTexture.VertexDeclaration.VertexStride);
                // indexBuffer.SetData(i * 6 * sizeof(short), quadList[i * 6 + 2].IndexData, 0, 4);
            }
            else
            {
                quadList[i * 6 + 2] = new QuadPositionTexture();
            }

            if ((cellLiberties[i] & (int)Direction.South) == 0)
            {
                quadList[i * 6 + 3] =
                    new QuadPositionTexture(
                        Matrix.CreateTranslation(tileCenter + Vector3.Backward * 0.5f),
                        new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV)
                    );
                
                // vertexBuffer.SetData((i * 6 + 3) * VertexPositionTexture.VertexDeclaration.VertexStride, quadList[i * 6 + 3].Vertices, 0, 4, VertexPositionTexture.VertexDeclaration.VertexStride);
                // indexBuffer.SetData(i * 6 * sizeof(short), quadList[i * 6 + 3].IndexData, 0, 4);
            }
            else
            {
                quadList[i * 6 + 3] = new QuadPositionTexture();
            }

            if ((cellLiberties[i] & (int)Direction.West) == 0)
            {
                quadList[i * 6 + 4] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationY(-MathF.PI / 2) *
                        Matrix.CreateTranslation(tileCenter + Vector3.Left * 0.5f),
                        new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV)
                    );
                
                // vertexBuffer.SetData((i * 6 + 4) * VertexPositionTexture.VertexDeclaration.VertexStride, quadList[i * 6 + 4].Vertices, 0, 4, VertexPositionTexture.VertexDeclaration.VertexStride);
                // indexBuffer.SetData(i * 6 * sizeof(short), quadList[i * 6 + 4].IndexData, 0, 4);
            }
            else
            {
                quadList[i * 6 + 4] = new QuadPositionTexture();
            }

            quadList[i * 6 + 5] =
                new QuadPositionTexture(
                    Matrix.CreateRotationX(-MathF.PI / 2) * Matrix.CreateTranslation(tileCenter + Vector3.Down * 0.5f),
                    new Vector4(region.LeftUV, region.TopUV, region.RightUV, region.BottomUV)
                );
            
            // vertexBuffer.SetData((i * 6 + 5) * VertexPositionTexture.VertexDeclaration.VertexStride, quadList[i * 6 + 5].Vertices, 0, 4, VertexPositionTexture.VertexDeclaration.VertexStride);
            // indexBuffer.SetData(i * 6 * sizeof(short), quadList[i * 6 + 5].IndexData, 0, 4);

            /**
            var indices = quadList.SelectMany((quad) =>
            {
                if (quad.IndexData is not null && quad.IndexData.Length > 0)
                {
                    return quad.IndexData;
                }

                return [];
            }).ToArray();
            indexBuffer.SetData(indices);
            GraphicsDevice.Indices = indexBuffer;
            
            var vertices = quadList.SelectMany((quad) =>
            {
                if (quad.Vertices is not null && quad.Vertices.Length > 0) {
                    return quad.Vertices;
                }

                return [];
            }).ToArray();
            vertexBuffer.SetData(vertices);
            GraphicsDevice.SetVertexBuffer(vertexBuffer);
            **/
        }
    }

    private int GetTriangleCount()
    {
        return mapCellLiberties.Aggregate(0, (acc, liberties) => acc + (liberties ^ (int)Direction.North) + (liberties ^ (int)Direction.East) / 2 + (liberties ^ (int)Direction.South) / 4 + (liberties ^ (int)Direction.West) / 8) * 2;
    }
}
