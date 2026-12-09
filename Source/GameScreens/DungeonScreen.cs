using System;
using Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Input;
using MonoGame.Extended.Screens;
using MonoGame.Extended.ViewportAdapters;

namespace GameScreens;

public class DungeonScreen(Game game) : GameScreen(game)
{
    private FirstPersonFloorCamera _camera;
    private int _mapWidth;
    private int _mapHeight;
    private int[] _mapCellTextures;
    private int[] _mapCellHeights;
    private Point _playerGridPosition;
    private float _playerRotation;
    private QuadPositionTexture[] _quadList;
    private BasicEffect _effect;
    private Texture2DAtlas _textureAtlas;

    public override void LoadContent()
    {
        base.LoadContent();
        
        LoadMapData();
        LoadTextures();
        CreateGeometryFromHeights();
    }

    public override void Initialize()
    {
        Console.WriteLine("Initialized");
        CreateCamera();
        CreateEffect();
    }

    public override void Update(GameTime gameTime)
    {
        ReadDirectionalInputs();
    }

    public override void Draw(GameTime gameTime)
    {
        UpdateGraphicsDevice();
        UpdateEffect();
        DrawMap();
    }

    private void CreateCamera()
    {
        _camera = new FirstPersonFloorCamera(new BoxingViewportAdapter(Game.Window, GraphicsDevice, 320, 200));
        _camera.Position = Vector3.Zero;
        _camera.LookAt(Vector3.Left);
    }

    private void LoadMapData()
    {
        _mapWidth = 9;
        _mapHeight = 9;
        _mapCellTextures =
        [
            00, 00, 00, 00, 17, 00, 00, 17, 00,
            17, 17, 17, 17, 17, 00, 17, 17, 00,
            17, 17, 17, 00, 00, 00, 17, 17, 00,
            00, 17, 17, 17, 17, 17, 17, 17, 00,
            00, 00, 00, 17, 17, 17, 17, 17, 17,
            17, 00, 00, 17, 17, 00, 00, 00, 00,
            17, 17, 17, 17, 17, 17, 17, 00, 00,
            17, 00, 00, 17, 17, 17, 17, 17, 17,
            00, 00, 17, 17, 17, 00, 00, 00, 00
        ];
        _mapCellHeights =
        [
            1, 1, 1, 1, 0, 1, 1, 0, 1,
            0, 0, 0, 0, 0, 1, 0, 0, 1,
            0, 0, 0, 1, 1, 1, 0, 0, 1,
            1, 0, 0, 0, 0, 0, 0, 0, 1,
            1, 1, 1, 0, 0, 0, 0, 0, 0,
            0, 1, 1, 0, 0, 1, 1, 1, 1,
            0, 0, 0, 0, 0, 0, 0, 1, 1,
            0, 1, 1, 0, 0, 0, 0, 0, 0,
            1, 1, 0, 0, 0, 1, 1, 1, 1
        ];

        _quadList = new QuadPositionTexture[_mapCellHeights.Length * 6];
        
        _playerGridPosition = new(4, 4);
        _playerRotation = 0;
    }

    private void LoadTextures()
    {
        var textures = Content.Load<Texture2D>("Textures/Atlas");
        _textureAtlas = Texture2DAtlas.Create("Atlas/Textures", textures, 64, 64);
    }

    private void CreateEffect()
    {
        _effect = new BasicEffect(Game.GraphicsDevice);
        _effect.CurrentTechnique = _effect.Techniques["Basic_basicEffect_VertexColor"];

        _effect.World = Matrix.Identity;

        _effect.AmbientLightColor = new Vector3(0.1f, 0.1f, 0.1f);
        _effect.DiffuseColor = new Vector3(1.0f, 1.0f, 1.0f);
        _effect.SpecularColor = new Vector3(0.25f, 0.25f, 0.25f);
        _effect.SpecularPower = 5.0f;
        _effect.Alpha = 1.0f;

        _effect.VertexColorEnabled = false;

        _effect.EnableDefaultLighting();
    }

