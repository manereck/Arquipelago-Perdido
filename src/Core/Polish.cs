using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

static partial class Areas
{
    // Enfeites sem colisão, sempre nos mesmos lugares em cada área
    static void Decorate(Area a)
    {
        string[] kinds = a.Id switch
        {
            "CV02" => ["d_star", "d_pebble", "d_tuft"],
            "CV05" => ["d_rubble", "d_tuft", "d_pebble", "d_bush"],
            "CV06" => ["d_stalagmite", "d_glow", "d_pebble", "d_rubble"],
            _ => ["d_tuft", "d_bush", "d_mushroom", "d_flower", "d_tuft"]
        };
        var random = new Random(a.Id[^1] * 977);
        var taken = a.Props.Select(p => p.Pos).ToList();
        for (var i = 0; i < 700; i++)
        {
            var at = new Vector2(random.Next(24, (int)a.Size.X - 24), random.Next(40, (int)a.Size.Y - 16));
            var ground = a.Ground.Last(g => Raylib.CheckCollisionPointRec(at, g.Rect)).Color;
            if (ground is "2e86c1" or "d7b377" or "8d6e63") continue;
            if (taken.Any(p => Vector2.Distance(p, at) < 30)) continue;
            taken.Add(at);
            a.Add(kinds[random.Next(kinds.Length)], at.X, at.Y);
        }
    }
}

partial class Game
{
    readonly Queue<string> pages = new();
    readonly List<(string Kind, Vector2 Pos, float Life)> corpses = new();
    float shake, faint;
    bool listOpen;

    int Crystals => Count("cristal") + Count("cristal2") + Count("cristal3");

    public void Talk()
    {
        var stories = new (string Flag, string Text)[]
        {
            ("artefato", "Arqueólogo: Este símbolo não é natural. Alguém viveu nesta ilha!|Arqueólogo: Ele parece uma chave. Há mecanismos nas Ruínas, ao norte, que podem reagir a ele."),
            ("coracao", "Arqueólogo: Essa relíquia ainda pulsa... O povo daqui sabia guardar vida em pedra."),
            ("selo", "Arqueólogo: O Selo Antigo! Sol, lua e onda: eles contavam o tempo pelas marés.|Arqueólogo: Um povo navegador. Talvez tenham partido para outras ilhas."),
            ("relicario", "Arqueólogo: Um mapa gravado em pedra! A ilha do vulcão não é uma lenda.|Arqueólogo: O Guardião protegia o caminho até ela. Suba ao Mirante e veja com seus olhos."),
            ("vista", "Arqueólogo: Então você viu o vulcão. Vou preparar o barco. A expedição está só começando!")
        };
        var fresh = stories.Where(s => Flags.Contains(s.Flag) && Flags.Add("contou:" + s.Flag)).Select(s => s.Text).ToList();
        if (fresh.Count > 0) { Say(string.Join("|", fresh)); return; }
        if (ArchaeologistQuest()) return;
        var last = stories.LastOrDefault(s => Flags.Contains(s.Flag)).Text;
        Say(last?.Split('|')[^1] ?? "Arqueólogo: Vá à praia ao norte e procure algo brilhando perto do naufrágio.");
    }

    (string Text, bool Done)[] Steps() =>
    [
        ("Ache o artefato na praia", Flags.Contains("artefato")),
        ($"Colete plantas na Floresta Baixa ({Math.Min(Count("planta"), 3)}/3)", Count("planta") >= 3),
        ("Pegue a picareta com o Engenheiro", Flags.Contains("picareta")),
        ("Quebre as rochas da ponte", Flags.Contains("ponte")),
        ("Abra a entrada da caverna", Flags.Contains("caverna")),
        ("Derrote o Guardião", Flags.Contains("guardiao")),
        ("Recupere o artefato do Guardião", Flags.Contains("relicario")),
        ("Veja o vulcão no Mirante", Flags.Contains("vista")),
        ("Conte a descoberta ao Arqueólogo", Flags.Contains("contou:vista"))
    ];

    // Primeiro passo pendente depois do mais avançado já feito
    string Objective()
    {
        var steps = Steps();
        var last = Array.FindLastIndex(steps, s => s.Done);
        var next = steps.Skip(last + 1).Concat(steps).FirstOrDefault(s => !s.Done);
        return next.Text ?? "Costa Verde concluída!";
    }

