using Raylib_cs;

namespace Arquipelago;

static partial class Areas
{
    public static Area Load(string id, Game game)
    {
        var area = id switch
    {
        "CV02" => Praia(game), "CV03" => Baixa(game), "CV04" => Profunda(game), "CV05" => Ruinas(game), "CV06" => Caverna(game), "CV07" => Mirante(game), _ => Acampamento(game)
        };
        Extras(area, game);
        Decorate(area);
        return area;
    }

    static Area Acampamento(Game game)
    {
        var a = new Area { Id = "CV01", Size = new(640, 512) };
        a.Ground.Add((new(0, 0, 640, 512), "6ab04c"));
        a.AddExit(new(288, 0, 64, 16), "CV02", 448, 580);
        a.Add("boat", 120, 460, 80, 20);
        a.Add("tent", 200, 270, 48, 24);
        a.Add("tent", 440, 270, 48, 24);
        a.Add("table", 240, 320, 32, 14, () => game.Say("Mesa de pesquisa: mapas e anotações sobre a Costa Verde."));
        a.Add("table", 410, 320, 32, 14, game.OpenBench);
        a.Add("chest", 470, 350, 16, 10, game.OpenChest);
        a.Add("save", 320, 290, 6, 6, game.Save);
        a.Add("archaeologist", 270, 340, 12, 8, game.Talk);
        a.Add("engineer", 380, 340, 12, 8, game.Engineer);
        for (var x = 24; x < 640; x += 40)
            if (Math.Abs(x - 320) > 48) a.Add("tree", x, 60, 10, 8);
        foreach (var (x, y) in new[] { (80, 200), (560, 220), (540, 430), (90, 320) })
        {
            a.Add("tree", x, y, 10, 8);
            a.Add("rock", x + 34, y + 20, 16, 8);
        }
        return a;
    }

    static void Pickups(Area a, Game game, string prefix, string kind, params (int X, int Y)[] at)
    {
        for (var i = 0; i < at.Length; i++)
            if (!game.Flags.Contains($"{prefix}:{i}"))
                a.Add(kind, at[i].X, at[i].Y).PickupId = $"{prefix}:{i}";
    }

    static void Breakable(Area a, Game game, string id, float x, float y, float w, float h)
    {
        if (game.Flags.Contains(id)) return;
        Prop rock = null!;
        rock = a.Add("breakable", x, y, w, h, () =>
        {
            if (!game.Flags.Contains("picareta")) { game.Say("Rochas rachadas. Uma picareta daria conta."); return; }
            game.Flags.Add(id);
            rock.Visible = false;
            rock.Solid = null;
            game.Burst(new(x, y - 16), Art.Hex("a1887f"));
        });
    }

    static void Forest(Area a, int gap)
    {
        for (var x = 24; x < a.Size.X; x += 36)
            if (Math.Abs(x - gap) > 52)
            {
                a.Add("tree", x, 56, 12, 8);
                a.Add("tree", x, a.Size.Y - 8, 12, 8);
            }
        for (var y = 100; y < a.Size.Y - 40; y += 44)
        {
            a.Add("tree", 20, y, 12, 8);
            a.Add("tree", a.Size.X - 20, y, 12, 8);
        }
    }

    static void Foes(Area a, string kind, int hp, float speed, params (int X, int Y)[] at)
    {
        foreach (var (x, y) in at)
            a.Enemies.Add(new Enemy { Kind = kind, Hp = hp, Speed = speed, Pos = new(x, y) });
    }

    static Area Baixa(Game game)
    {
        var a = new Area { Id = "CV03", Size = new(896, 768) };
        a.Ground.Add((new(0, 0, 896, 768), "6ab04c"));
        a.Ground.Add((new(432, 0, 32, 768), "d7b377"));
        a.AddExit(new(416, 752, 64, 16), "CV02", 448, 40);
        a.AddExit(new(416, 0, 64, 16), "CV04", 512, 720);
        foreach (var lake in new Rectangle[] { new(592, 176, 144, 96), new(240, 560, 112, 80) })
        {
            a.Ground.Add((lake, "2e86c1"));
            a.Walls.Add(lake);
        }
        Forest(a, 448);
        // Área secreta a oeste, fechada por GATE01
        foreach (var wall in new Rectangle[] { new(0, 272, 184, 12), new(0, 484, 184, 12), new(168, 272, 16, 80), new(168, 400, 16, 96) })
            a.Walls.Add(wall);
        for (var x = 40; x <= 176; x += 34) { a.Add("tree", x, 284); a.Add("tree", x, 496); }
        foreach (var y in new[] { 316, 350, 436, 468 }) a.Add("tree", 176, y);
        Breakable(a, game, "secreta", 176, 400, 24, 48);
        if (!game.Flags.Contains("coracao"))
        {
            Prop relic = null!;
            relic = a.Add("artifact", 80, 390, action: () =>
            {
                game.Flags.Add("coracao");
                relic.Visible = false;
                game.Say("Segredo encontrado! Relíquia vital: +1 de vida máxima.");
            });
        }
        foreach (var (x, y) in new[] { (600, 440), (650, 420), (700, 450) })
            a.Add("boulder", x, y, 40, 20, () => game.Say("Ruínas menores, cobertas de símbolos como o do artefato."));
        Pickups(a, game, "planta", "plant", (300, 200), (760, 340), (560, 620), (200, 690), (820, 130));
        Foes(a, "insect", 2, 50, (320, 320), (620, 340), (340, 140), (640, 600), (760, 520));
        return a;
    }

