using System.Numerics;
using Raylib_cs;

namespace Arquipelago;

class Prop
{
    public required string Kind;
    public Vector2 Pos;
    public Rectangle? Solid;
    public Action? Action;
    public bool Visible = true;
    public string? PickupId;
}

class Enemy
{
    public Vector2 Pos;
    public int Hp = 2;
    public string Kind = "crab";
    public float Speed = 35, Flash, Timer;
    public int State;
    public Vector2 Dir;
}

record Exit(Rectangle Rect, string Dest, Vector2 Arrival);

class Area
{
    public required string Id;
    public Vector2 Size;
    public List<(Rectangle Rect, string Color)> Ground = new();
    public List<Rectangle> Walls = new();
    public List<Prop> Props = new();
    public List<Exit> Exits = new();
    public List<Enemy> Enemies = new();

    public Prop Add(string kind, float x, float y, float w = 0, float h = 0, Action? action = null)
    {
        var prop = new Prop { Kind = kind, Pos = new(x, y), Action = action };
        if (w > 0) prop.Solid = new Rectangle(x - w / 2, y - h, w, h);
        Props.Add(prop);
        return prop;
    }

    public void AddExit(Rectangle rect, string dest, float x, float y)
    {
        Ground.Add((rect, "d7b377"));
        Exits.Add(new Exit(rect, dest, new(x, y)));
    }

    public bool Blocked(Rectangle r) =>
        r.X < 0 || r.Y < 0 || r.X + r.Width > Size.X || r.Y + r.Height > Size.Y
        || Walls.Any(w => Raylib.CheckCollisionRecs(r, w))
        || Props.Any(p => p.Solid is { } s && Raylib.CheckCollisionRecs(r, s));
}
