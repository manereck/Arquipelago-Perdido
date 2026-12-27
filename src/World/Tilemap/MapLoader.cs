using System.Numerics;
using System.Text.Json;
using Raylib_cs;

namespace Arquipelago;

// Lê mapas JSON do Tiled (ortogonal, tiles 16x16, camadas em CSV, tilesets .tsj)
static class MapLoader
{
    static readonly Dictionary<string, Texture2D> Textures = new();

    static string PathOf(string file) => Path.Combine(AppContext.BaseDirectory, "content", "Maps", "CostaVerde", file);

    // Ponto de chegada: objeto do tipo ponto, com esse nome, na camada Transitions
    public static Vector2 Spawn(string id, string name)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(PathOf(Areas.Files[id])));
        foreach (var layer in document.RootElement.GetProperty("layers").EnumerateArray())
            if (layer.GetProperty("name").GetString() == "Transitions")
                foreach (var item in layer.GetProperty("objects").EnumerateArray())
                    if (item.GetProperty("name").GetString() == name)
                        return new(item.GetProperty("x").GetSingle(), item.GetProperty("y").GetSingle());
        throw new InvalidDataException($"{id}: ponto de chegada '{name}' não existe.");
    }

    public static Area Load(string id, Game game)
    {
        var file = Areas.Files[id];
        var path = PathOf(file);
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var root = document.RootElement;
        if (root.GetProperty("orientation").GetString() != "orthogonal" || root.GetProperty("infinite").GetBoolean()
            || root.GetProperty("tilewidth").GetInt32() != 16 || root.GetProperty("tileheight").GetInt32() != 16)
            throw new InvalidDataException($"{file}: use mapa ortogonal, finito, com tiles 16x16.");

        var width = root.GetProperty("width").GetInt32();
        var height = root.GetProperty("height").GetInt32();
        var tiles = new Dictionary<int, Tile>();
        var objectTypes = new Dictionary<int, (string Kind, float Width)>();

        foreach (var reference in root.GetProperty("tilesets").EnumerateArray())
        {
            var first = reference.GetProperty("firstgid").GetInt32();
            var source = reference.TryGetProperty("source", out var s) ? s.GetString()!
                : throw new InvalidDataException($"{file}: use tilesets externos (.tsj).");
            var setPath = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path)!, source));
            using var setDocument = JsonDocument.Parse(File.ReadAllText(setPath));
            var set = setDocument.RootElement;
            var entries = set.TryGetProperty("tiles", out var list)
                ? list.EnumerateArray().ToDictionary(t => t.GetProperty("id").GetInt32()) : new();

            if (set.TryGetProperty("image", out var image))
            {
                // Tileset de terreno: uma imagem em grade
                var texture = Texture(Path.Combine(Path.GetDirectoryName(setPath)!, image.GetString()!));
                var columns = set.GetProperty("columns").GetInt32();
                for (var i = 0; i < set.GetProperty("tilecount").GetInt32(); i++)
                {
                    var color = entries.TryGetValue(i, out var e) ? Text(e, "color") : null;
                    tiles[first + i] = new Tile(texture, new(i % columns * 16, i / columns * 16, 16, 16),
                        color == null ? Color.Gray : Art.Hex(color),
                        entries.ContainsKey(i) && Property(e, "water")?.GetBoolean() == true);
                }
            }
            else
                // Coleção de imagens: objetos do cenário (o jogo desenha o sprite pelo object_type)
                foreach (var (i, e) in entries)
                    objectTypes[first + i] = (Text(e, "object_type") ?? throw new InvalidDataException($"{source}: tile {i} sem object_type."),
                        e.GetProperty("imagewidth").GetSingle());
        }

        var layers = new List<TileLayer>();
        var area = new Area
        {
            Id = id, Size = new(width * 16, height * 16),
            Map = new TileMap { Width = width, Height = height, Tiles = tiles, Layers = layers }
        };
        foreach (var layer in root.GetProperty("layers").EnumerateArray())
        {
            if (layer.TryGetProperty("visible", out var visible) && !visible.GetBoolean()) continue;
            var name = layer.GetProperty("name").GetString()!;
            if (layer.GetProperty("type").GetString() == "tilelayer")
            {
                if (layer.GetProperty("data").ValueKind != JsonValueKind.Array)
                    throw new InvalidDataException($"{file}: salve a camada {name} em formato CSV.");
                // Os 3 bits altos do Tiled indicam espelhamento (ainda não suportado)
                layers.Add(new(name, layer.GetProperty("data").EnumerateArray().Select(v => (int)(v.GetUInt32() & 0x1FFFFFFF)).ToArray()));
                continue;
            }
            foreach (var item in layer.GetProperty("objects").EnumerateArray())
            {
                float x = item.GetProperty("x").GetSingle(), y = item.GetProperty("y").GetSingle();
                float w = item.GetProperty("width").GetSingle(), h = item.GetProperty("height").GetSingle();
                if (name == "Collision") area.Walls.Add(new(x, y, w, h));
                else if (name == "Transitions")
                {
                    if (Text(item, "destination_map") is { } destination)
                        area.Exits.Add(new(new(x, y, w, h), destination, Text(item, "destination_spawn")!));
                }
                else if (Text(item, "enemy_type") is { } enemy)
                {
                    if (!game.Flags.Contains(Text(item, "hide_flag") ?? ""))
                        area.Enemies.Add(new Enemy { Kind = enemy, Hp = (int)Number(item, "hp"), Speed = Number(item, "speed"), Pos = new(x, y) });
                }
                else if (item.TryGetProperty("gid", out var gid))
                {
                    var type = objectTypes[(int)(gid.GetUInt32() & 0x1FFFFFFF)];
                    var pickup = Text(item, "pickup_id");
                    if (game.Flags.Contains(Text(item, "hide_flag") ?? "") || (pickup != null && game.Flags.Contains(pickup))) continue;
                    // No Tiled, objetos com imagem usam o canto inferior esquerdo
                    var prop = area.Add(type.Kind, x + type.Width / 2, y, Number(item, "solid_w"), Number(item, "solid_h"));
                    prop.PickupId = pickup;
                    if (Text(item, "interaction_id") is { } key)
                    {
                        var data = item.Clone();
                        prop.Action = Interactions.Bind(game, area, prop, key, n => Property(data, n)?.ToString());
                    }
                    if (Text(item, "requires_flag") is { } required && !game.Flags.Contains(required))
                    {
                        area.Props.Remove(prop);
                        area.Pending.Add((required, prop));
                    }
                }
            }
        }
        return area;
    }

    static Texture2D Texture(string path)
    {
        if (!Textures.TryGetValue(path, out var texture))
        {
            texture = Raylib.LoadTexture(path);
            if (texture.Id == 0) throw new FileNotFoundException("Tileset não carregado", path);
            Textures[path] = texture;
        }
        return texture;
    }

    static JsonElement? Property(JsonElement element, string name)
    {
        if (element.TryGetProperty("properties", out var list))
            foreach (var p in list.EnumerateArray())
                if (p.GetProperty("name").GetString() == name) return p.GetProperty("value");
        return null;
    }

    static string? Text(JsonElement e, string name) => Property(e, name)?.GetString();
    static float Number(JsonElement e, string name) => Property(e, name)?.GetSingle() ?? 0;

    public static void Unload()
    {
        foreach (var texture in Textures.Values) Raylib.UnloadTexture(texture);
        Textures.Clear();
    }
}
