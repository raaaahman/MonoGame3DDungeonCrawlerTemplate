using System;
using Commands;
using Data;
using DefaultNamespace;
using DungeonCrawlerTest;
using Graphics;
using Logic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.Graphics;
using MonoGame.Extended.Input;

namespace GameScreens;

public class DungeonScreen : Game1Screen
{
    private FirstPersonFloorCamera _camera;
    private int[] _mapCellTextures;
    private int[] _mapCellHeights;
    private Point _playerGridPosition;
    private float _playerRotation;
    private QuadPositionTexture[] _quadList;
    private BasicEffect _effect;
    private Texture2DAtlas _textureAtlas;
    private ICommand<DungeonScreen> _commandBuffer;
    public Point PlayerGridPosition => _playerGridPosition;
    public int MapWidth { get; private set; }
    public int MapHeight { get; private set; }

    private int _stepsSinceLastFight = 0;
    private PlayersParty _party;

    public DungeonScreen(Game1 game) : base(game)
    {
        DrawWhenInactive = true;
    }

    public override void LoadContent()
    {
        base.LoadContent();
        
        LoadMapData();
        LoadTextures();
        CreateGeometryFromHeights();
    }

    public override void Initialize()
    {
        CreateCamera();
        CreateEffect();
        _commandBuffer = new NullCommand<DungeonScreen>();

        _party = new PlayersParty()
        {
            Characters =
            [
                new CombatActor(
                    new CombatantData
                    {
                        Name = "Ser Gawyn",
                        SpritePath = "Sprites/warrior_faceset",
                        MaxHp = 30,
                        Speed = 5,
                        Strength = 7,
                        Constitution = 8
                    }
                )
                {
                    IsParty = true
                }
            ]
        };
    }

    public override void Update(GameTime gameTime)
    {
        ReadDirectionalInputs();

        if (_commandBuffer.CanExecute(this))
        {
            _commandBuffer.Execute(this);
            _commandBuffer = new NullCommand<DungeonScreen>();
        }
    }

    public override void Draw(GameTime gameTime)
    {
        UpdateGraphicsDevice();
        UpdateEffect();
        DrawMap();
    }

    private void CreateCamera()
    {
        _camera = new FirstPersonFloorCamera(ViewportAdapter);
        _camera.Position = Vector3.Zero;
        _camera.LookAt(Vector3.Left);
    }

    private void LoadMapData()
    {
        MapWidth = 9;
        MapHeight = 9;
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
            var tileCenter = new Vector3(i % MapWidth - MapWidth / 2, 0, i / MapHeight - MapHeight / 2);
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
            _commandBuffer = new RotateCommand(-MathF.PI / 2);
        }

        if (keyboardState.WasKeyPressed(Keys.E))
        {
            _commandBuffer = new RotateCommand(MathF.PI / 2);
        }

        if (keyboardState.WasKeyPressed(Keys.Z))
        {
            _commandBuffer = new MoveCommand(new Point(0, -1));
        }
        
        if (keyboardState.WasKeyPressed(Keys.Q))
        {
            _commandBuffer = new MoveCommand(new Point(-1, 0));
        }

        if (keyboardState.WasKeyPressed(Keys.S))
        {
            _commandBuffer = new MoveCommand(new Point(0, 1));
        }

        if (keyboardState.WasKeyPressed(Keys.D))
        {
            _commandBuffer = new MoveCommand(new Point(1, 0));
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

        _camera.Position = new Vector3(_playerGridPosition.X - MapWidth / 2, 0f, _playerGridPosition.Y - MapHeight / 2);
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

    public void UpdatePlayerPosition(Point direction)
    {
        _playerGridPosition = ComputeNextPosition(direction);
        _stepsSinceLastFight++;

        if (_stepsSinceLastFight > 9)
        {
            _stepsSinceLastFight = 0;
            ScreenManager.ShowScreen(new CombatScreen(Game, new EncounterData() { Enemies = [
                new CombatantData
                {
                    Name = "Frog",
                    SpritePath = "Sprites/Frog",
                    MaxHp = 15,
                    Speed = 4,
                    Strength = 3,
                    Constitution = 6,
                }
            ]}, _party));
        }
    }

    public Point ComputeNextPosition(Point direction)
    {
        return _playerGridPosition + new Point(
            direction.X * (int)MathF.Cos(_playerRotation) - direction.Y * (int)MathF.Sin(_playerRotation),
            direction.X * (int)MathF.Sin(_playerRotation) + direction.Y * (int)MathF.Cos(_playerRotation)
        );
    }

    public int GetMapCellHeight(Point nextPosition)
    {
        return _mapCellHeights[nextPosition.Y * MapWidth + nextPosition.X];
    }

    public void Rotate(float rotation)
    {
        _playerRotation += rotation;
    }
}