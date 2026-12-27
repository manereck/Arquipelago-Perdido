using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

static class MapRenderer
{
    // above = false: camadas abaixo dos personagens; true: camada AbovePlayer
    public static void Draw(TileMap map, Vector2 view, bool above)
    {
        foreach (var layer in map.Layers)
        {
            if ((layer.Name == "AbovePlayer") != above) continue;
            int left = Math.Max(0, (int)(view.X - 240) / 16), right = Math.Min(map.Width - 1, (int)(view.X + 240) / 16);
            int top = Math.Max(0, (int)(view.Y - 135) / 16), bottom = Math.Min(map.Height - 1, (int)(view.Y + 135) / 16);
            for (var y = top; y <= bottom; y++)
                for (var x = left; x <= right; x++)
                    if (map.Tiles.TryGetValue(layer.Data[y * map.Width + x], out var tile))
                        DrawTextureRec(tile.Texture, tile.Source, new(x * 16, y * 16), Color.White);
        }
    }

    public static void DrawMini(TileMap map, Rectangle box, float scale)
    {
        var ground = map.Layers.Find(l => l.Name == "Ground");
        if (ground == null) return;
        for (var i = 0; i < ground.Data.Length; i++)
            if (map.Tiles.TryGetValue(ground.Data[i], out var tile))
                DrawRectangleRec(new(box.X + i % map.Width * 16 * scale, box.Y + i / map.Width * 16 * scale,
                    16 * scale + 0.5f, 16 * scale + 0.5f), tile.MiniColor);
    }
}
