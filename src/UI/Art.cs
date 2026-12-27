using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

// Todos os sprites são gerados em pixel art na inicialização
static class Art
{
    static readonly Dictionary<string, Texture2D> Tex = new();

    static readonly Dictionary<char, string> Palette = new()
    {
        ['k']="1b1b2f", ['s']="f0c293", ['S']="c98d63", ['h']="8a5a2b", ['H']="c28840",
        ['r']="c0392b", ['R']="e74c3c", ['b']="34495e", ['w']="ffffff", ['p']="f8bbd0",
        ['y']="ffd54f", ['Y']="c99700", ['t']="a1887f", ['o']="f57c00", ['n']="5d4037"
    };

    static readonly string[] Hero = {
        "................", ".....kkkkkk.....", "....kHHHHHHk....", "...kHHHHHHHHk...",
        "..kkkkkkkkkkkk..", "...khssssssk....", "...khsksskshk...", "...khssssssk....",
        "....kSssssSk....", ".....kkSSkk.....", "....kRrrrrRk....", "...kRRrrrrRRk...",
        "..kRkRrrrrRkRk..", "..kskrrrrrrksk..", "..kskrYYYYrksk..", "...k.krrrrk.k...",
        ".....kbbbbk.....", "....kbbbbbbk....", "....kbbkkbbk....", "....kbbk.kbbk...",
        "....kbbk.kbbk...", "....knnk.knnk...", "...knnnk.knnnk..", "...kkkk...kkkk.." };
    static readonly string[] Crab = {
        ".kk..........kk.", "kRRk........kRRk", "kRk..kk..kk..kRk", ".kk..kwk.kwk.kk.",
        "..k..kkk.kkk.k..", "...kkRRRRRRkk...", "..kRRRRRRRRRRk..", ".kRRRRrrrrRRRRk.",
        "..krrrrrrrrrrk..", ".k.kkkkkkkkkk.k.", "k.k.k......k.k.k" };
    static readonly string[] Shell = {
        "...kkkk...", ".kkwpwpkk.", "kwpwpwpwpk", "kpwpwpwpwk", ".kpwpwpwk.", "..kkppkk..", "....kk...." };
    static readonly string[] Gem = {
        ".....kk.....", "....kwyk....", "...kwyyyk...", "..kwyyyyYk..", ".kyyykkyyYk.",
        ".kyyykkyYYk.", "..kyyyyYYk..", "...kyyYYk...", "....kYYk....", ".....kk....." };

    public static Color Hex(string hex, int alpha = 255)
    {
        var v = Convert.ToInt32(hex, 16);
        return new Color((v >> 16) & 255, (v >> 8) & 255, v & 255, alpha);
    }

    // Tela simples para montar os sprites
    class Canvas(int w, int h)
    {
        Image img = GenImageColor(w, h, new Color(0, 0, 0, 0));
        public void Dot(int x, int y, string c)
        {
            if (x >= 0 && y >= 0 && x < w && y < h) ImageDrawPixel(ref img, x, y, Hex(c));
        }
        public void Box(int x, int y, int bw, int bh, string c)
        {
            for (var i = x; i < x + bw; i++)
                for (var j = y; j < y + bh; j++) Dot(i, j, c);
        }
        public void Ball(int cx, int cy, int r, string c)
        {
            for (var i = -r; i <= r; i++)
                for (var j = -r; j <= r; j++)
                    if (i * i + j * j <= r * r) Dot(cx + i, cy + j, c);
        }
        public void Shaded(int cx, int cy, int r, string dark, string mid, string light)
        {
            Ball(cx, cy, r, dark);
            Ball(cx - 1, cy - 1, r - 2, mid);
            Ball(cx - r / 3, cy - r / 3, r / 3, light);
        }
        public Texture2D Done()
        {
            var t = LoadTextureFromImage(img);
            UnloadImage(img);
            return t;
        }
    }

    static void FromText(string name, string[] rows, Dictionary<char, char>? swap = null, int step = 0)
    {
        var c = new Canvas(rows[0].Length, rows.Length);
        for (var y = 0; y < rows.Length; y++)
            for (var x = 0; x < rows[y].Length; x++)
            {
                var ch = swap != null && swap.TryGetValue(rows[y][x], out var s) ? s : rows[y][x];
                // step levanta um pé para animar a caminhada
                var lift = step != 0 && y >= 18 && (x < 8 ? 1 : 2) == step ? 1 : 0;
                if (ch != '.') c.Dot(x, y - lift, Palette[ch]);
            }
        Tex[name] = c.Done();
    }