    static Area Profunda(Game game)
    {
        var a = new Area { Id = "CV04", Size = new(1024, 768) };
        a.Ground.Add((new(0, 0, 1024, 768), "4a8a3a"));
        a.Ground.Add((new(496, 0, 32, 768), "d7b377"));
        a.AddExit(new(480, 752, 64, 16), "CV03", 448, 40);
        a.Ground.Add((new(0, 384, 1024, 64), "2e86c1"));
        foreach (var water in new Rectangle[] { new(0, 384, 480, 64), new(544, 384, 480, 64) })
            a.Walls.Add(water);
        a.Ground.Add((new(480, 384, 64, 64), "8d6e63"));
        Forest(a, 512);
        Breakable(a, game, "ponte", 512, 424, 64, 24);
        Breakable(a, game, "caverna", 920, 250, 48, 32);
        a.Add("boulder", 920, 214, 56, 30, () =>
        {
            if (game.Flags.Contains("caverna")) game.Travel("CV06", new(384, 590));
            else game.Say("A entrada da caverna está atrás das rochas rachadas.");
        });
        a.AddExit(new(480, 0, 64, 16), "CV05", 384, 590);
        a.AddExit(new(0, 192, 16, 64), "CV07", 712, 320);
        a.Props.RemoveAll(p => p.Kind == "tree" && p.Pos.X < 40 && p.Pos.Y > 180 && p.Pos.Y < 290);
        Pickups(a, game, "cristal", "crystal", (860, 300), (300, 150), (120, 320), (700, 640));
        Foes(a, "beast", 4, 32, (300, 260), (700, 240), (820, 560), (240, 600));
        Foes(a, "insect", 2, 55, (600, 140), (400, 660));
        return a;
    }

    static Area Praia(Game game)
    {
        var a = new Area { Id = "CV02", Size = new(896, 640) };
        a.Ground.Add((new(0, 0, 896, 640), "e6cc8f"));
        a.Ground.Add((new(0, 0, 896, 192), "6ab04c"));
        foreach (var water in new Rectangle[] { new(0, 560, 352, 80), new(544, 560, 352, 80) })
        {
            a.Ground.Add((water, "2e86c1"));
            a.Walls.Add(water);
        }
        a.AddExit(new(416, 624, 64, 16), "CV01", 320, 56);
        a.AddExit(new(416, 0, 64, 16), "CV03", 448, 720);
        a.Add("boat", 690, 420, 80, 20, () => game.Say("Os destroços de um navio antigo."));
        if (!game.Flags.Contains("artefato"))
        {
            Prop? artifact = null;
            artifact = a.Add("artifact", 690, 450, action: () =>
            {
                game.Flags.Add("artefato");
                artifact!.Visible = false;
                game.Say("Você encontrou o primeiro artefato! Mostre-o ao Arqueólogo.");
            });
        }
        foreach (var (x, y) in new[] { (300, 350), (540, 300), (720, 500), (220, 240) })
            a.Enemies.Add(new Enemy { Pos = new(x, y) });
        var shells = new[] { (180, 400), (360, 520), (580, 470), (760, 260), (100, 540), (500, 220) };
        for (var i = 0; i < shells.Length; i++)
            if (!game.Flags.Contains($"concha:{i}"))
                a.Add("shell", shells[i].Item1, shells[i].Item2).PickupId = $"concha:{i}";
        // GATE02: caminho costeiro leste bloqueado
        foreach (var y in new[] { 288, 336, 384 })
            a.Add("gate", 872, y, 48, 48, () => game.Say("Rochas grandes demais. Seriam necessários explosivos."));
        foreach (var y in new[] { 200, 240, 440, 480, 520, 560 })
            a.Add("boulder", 872, y, 48, 40);
        foreach (var (x, y) in new[] { (120, 260), (260, 430), (600, 250), (780, 520), (160, 500) })
        {
            a.Add("palm", x, y, 8, 8);
            a.Add("rock", x + 48, y + 28, 16, 8);
        }
        for (var x = 32; x < 896; x += 48)
            if (Math.Abs(x - 448) > 56) a.Add("tree", x, 120, 10, 8);
        return a;
    }
}
