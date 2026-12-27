using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

partial class Game
{
    // Posição de cada região no mapa-múndi (coluna, linha), seguindo as conexões
    static readonly (string Id, int Col, int Row)[] Regions =
    [
        ("CV05", 1, 0), ("CV07", 0, 1), ("CV04", 1, 1), ("CV06", 2, 1),
        ("CV03", 1, 2), ("CV02", 1, 3), ("CV08", 2, 3), ("CV01", 1, 4)
    ];
    static readonly (string A, string B)[] Links =
        [("CV01", "CV02"), ("CV02", "CV03"), ("CV02", "CV08"), ("CV03", "CV04"), ("CV04", "CV05"), ("CV04", "CV06"), ("CV04", "CV07")];
    readonly Dictionary<string, Area> thumbs = new();

    static Vector2 Center(string id)
    {
        var r = Regions.First(x => x.Id == id);
        return new(90 + r.Col * 150, 42 + r.Row * 47);
    }

    void DrawWorldMap()
    {
        DrawRectangle(0, 0, 480, 270, Art.Hex("17324f"));
        DrawText("COSTA VERDE", 8, 8, 10, Color.Gold);
        DrawText("M fecha", 430, 8, 10, Color.LightGray);
        foreach (var (a, b) in Links) DrawLineEx(Center(a), Center(b), 3, Art.Hex("c9a066"));
        foreach (var (id, _, _) in Regions)
        {
            if (!thumbs.TryGetValue(id, out var thumb)) thumbs[id] = thumb = Areas.Load(id, this);
            var scale = Math.Min(92 / thumb.Size.X, 40 / thumb.Size.Y);
            var c = Center(id);
            var box = new Rectangle(c.X - thumb.Size.X * scale / 2, c.Y - 20, thumb.Size.X * scale, thumb.Size.Y * scale);
            MapRenderer.DrawMini(thumb.Map, box, scale);
            var here = id == area.Id;
            DrawRectangleLinesEx(box, here ? 2 : 1, here ? Color.Gold : Color.Black);
            if (here)
            {
                var p = new Vector2(box.X + pos.X * scale, box.Y + pos.Y * scale);
                DrawCircleV(p, 3 + (int)(GetTime() * 3) % 2, Color.Red);
                DrawCircleV(p, 1, Color.White);
            }
            var locked = (id == "CV08" && !Flags.Contains("leste")) || (id == "CV06" && !Flags.Contains("caverna"))
                || (id is "CV05" or "CV07" or "CV06" && !Flags.Contains("ponte"));
            var name = id == "CV08" ? "Cerejeiras" : Names[id];
            DrawRectangle((int)(box.X + box.Width) + 2, (int)c.Y - 14, Math.Max(MeasureText(name, 10), locked ? 52 : 0) + 4, locked ? 25 : 13, Art.Hex("17324f"));
            DrawText(name, (int)(box.X + box.Width) + 4, (int)c.Y - 12, 10, here ? Color.Gold : Color.White);
            if (locked) DrawText("bloqueado", (int)(box.X + box.Width) + 4, (int)c.Y, 10, Art.Hex("ff8a80"));
        }
    }
}
