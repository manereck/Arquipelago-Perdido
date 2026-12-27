using Raylib_cs;

namespace Arquipelago;

record Tile(Texture2D Texture, Rectangle Source, Color MiniColor, bool Water = false);

record TileLayer(string Name, int[] Data);

// Mapa já carregado: só o necessário para desenhar
class TileMap
{
    public required int Width, Height;
    public required Dictionary<int, Tile> Tiles;
    public required List<TileLayer> Layers;

    public bool IsWater(int x, int y) =>
        x >= 0 && y >= 0 && x < Width && y < Height
        && Layers.Find(l => l.Name == "Ground") is { } ground
        && Tiles.TryGetValue(ground.Data[y * Width + x], out var tile) && tile.Water;
}