    public static void Load()
    {
        FromText("player", Hero);
        FromText("player1", Hero, step: 1);
        FromText("player2", Hero, step: 2);
        FromText("archaeologist", Hero, new() { ['r'] = 't', ['R'] = 't', ['H'] = 'w' });
        FromText("engineer", Hero, new() { ['r'] = 'o', ['R'] = 'o', ['H'] = 'y' });
        FromText("crab", Crab);
        FromText("shell", Shell);
        FromText("artifact", Gem);
        FromText("crystal", Gem, new() { ['y'] = 'w', ['Y'] = 'p' });
        FromText("beast", Crab, new() { ['R'] = 'n', ['r'] = 'h' });
        FromText("insect", new[] { ".ww......ww.", "wwww.kk.wwww", ".wwwkyykwww.", "...kkkkkk...", "...kyyyyk...", "....kkkk....", ".....kk....." });
        var pillar = new Canvas(22, 46);
        pillar.Box(4, 4, 14, 40, "9e9e8a"); pillar.Box(4, 4, 4, 40, "c5c5b0"); pillar.Box(1, 0, 20, 5, "c5c5b0");
        pillar.Box(1, 41, 20, 5, "75756a"); pillar.Box(10, 18, 4, 8, "4e8c34");
        Tex["pillar"] = pillar.Done();
        var lever = new Canvas(14, 20);
        lever.Box(1, 12, 12, 8, "676b58"); lever.Box(6, 3, 2, 10, "c5c5b0"); lever.Ball(7, 3, 3, "ffd54f");
        Tex["lever"] = lever.Done();
        var boss = new Canvas(52, 52);
        boss.Shaded(26, 28, 22, "263238", "455a64", "78909c");
        boss.Shaded(8, 34, 8, "263238", "455a64", "78909c"); boss.Shaded(43, 34, 8, "263238", "455a64", "78909c");
        boss.Ball(19, 24, 4, "26c6da"); boss.Ball(33, 24, 4, "26c6da"); boss.Box(20, 36, 12, 3, "26c6da");
        Tex["boss"] = boss.Done();
        FromText("bat", new[] { "k..............k", "kk....k..k....kk", "knk...kkkk...knk", "knnkkkkRRkkkknnk", "knnnnkkkkkknnnnk", ".kk.kk.kk.kk.kk.", "......k..k......" });
        var d = new Canvas(8, 8);
        foreach (var x in new[] { 1, 3, 5 }) d.Box(x, 2 + x % 3, 1, 6 - x % 3, "33691e");
        Tex["d_tuft"] = d.Done();
        d = new Canvas(18, 13); d.Shaded(6, 7, 5, "1b5e20", "388e3c", "81c784"); d.Shaded(12, 8, 4, "1b5e20", "388e3c", "81c784"); Tex["d_bush"] = d.Done();
        d = new Canvas(9, 9); d.Box(3, 4, 3, 5, "eeeeee"); d.Box(1, 2, 7, 3, "c0392b"); d.Box(3, 1, 3, 1, "c0392b"); d.Dot(3, 3, "ffffff"); Tex["d_mushroom"] = d.Done();
        d = new Canvas(9, 9); d.Box(4, 4, 1, 5, "33691e"); d.Ball(4, 3, 2, "ce93d8"); d.Dot(4, 3, "fff176"); Tex["d_flower"] = d.Done();
        d = new Canvas(10, 6); d.Ball(3, 3, 2, "8d9aa0"); d.Ball(7, 4, 1, "b0bec5"); Tex["d_pebble"] = d.Done();
        d = new Canvas(9, 9); d.Box(4, 0, 1, 9, "ff8a65"); d.Box(0, 3, 9, 2, "ff8a65"); d.Box(2, 5, 5, 2, "ff8a65"); Tex["d_star"] = d.Done();
        d = new Canvas(16, 9); d.Box(0, 4, 8, 5, "9e9e8a"); d.Box(9, 6, 6, 3, "75756a"); d.Box(2, 2, 4, 2, "c5c5b0"); Tex["d_rubble"] = d.Done();
        d = new Canvas(9, 18); for (var y = 0; y < 18; y++) d.Box(4 - y / 4, y, 1 + y / 2, 1, "6d6480"); Tex["d_stalagmite"] = d.Done();
        d = new Canvas(11, 10); d.Box(2, 5, 2, 5, "80deea"); d.Ball(3, 4, 2, "18ffff"); d.Box(7, 7, 2, 3, "80deea"); d.Ball(8, 6, 2, "64ffda"); Tex["d_glow"] = d.Done();
        var herb = new Canvas(12, 12);
        herb.Box(5, 5, 2, 7, "33691e"); herb.Ball(3, 7, 2, "66bb6a"); herb.Ball(8, 6, 2, "66bb6a"); herb.Ball(6, 3, 2, "ef5350"); herb.Dot(6, 3, "ffffff");
        Tex["herb"] = herb.Done();
        var stele = new Canvas(16, 24);
        stele.Box(2, 3, 12, 21, "8d9187"); stele.Box(4, 0, 8, 3, "8d9187");
        for (var y = 6; y < 20; y += 4) stele.Box(5, y, 6, 1, "26c6da");
        Tex["stele"] = stele.Done();
        foreach (var fruit in new[] { false, true })
        {
            var t = new Canvas(48, 56);
            t.Box(21, 30, 7, 26, "5d4037"); t.Box(22, 30, 2, 26, "8d6e63");
            foreach (var (x, y, r) in new[] { (13, 28, 11), (35, 28, 11), (24, 32, 10), (17, 15, 12), (31, 15, 12), (24, 11, 11) })
                t.Shaded(x, y, r, "d8739b", "f4a0c0", "ffd6e6");
            if (fruit)
                foreach (var (x, y) in new[] { (12, 30), (34, 32), (22, 22), (36, 18), (15, 14), (27, 36) })
                { t.Ball(x, y, 2, "c62828"); t.Dot(x - 1, y - 1, "ffffff"); }
            Tex[fruit ? "cherrytree" : "sakura"] = t.Done();
        }
        var ore = new Canvas(14, 12);
        ore.Shaded(7, 7, 5, "37474f", "546e7a", "78909c"); ore.Box(4, 6, 2, 2, "ffab40"); ore.Box(8, 8, 2, 2, "ffab40"); ore.Box(8, 3, 2, 2, "ffd180");
        Tex["ore"] = ore.Done();
        var plant = new Canvas(16, 16);
        plant.Box(7, 6, 2, 10, "33691e"); plant.Shaded(4, 10, 4, "1b5e20", "43a047", "9ccc65");
        plant.Shaded(12, 9, 4, "1b5e20", "43a047", "9ccc65"); plant.Shaded(8, 4, 4, "6a1b9a", "ab47bc", "e1bee7");
        Tex["plant"] = plant.Done();
        var br = new Canvas(48, 50);
        foreach (var (x, y, r) in new[] { (13, 37, 12), (34, 37, 12), (24, 20, 14), (24, 39, 10) })
            br.Shaded(x, y, r, "4e342e", "8d6e63", "bcaaa4");
        for (var i = 0; i < 24; i++) br.Box(20 + (i / 4 % 2) * 4 + i % 4, 12 + i, 2, 1, "2d1b14");
        Tex["breakable"] = br.Done();

        var tree = new Canvas(44, 54);
        tree.Box(18, 30, 8, 23, "4e342e"); tree.Box(19, 30, 3, 23, "795548");
        tree.Box(15, 51, 14, 3, "4e342e");
        foreach (var (x, y, r) in new[] { (12, 26, 11), (32, 26, 11), (22, 30, 11), (15, 15, 12), (29, 15, 12), (22, 11, 11) })
            tree.Shaded(x, y, r, "1b5e20", "2e7d32", "66bb6a");
        Tex["tree"] = tree.Done();

        var palm = new Canvas(44, 50);
        for (var y = 14; y < 50; y++)
            palm.Box(19 + (50 - y) / 12, y, 5, 1, y % 4 == 0 ? "6d4c41" : "a1783f");
        foreach (var dx in new[] { -1, 1 })
            foreach (var (rise, drop) in new[] { (8, 14), (2, 22) })
                for (var i = 0; i < 20; i++)
                    palm.Box(22 + dx * i, 14 - rise * i / 20 + drop * i * i / 400, 2, 4 - i / 7, i % 3 == 0 ? "81c784" : "388e3c");
        palm.Ball(20, 17, 3, "6d4c41"); palm.Ball(26, 17, 3, "8d6e63");
        Tex["palm"] = palm.Done();

        var rock = new Canvas(20, 14);
        rock.Shaded(7, 8, 6, "455a64", "78909c", "b0bec5");
        rock.Shaded(14, 10, 4, "455a64", "78909c", "b0bec5");
        Tex["rock"] = rock.Done();

        var gate = new Canvas(48, 50);
        foreach (var (x, y, r) in new[] { (13, 37, 12), (34, 37, 12), (24, 20, 14), (24, 39, 10) })
            gate.Shaded(x, y, r, "37474f", "607d8b", "90a4ae");
        Tex["gate"] = Tex["boulder"] = gate.Done();

        var tent = new Canvas(56, 38);
        for (var y = 0; y < 36; y++)
        {
            var half = 4 + y * 23 / 35;
            tent.Box(28 - half, y + 2, half, 1, "e8d8a8");
            tent.Box(28, y + 2, half, 1, "bfa76f");
            if (y > 14) tent.Box(28 - (y - 14) / 3, y + 2, (y - 14) * 2 / 3 + 1, 1, "3e2f23");
        }
        tent.Box(27, 0, 2, 16, "6d4c41");
        Tex["tent"] = tent.Done();

        var table = new Canvas(32, 20);
        table.Box(3, 8, 3, 12, "4e342e"); table.Box(26, 8, 3, 12, "4e342e");
        table.Box(0, 5, 32, 6, "8d6e63"); table.Box(0, 5, 32, 2, "bcaaa4");
        table.Box(6, 2, 10, 5, "fff8e1"); table.Box(8, 4, 6, 1, "8d6e63"); table.Ball(23, 4, 3, "29b6f6");
        Tex["table"] = table.Done();

        var chest = new Canvas(18, 14);
        chest.Box(0, 0, 18, 14, "4e342e"); chest.Box(1, 1, 16, 5, "a1662f");
        chest.Box(1, 7, 16, 6, "8d5524"); chest.Box(7, 5, 4, 5, "ffd54f");
        Tex["chest"] = chest.Done();

        var boat = new Canvas(88, 58);
        for (var y = 0; y < 20; y++)
        {
            boat.Box(y, 38 + y, 88 - y * 2, 1, y % 5 == 0 ? "4e342e" : "8d6e63");
        }
        boat.Box(0, 36, 88, 3, "bcaaa4"); boat.Box(42, 2, 4, 36, "5d4037");
        for (var y = 0; y < 26; y++) boat.Box(46, 5 + y, 4 + y, 1, y % 9 == 0 ? "bdbdbd" : "eeeeee");
        boat.Ball(24, 47, 4, "3e2723"); boat.Ball(64, 47, 4, "3e2723");
        Tex["boat"] = boat.Done();

        var save = new Canvas(18, 28);
        save.Box(2, 0, 3, 26, "eceff1"); save.Box(5, 2, 12, 9, "0288d1"); save.Box(5, 2, 12, 3, "4fc3f7");
        save.Ball(4, 25, 3, "78909c");
        Tex["save"] = save.Done();

        Extra();
        LoadSprites();
    }