    private void CreateGeometryFromHeights()
    {
        for (var i = 0; i < _mapCellHeights.Length; i++)
        {
            var tileCenter = new Vector3(i % _mapWidth - _mapWidth / 2, 0, i / _mapHeight - _mapHeight / 2);
            if (_mapCellHeights[i] == 0)
            {
                var region = _textureAtlas.GetRegion(_mapCellTextures[i]);

                _quadList[i * 4] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationX(MathF.PI / 2) * Matrix.CreateTranslation(tileCenter + Vector3.Up * 0.5f),
                        region
                    );

                _quadList[i * 4 + 3] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationX(-MathF.PI / 2) * Matrix.CreateTranslation(tileCenter + Vector3.Down * 0.5f),
                        region
                    );
            }
            else
            {
                var region = _textureAtlas.GetRegion(_mapCellTextures[i]);

                _quadList[i * 4] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationY(MathF.PI) * Matrix.CreateTranslation(tileCenter + Vector3.Forward * 0.5f),
                        region
                    );

                _quadList[i * 4 + 1] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationY(MathF.PI / 2) * Matrix.CreateTranslation(tileCenter + Vector3.Right * 0.5f),
                        region
                    );

                _quadList[i * 4 + 2] =
                    new QuadPositionTexture(
                        Matrix.CreateTranslation(tileCenter + Vector3.Backward * 0.5f),
                        region
                    );

                _quadList[i * 4 + 3] =
                    new QuadPositionTexture(
                        Matrix.CreateRotationY(-MathF.PI / 2) * Matrix.CreateTranslation(tileCenter + Vector3.Left * 0.5f),
                        region
                    );
            }
        }
    }

    private void ReadDirectionalInputs()
    {
        var keyboardState = KeyboardExtended.GetState();
        
        if (keyboardState.WasKeyPressed(Keys.A))
        {
            _playerRotation -= MathF.PI / 2;
        }

        if (keyboardState.WasKeyPressed(Keys.E))
        {
            _playerRotation += MathF.PI / 2;
        }

        if (keyboardState.WasKeyPressed(Keys.Z))
        {
            UpdatePlayerPosition(new Point(0, -1));
        }
        
        if (keyboardState.WasKeyPressed(Keys.Q))
        {
            UpdatePlayerPosition(new Point(-1, 0));
        }

        if (keyboardState.WasKeyPressed(Keys.S))
        {
            UpdatePlayerPosition(new Point(0, 1));
        }

        if (keyboardState.WasKeyPressed(Keys.D))
        {
            UpdatePlayerPosition(new Point(1, 0));
        }
    }

    private void UpdateGraphicsDevice()
    {
        RasterizerState rasterizerState1 = new RasterizerState();
        rasterizerState1.CullMode = CullMode.CullCounterClockwiseFace;
        GraphicsDevice.RasterizerState = rasterizerState1;
        GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
    }

    private void UpdateEffect()
    {
        _effect.CurrentTechnique = _effect.Techniques["BasicEffect_Texture"];
        _effect.Texture = _textureAtlas.Texture;

        _camera.Position = new Vector3(_playerGridPosition.X - _mapWidth / 2, 0f, _playerGridPosition.Y - _mapHeight / 2);
        _camera.Rotation = _playerRotation;
        _effect.Projection = _camera.ProjectionMatrix;
        _effect.View = _camera.GetViewMatrix();
    }

    private void DrawMap()
    {
        foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            
            foreach (var quad in _quadList)
            {
                if (quad.VerticesCount == 0) continue;
                
                GraphicsDevice.DrawUserIndexedPrimitives(
                    quad.PrimitiveType,
                    quad.Vertices,
                    0,
                    quad.VerticesCount,
                    quad.IndexData,
                    0,
                    quad.PrimitiveCount
                );
            }
        }
    }

    private void UpdatePlayerPosition(Point direction)
    {
        _playerGridPosition += new Point(
            direction.X * (int)MathF.Cos(_playerRotation) - direction.Y * (int)MathF.Sin(_playerRotation),
            direction.X * (int)MathF.Sin(_playerRotation) + direction.Y * (int)MathF.Cos(_playerRotation)
        );
    }
}