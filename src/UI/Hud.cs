using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

partial class Game
{
    static void Frame(int x, int y, int w, int h)
    {
        DrawRectangle(x + 2, y + 2, w, h, new Color(0, 0, 0, 90));
        DrawRectangle(x, y, w, h, new Color(32, 30, 48, 238));
        DrawRectangleLines(x, y, w, h, Art.Hex("c9a45c"));
        DrawRectangleLines(x + 2, y + 2, w - 4, h - 4, Art.Hex("5a4a3a"));
    }

    static void Slot(int x, int y, string icon, string label, bool owned)
    {
        DrawRectangle(x, y, 40, 36, Art.Hex("45405c"));
        DrawRectangleLines(x, y, 40, 36, owned ? Art.Hex("c9a45c") : Color.DarkGray);
        Art.Icon(icon, x + 10, y + 3, 20, owned ? Color.White : new Color(70, 70, 80, 255));
        DrawText(label, x + 20 - MeasureText(label, 10) / 2, y + 25, 10, owned ? Color.White : Color.Gray);
    }

    void DrawHud()
    {
        Frame(4, 4, Math.Max(108, MaxHp * 11 + 12), 46);
        for (var i = 0; i < MaxHp; i++) Art.Icon("heart", 10 + i * 11, 9, 10, i < hp ? Color.White : new Color(70, 70, 80, 255));
        Art.Icon("potion", 9, 23, 16);
        DrawText($"{Get("pocao")} Q", 27, 27, 10, Color.White);
        Art.Icon("cpotion", 58, 23, 16);
        DrawText($"{Get("pocao_cereja")} R", 76, 27, 10, Color.White);
        // barra do dash e do bônus de velocidade
        DrawRectangle(10, 42, 96, 3, Color.DarkGray);
        DrawRectangle(10, 42, (int)(96 * (1 - dashWait / 0.6f)), 3, Color.SkyBlue);
        var fast = Math.Max(rush, boost);
        if (fast > 0) DrawText($"Veloz {MathF.Ceiling(fast)}s", 10, 54, 10, Color.SkyBlue);

        var name = Names[area.Id];
        var width = MeasureText(name, 10) + 20;
        var left = Math.Min(240 - width / 2, 306 - width);
        Frame(left, 4, width, 18);
        DrawText(name, left + 10, 8, 10, Art.Hex("ffe7a8"));

        (string Icon, int Value)[] stock = [("shell", Count("concha")), ("plant", Count("planta")), ("crystal", Crystals), ("ore", Count("minerio")), ("cherry", Get("cereja"))];
        Frame(312, 4, 164, 18);
        for (var i = 0; i < stock.Length; i++)
        {
            Art.Icon(stock[i].Icon, 318 + i * 32, 7, 12);
            DrawText($"{stock[i].Value}", 333 + i * 32, 8, 10, Color.White);
        }

        if (message != null) return;
        var goal = Objective();
        var size = MeasureText(goal, 10);
        Frame(4, 247, size + 110, 19);
        DrawText(goal, 12, 252, 10, Color.White);
        DrawText("Tab  I  M", size + 46, 252, 10, Art.Hex("c9a45c"));
    }