    void DrawList()
    {
        if (!listOpen) return;
        var steps = Steps();
        DrawRectangle(90, 40, 300, 190, new Color(20, 20, 30, 240));
        DrawText("Objetivos (Tab fecha)", 104, 50, 10, Color.Gold);
        for (var i = 0; i < steps.Length; i++)
            DrawText((steps[i].Done ? "[x] " : "[  ] ") + steps[i].Text, 104, 70 + i * 17, 10, steps[i].Done ? Color.Green : Color.White);
    }

    void DrawSword()
    {
        var swing = attack > 0 ? (1 - attack / 0.3f) * 160 - 80 : 35;
        var angle = MathF.Atan2(facing.Y, facing.X) + swing * MathF.PI / 180;
        var dir = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        var hand = pos + new Vector2(facing.X * 5, -9);
        DrawLineEx(hand, hand + dir * 4, 3, Art.Hex("5d4037"));
        DrawLineEx(hand + dir * 4, hand + dir * (Flags.Contains("lamina") ? 17 : 13), 2,
            Flags.Contains("lamina") ? Art.Hex("4dd0e1") : Art.Hex("cfd8dc"));
    }

    void DrawActor(string kind, Vector2 at)
    {
        var t = (float)GetTime() + at.X * 0.07f;
        var wave = MathF.Sin(t * 9);
        switch (kind)
        {
            case "player":
                var hidden = faint == 0 && invulnerable > 0 && (int)(invulnerable * 10) % 2 == 1;
                var frame = walk == 0 ? "player" : "player" + (1 + (int)(walk * 8) % 2);
                var fall = faint > 0 ? Math.Min(1, (1.5f - faint) * 2) * 90 : 0;
                if (facing.Y < -0.5f && faint == 0) DrawSword();
                Art.Draw(frame, at, facing.X < 0, hidden, rot: fall);
                if (facing.Y >= -0.5f && faint == 0) DrawSword();
                break;
            case "bat" or "insect":
                Art.Draw(kind, at - new Vector2(0, 5 + MathF.Sin(t * 4) * 3), sx: 1 - Math.Abs(wave) * 0.35f);
                break;
            case "crab" or "beast":
                Art.Draw(kind, at + new Vector2(wave, 0), sy: 1 + wave * 0.1f);
                break;
            case "boss":
                Art.Draw(kind, at, sx: 1 - wave * 0.02f, sy: 1 + MathF.Sin(t * 3) * 0.05f);
                break;
            default:
                Art.Draw(kind, at);
                if (kind == "artifact" && (int)(t * 3) % 2 == 0)
                    DrawRectangle((int)at.X + 4, (int)at.Y - 14, 2, 2, Color.White);
                break;
        }
    }

    void DrawCorpses()
    {
        foreach (var c in corpses)
            Art.Draw(c.Kind, c.Pos, sx: 1 + (0.4f - c.Life), sy: c.Life / 0.4f);
    }

    void DrawFoam(int x, int y)
    {
        bool Land(int i, int j)
        {
            var p = new Vector2(i * 16 + 8, j * 16 + 8);
            return p.X > 0 && p.Y > 0 && p.X < area.Size.X && p.Y < area.Size.Y
                && area.Ground.Last(g => CheckCollisionPointRec(p, g.Rect)).Color != "2e86c1";
        }
        var w = (int)(MathF.Sin((float)GetTime() * 3 + x + y) * 1.5f) + 2;
        var foam = new Color(230, 245, 255, 210);
        if (Land(x, y - 1)) DrawRectangle(x * 16, y * 16, 16, w, foam);
        if (Land(x, y + 1)) DrawRectangle(x * 16, y * 16 + 16 - w, 16, w, foam);
        if (Land(x - 1, y)) DrawRectangle(x * 16, y * 16, w, 16, foam);
        if (Land(x + 1, y)) DrawRectangle(x * 16 + 16 - w, y * 16, w, 16, foam);
    }

    void DrawHurt()
    {
        if (shake > 0) DrawRectangle(0, 0, 480, 270, new Color(200, 0, 0, (int)(shake * 250)));
        if (faint <= 0) return;
        DrawRectangle(0, 0, 480, 270, new Color(0, 0, 0, (int)(255 * Math.Clamp(1.4f - faint, 0, 1))));
        Center("Você desmaiou...", 120, 20, Color.White);
    }
}
