using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using DungeonCrawlerTest;
using Logic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameScreens;

public class CombatScreen : Game1Screen
{
    private readonly List<CombatActor> _actors = [];
    private readonly List<string> _combatLogs = [];
    private SpriteBatch _spriteBatch;
    private int _lastLogLineNumber;
    private TimeSpan _accumulatedTime;
    private TimeSpan _tickRate;
    private List<Texture2D> _sprites = [];
    private readonly EncounterData _encounterData;
    private readonly PlayersParty _playersParty;
    private int _tickPerSecond = 20;
    private DepthStencilState _depthStencilState;

    public CombatScreen(Game1 game) : base(game)
    {
        //_spriteBatch = new SpriteBatch(game.GraphicsDevice);
        _tickRate = new TimeSpan(10000000/_tickPerSecond);
    }

    public CombatScreen(Game1 game, EncounterData encounterData, PlayersParty playersParty) : base(game)
    {
        _spriteBatch = new SpriteBatch(game.GraphicsDevice);
        _tickRate = new TimeSpan(10000000 / _tickPerSecond);

        _encounterData = encounterData;
        _playersParty = playersParty;
    }
    
    private void OnCharacterDeath(object sender, CombatActor.CharacterDeathArgs args)
    {
        _combatLogs.Add($"{args.Character.Data.Name} died.");

        if (args.Character.IsParty && !_actors.Exists(actor => actor.IsParty && actor.IsAlive()) ||
            !args.Character.IsParty && !_actors.Exists(actor => !actor.IsParty && actor.IsAlive()))
        {
            ScreenManager.CloseScreen();
        }
    }

    private void GetOnMovePerformed(object sender, CombatActor.MovePerformedArgs args)
    {
        _combatLogs.Add(args.Result.ToString());
    }

    public override void LoadContent()
    {
        base.LoadContent();
        
        foreach (var enemy in _encounterData.Enemies)
        {
            _sprites.Add(Content.Load<Texture2D>(enemy.SpritePath));
        }
        
        _actors.AddRange(_playersParty.Characters);
        _actors.AddRange(_encounterData.Enemies.Select(data => new CombatActor(data)));
        
        _actors.Sort((actor1, actor2) => actor2.Data.Speed.CompareTo(actor1.Data.Speed));
        foreach (var actor in _actors)
        {
            actor.MovePerformed += GetOnMovePerformed;
            actor.CharacterDeath += OnCharacterDeath;
        }
    }

    public override void Update(GameTime gameTime)
    {
        _accumulatedTime += gameTime.ElapsedGameTime;

        if (_accumulatedTime >= _tickRate)
        {
            _accumulatedTime -= _tickRate;
            
            foreach (var actor in _actors)
            {
                if (!actor.IsAlive()) continue;
            
                if (actor.SelectedMove is not null && !actor.SelectedMove.CanPerform(actor))
                {
                    actor.SelectedMove = null;
                }
            
                if (actor.SelectedMove is null)
                {
                    actor.SelectedMove = new AttackMove();
                
                    if (actor.IsParty)
                    {
                        actor.SelectedMove.SetTarget(_actors.Find(actor => !actor.IsParty && actor.IsAlive()));
                    }
                    else
                    {
                        actor.SelectedMove.SetTarget(_actors.Find(actor => actor.IsParty && actor.IsAlive()));
                    }
                }
            
                actor.Tick();
            }
        }
    }

    public override void Draw(GameTime gameTime)
    {
        _depthStencilState = GraphicsDevice.DepthStencilState;
        
        _spriteBatch.Begin(transformMatrix: ViewportAdapter.GetScaleMatrix(), samplerState: SamplerState.PointClamp);
        
        foreach (var sprite in _sprites)
        {
            _spriteBatch.Draw(sprite,
                new Vector2(ViewportAdapter.VirtualWidth / 2f, ViewportAdapter.VirtualHeight / 2f) - new Vector2(sprite.Width / 2f, sprite.Height / 2f),
                Color.White);
        }
        
        _spriteBatch.End();

        GraphicsDevice.DepthStencilState = _depthStencilState;
        
        if (_lastLogLineNumber < _combatLogs.Count)
        {
            Console.WriteLine(_combatLogs.LastOrDefault());
            _lastLogLineNumber = _combatLogs.Count;
        }
    }

    public override void Dispose()
    {
        foreach (var actor in _actors)
        {
            actor.MovePerformed -= GetOnMovePerformed;
            actor.CharacterDeath -= OnCharacterDeath;
        }
        
        _spriteBatch.Dispose();
        
        base.Dispose();
    }
}