    // content/Sprites/<nome>.png, se existir, substitui o sprite gerado em código
    static void LoadSprites()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "content", "Sprites");
        foreach (var name in Tex.Keys.ToList())
        {
            var file = Path.Combine(folder, name + ".png");
            if (!File.Exists(file)) continue;
            var texture = LoadTexture(file);
            if (texture.Id == 0) throw new InvalidDataException($"Sprite inválido: {name}.png");
            Tex[name] = texture;
        }
    }

    public static void Icon(string kind, int x, int y, int size, Color? tint = null)
    {
        var t = Tex[kind];
        var s = size / (float)Math.Max(t.Width, t.Height);
        DrawTexturePro(t, new(0, 0, t.Width, t.Height), new(x + (size - t.Width * s) / 2, y + (size - t.Height * s) / 2, t.Width * s, t.Height * s), Vector2.Zero, 0, tint ?? Color.White);
    }

    static void Extra()
    {
        FromText("cat", new[] { ".k...k........", ".kk.kk........", ".kkkkk.....kk.", ".kykyk......k.", ".kkpkk......k.", "..kkkkkkkkk.k.", "...kkkkkkkkkk.", "...kkkkkkkkk..", "...k.k...k.k.." });
        FromText("heart", new[] { ".kk...kk.", "kRRk.kRRk", "kRwRkRRRk", "kRRRRRRRk", ".kRRRRRk.", "..kRRRk..", "...kRk...", "....k...." });
        FromText("dragon", new[] {
            "..k......................k..", ".kRk....................kRk.", ".kRRk......kk..kk......kRRk.", "kRrRRk....kyRkkRyk....kRRrRk",
            "kRrrRRkk..kRRRRRRk..kkRRrrRk", "kRrrrRRRkkkRkRRkRkkkRRRrrrRk", "kRkrrkRRRRkRRRRRRkRRRRkrrkRk", "kk.kk.kkkRRkRooRkRRkkk.kk.kk",
            ".........kRRyyyyRRk.........", "........kRRyyyyyyRRk........", "........kRRyyyyyyRRk.kk.....", ".........kRRRRRRRRk.kRk.....",
            "..........kRk..kRRkkRk......", ".........kkkk..kkkkkk......." });
        FromText("cherry", new[] { ".....nn...", "....n..n..", "...n....n.", ".kkn...kkk.", "kRwRk.kRwRk", "kRRRk.kRRRk", ".kkk...kkk." });
        foreach (var (name, liquid) in new[] { ("potion", "43a047"), ("cpotion", "e91e63") })
        {
            var p = new Canvas(12, 14);
            p.Box(4, 0, 4, 2, "8d6e63"); p.Box(5, 2, 2, 3, "cfd8dc"); p.Ball(6, 9, 4, "cfd8dc"); p.Ball(6, 9, 3, liquid); p.Dot(4, 8, "ffffff");
            Tex[name] = p.Done();
        }
        foreach (var (name, metal) in new[] { ("pick", "90a4ae"), ("pick2", "ffab40") })
        {
            var p = new Canvas(14, 14);
            for (var i = 0; i < 11; i++) p.Box(2 + i, 11 - i, 2, 2, "8d6e63");
            p.Box(5, 1, 7, 3, metal); p.Box(10, 3, 3, 7, metal);
            Tex[name] = p.Done();
        }
        var b = new Canvas(14, 14); b.Box(3, 1, 5, 9, "a1662f"); b.Box(3, 8, 10, 4, "8a5a2b"); b.Box(3, 12, 10, 2, "3e2723"); Tex["boot"] = b.Done();
        var m = new Canvas(14, 12); m.Box(1, 1, 12, 10, "f3e0b0"); m.Box(0, 0, 2, 12, "a1783f"); m.Box(12, 0, 2, 12, "a1783f"); m.Box(4, 4, 6, 1, "c0392b"); m.Box(5, 7, 5, 1, "2e86c1"); Tex["scroll"] = m.Done();
        var s = new Canvas(14, 14); for (var i = 0; i < 10; i++) s.Box(4 + i, 9 - i, 2, 2, "4dd0e1"); s.Box(1, 9, 5, 2, "c99700"); s.Box(3, 7, 2, 6, "c99700"); Tex["blade"] = s.Done();
        var c = new Canvas(80, 62);
        foreach (var (x, y, r) in new[] { (14, 46, 14), (66, 46, 14), (20, 26, 16), (60, 26, 16), (40, 17, 17) })
            c.Shaded(x, y, r, "37474f", "546e7a", "78909c");
        c.Box(18, 30, 44, 32, "263238"); c.Ball(40, 34, 22, "263238"); c.Box(23, 34, 34, 28, "07070d"); c.Ball(40, 35, 17, "07070d");
        foreach (var x in new[] { 15, 62 }) { c.Box(x, 36, 3, 26, "8d6e63"); c.Box(x - 1, 30, 5, 6, "ffab40"); c.Dot(x + 1, 29, "ffff8d"); }
        c.Box(14, 24, 53, 4, "8d6e63"); c.Box(24, 6, 3, 8, "4dd0e1"); c.Box(52, 9, 3, 7, "4dd0e1");
        Tex["cave"] = c.Done();
    }

    public static void Unload()
    {
        foreach (var t in Tex.Values.DistinctBy(t => t.Id)) UnloadTexture(t);
    }

    public static void Draw(string kind, Vector2 at, bool flip = false, bool hidden = false, float sx = 1, float sy = 1, float rot = 0)
    {
        var t = Tex[kind];
        int x = (int)MathF.Round(at.X), y = (int)MathF.Round(at.Y);
        if (kind != "shell" && !kind.StartsWith("d_")) DrawEllipse(x, y - 1, t.Width * 0.4f, 3, new Color(0, 0, 0, 70));
        if (hidden) return;
        DrawTexturePro(t, new(0, 0, flip ? -t.Width : t.Width, t.Height),
            new(x, y, t.Width * sx, t.Height * sy), new(t.Width * sx / 2, t.Height * sy), rot, Color.White);
    }


}