    void DrawList()
    {
        if (!listOpen) return;
        DrawRectangle(0, 0, 480, 270, new Color(0, 0, 0, 150));
        Frame(6, 16, 254, 238);
        Frame(266, 16, 208, 238);
        DrawText("JORNADA", 18, 24, 10, Color.Gold);
        DrawText("MISSÕES", 278, 24, 10, Color.Gold);
        var steps = Steps();
        for (var i = 0; i < steps.Length; i++)
        {
            var y = 42 + i * 19;
            DrawRectangleLines(16, y, 9, 9, Color.Gray);
            if (steps[i].Done) DrawRectangle(18, y + 2, 5, 5, Color.Green);
            DrawText(steps[i].Text, 30, y, 10, steps[i].Done ? Color.Gray : Color.White);
        }
        (string Who, string Id, string Name, int Have, int Need)[] quests =
        [
            ("Engenheiro", "q:pincas", "Pinças: caranguejos", Get("kill_crab"), 5),
            ("Engenheiro", "q:couraca", "Couraça: besouros", Get("kill_beast"), 4),
            ("Arqueólogo", "q:pedras", "Pedras: inscrições", Count("inscr"), 3)
        ];
        for (var i = 0; i < quests.Length; i++)
        {
            var q = quests[i];
            bool done = Flags.Contains(q.Id + "_ok"), on = Flags.Contains(q.Id);
            var have = Math.Min(q.Have, q.Need);
            var y = 44 + i * 52;
            DrawText(q.Name, 278, y, 10, Color.White);
            DrawText(done ? "Concluída" : on ? $"{have}/{q.Need} - {q.Who}" : $"Fale com o {q.Who}", 278, y + 13, 10, done ? Color.Green : Color.LightGray);
            DrawRectangle(278, y + 27, 180, 5, Color.DarkGray);
            DrawRectangle(278, y + 27, done ? 180 : on ? 180 * have / q.Need : 0, 5, done ? Color.Green : Color.Gold);
        }
        DrawText($"Baús escondidos: {Count("tesouro")}/5", 278, 210, 10, Color.White);
        DrawText("Tab fecha", 278, 234, 10, Color.Gray);
    }

    void DrawPanel()
    {
        if (panel == Panel.None) return;
        DrawRectangle(0, 0, 480, 270, new Color(0, 0, 0, 150));
        Frame(60, 16, 360, 238);
        if (panel == Panel.Bag)
        {
            DrawText("MOCHILA", 74, 26, 10, Color.Gold);
            (string Icon, int N)[] items = [("herb", Get("erva")), ("potion", Get("pocao")), ("cherry", Get("cereja")), ("cpotion", Get("pocao_cereja")),
                ("shell", Count("concha")), ("plant", Count("planta")), ("crystal", Crystals), ("ore", Count("minerio"))];
            for (var i = 0; i < items.Length; i++) Slot(74 + i * 42, 40, items[i].Icon, $"{items[i].N}", items[i].N > 0);
            DrawText("EQUIPAMENTO", 74, 88, 10, Color.Gold);
            (string Flag, string Icon, string Name)[] gear = [("picareta", "pick", "Picar."), ("picareta2", "pick2", "Ferro"), ("botas", "boot", "Botas"),
                ("mapa", "scroll", "Mapa"), ("lamina", "blade", "Lâmina"), ("amuleto", "artifact", "Amul."), ("q:couraca_ok", "boulder", "Courac.")];
            for (var i = 0; i < gear.Length; i++) Slot(74 + i * 42, 102, gear[i].Icon, gear[i].Name, Flags.Contains(gear[i].Flag));
            DrawText("RECEITAS", 74, 150, 10, Color.Gold);
            DrawText("C: 2 ervas = poção (+3 de vida)", 74, 165, 10, Color.White);
            DrawText("V: 3 cerejas = poção de cereja (cura tudo e acelera)", 74, 180, 10, Color.White);
            DrawText("Q: beber poção     R: beber cereja     I: fechar", 74, 204, 10, Color.LightGray);
        }
        else
        {
            DrawText("BAÚ DO ACAMPAMENTO", 74, 26, 10, Color.Gold);
            DrawText("Com você", 130, 48, 10, Color.White);
            DrawText("No baú", 290, 48, 10, Color.White);
            Slot(120, 62, "herb", $"{Get("erva")}", true); Slot(166, 62, "potion", $"{Get("pocao")}", true);
            Slot(270, 62, "herb", $"{Get("bau_erva")}", true); Slot(316, 62, "potion", $"{Get("bau_pocao")}", true);
            DrawText("1: guardar erva       2: pegar erva", 120, 128, 10, Color.White);
            DrawText("3: guardar poção      4: pegar poção", 120, 146, 10, Color.White);
            DrawText("E: fechar", 120, 178, 10, Color.LightGray);
        }
        DrawText(note, 74, 232, 10, Color.Green);
    }
}
