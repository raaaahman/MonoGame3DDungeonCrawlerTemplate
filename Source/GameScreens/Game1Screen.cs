using System;
using DungeonCrawlerTest;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended.Screens;
using MonoGame.Extended.ViewportAdapters;

namespace GameScreens;

public abstract class Game1Screen : Screen
{
    public Game1 Game { get; }

    public ContentManager Content => Game.Content;

    public GraphicsDevice GraphicsDevice => Game.GraphicsDevice;

    public GameServiceContainer Services => Game.Services;

    public ViewportAdapter ViewportAdapter => Game.ViewportAdapter;

    protected Game1Screen(Game1 game)
    {
        ArgumentNullException.ThrowIfNull(game);
        Game = game;
    }
}