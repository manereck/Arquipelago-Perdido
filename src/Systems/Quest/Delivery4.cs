using Raylib_cs;

namespace Arquipelago;

static partial class Areas
{
    public static void AddRelic(Area a, Game game)
    {
        Prop relic = null!;
        relic = a.Add("artifact", 384, 130, action: () =>
        {
            game.Flags.Add("relicario");
            relic.Visible = false;
            game.Say("Artefato antigo recuperado! Ele mostra uma ilha com um vulcão. Vá ao Mirante, a oeste da Floresta Profunda.");
        });
    }

    static Area Ruinas(Game game)
    {
        var a = new Area { Id = "CV05", Size = new(768, 640) };
        a.Ground.Add((new(0, 0, 768, 640), "6ab04c"));
        a.Ground.Add((new(128, 96, 512, 448), "8a8f78"));
        a.AddExit(new(352, 624, 64, 16), "CV04", 512, 40);
        Forest(a, 384);
        foreach (var x in new[] { 160, 256, 512, 608 })
            foreach (var y in new[] { 180, 320, 460 }) a.Add("pillar", x, y, 18, 10);
        a.Add("table", 384, 460, 32, 14, () => game.Say("Inscrição: \"Primeiro nasce o SOL, depois a LUA o segue, e por fim a ONDA responde.\""));
        var next = 0;
        foreach (var (x, order, name) in new[] { (320, 1, "LUA"), (384, 2, "ONDA"), (448, 0, "SOL") })
            a.Add("lever", x, 280, 10, 8, () =>
            {
                if (game.Flags.Contains("selo")) game.Say("O mecanismo já foi resolvido.");
                else if (!game.Flags.Contains("artefato")) game.Say("O mecanismo não reage. Parece precisar de um artefato.");
                else if (order != next) { next = 0; game.Say($"Símbolo {name}. Ordem errada, o mecanismo voltou ao início."); }
                else if (++next < 3) game.Say($"Símbolo {name}. Algo estalou...");
                else { game.Flags.Add("selo"); game.Say("O mecanismo abriu um compartimento: Selo Antigo, +1 de vida máxima!"); }
            });
        return a;
    }

    static Area Caverna(Game game)
    {
        var a = new Area { Id = "CV06", Size = new(768, 640) };
        a.Ground.Add((new(0, 0, 768, 640), "3a3440"));
        a.AddExit(new(352, 624, 64, 16), "CV04", 920, 275);
        foreach (var x in new[] { 0, 448 })
        {
            a.Walls.Add(new Rectangle(x, 272, 320, 32));
            for (var i = 20; i < 320; i += 36) a.Add("boulder", x + i, 312);
        }
        Pickups(a, game, "cristal3", "crystal", (80, 120), (690, 130), (100, 440), (660, 500), (300, 370), (480, 80));
        Pickups(a, game, "cristal2", "crystal", (60, 560), (700, 360));
        Foes(a, "beast", 4, 34, (200, 420), (560, 440));
        Foes(a, "bat", 2, 55, (150, 540), (620, 560), (400, 380));
        if (!game.Flags.Contains("guardiao")) Foes(a, "boss", 20, 38, (384, 140));
        else if (!game.Flags.Contains("relicario")) AddRelic(a, game);
        return a;
    }

    static Area Mirante(Game game)
    {
        var a = new Area { Id = "CV07", Size = new(768, 640) };
        a.Ground.Add((new(0, 0, 768, 640), "4a8a3a"));
        a.Ground.Add((new(128, 288, 640, 64), "d7b377"));
        a.Ground.Add((new(0, 0, 128, 640), "2e86c1"));
        a.Walls.Add(new Rectangle(0, 0, 128, 640));
        a.AddExit(new(752, 288, 16, 64), "CV04", 40, 224);
        for (var y = 40; y < 640; y += 40) a.Add("rock", 136, y);
        for (var x = 200; x < 740; x += 60)
        {
            a.Add("boulder", x, 230, 48, 30);
            a.Add("boulder", x, 450, 48, 30);
        }
        a.Add("save", 170, 330, 6, 6, game.ShowVista);
        return a;
    }
}
