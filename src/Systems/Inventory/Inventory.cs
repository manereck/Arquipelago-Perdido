using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

static partial class Areas
{
    static void Extras(Area a, Game game)
    {
        // Ervas voltam a crescer sempre que você entra na área
        (int X, int Y)[] herbs = a.Id switch
        {
            "CV02" => [(200, 300), (620, 480)],
            "CV03" => [(360, 420), (560, 240), (820, 600)],
            "CV04" => [(200, 560), (800, 140), (620, 620)],
            _ => []
        };
        foreach (var (x, y) in herbs) a.Add("herb", x, y).PickupId = "erva";

        (string Area, int X, int Y)[] chests =
            [("CV02", 40, 530), ("CV03", 850, 720), ("CV04", 60, 720), ("CV05", 700, 600), ("CV07", 730, 130)];
        foreach (var c in chests.Where(c => c.Area == a.Id))
        {
            var id = "tesouro:" + c.Area;
            if (game.Flags.Contains(id)) continue;
            Prop chest = null!;
            chest = a.Add("chest", c.X, c.Y, action: () => { chest.Visible = false; game.OpenTreasure(id); });
            a.Add("tree", c.X - 14, c.Y + 14); // esconde parte do baú
        }

        (int X, int Y)? stele = a.Id switch { "CV03" => (650, 500), "CV05" => (200, 560), "CV07" => (400, 310), _ => null };
        if (stele is { } s)
            a.Add("stele", s.X, s.Y, 12, 8, () =>
            {
                game.Flags.Add("inscr:" + a.Id);
                game.Say(a.Id switch
                {
                    "CV03" => "Inscrição: \"Viemos pelo mar, seguindo a fumaça da montanha.\"",
                    "CV05" => "Inscrição: \"Erguemos um guardião para vigiar o caminho.\"",
                    _ => "Inscrição: \"Quando a terra tremeu, partimos em busca de outra praia.\""
                });
            });
    }
}

partial class Game
{
    public Dictionary<string, int> Items = new();
    enum Panel { None, Bag, Chest }
    Panel panel;
    string note = "";

    int Get(string key) => Items.GetValueOrDefault(key);
    int PotionLimit => Flags.Contains("q:pincas_ok") ? 5 : 3;

    // O que não cabe na mochila vai para o baú do acampamento
    void Give(string key, int amount)
    {
        var limit = key == "pocao" ? PotionLimit : 9;
        var kept = Math.Min(amount, limit - Get(key));
        Items[key] = Get(key) + kept;
        Items["bau_" + key] = Get("bau_" + key) + amount - kept;
    }

    public void OpenChest() { panel = Panel.Chest; note = ""; }

    public void OpenTreasure(string id)
    {
        if (!Flags.Add(id)) return;
        Give("erva", 3);
        Give("pocao", 1);
        var extra = id == "tesouro:CV07" && Flags.Add("amuleto") ? " E um Amuleto: +1 de vida máxima!" : "";
        Audio.Play("pickup");
        Say($"Baú escondido ({Count("tesouro")}/5): 3 ervas e 1 poção.{extra}");
    }

    void Drink()
    {
        if (Get("pocao") == 0) note = "Sem poções.";
        else if (hp >= MaxHp) note = "A vida já está cheia.";
        else
        {
            Items["pocao"]--;
            hp = Math.Min(MaxHp, hp + 3);
            Burst(pos - new Vector2(0, 10), Color.Green);
            Audio.Play("pickup");
            note = "Vida recuperada.";
        }
    }

    void Craft()
    {
        if (Get("erva") < 2) note = "Precisa de 2 ervas.";
        else if (Get("pocao") >= PotionLimit) note = "Não cabem mais poções.";
        else { Items["erva"] -= 2; Items["pocao"] = Get("pocao") + 1; note = "Poção criada!"; Audio.Play("pickup"); }
    }

    void Transfer(string from, string to, int limit)
    {
        if (Get(from) == 0 || Get(to) >= limit) { note = "Nada a mover ou sem espaço."; return; }
        Items[from]--;
        Items[to] = Get(to) + 1;
        Audio.Play("menu");
    }

    bool UpdatePanel()
    {
        if (screen != Screen.Play || message != null || faint > 0) return false;
        if (panel != Panel.None) fade = 0;
        if (panel == Panel.None)
        {
            if (IsKeyPressed(KeyboardKey.Q)) Drink();
            if (!IsKeyPressed(KeyboardKey.I)) return false;
            panel = Panel.Bag;
            note = "";
            return true;
        }
        if (IsKeyPressed(KeyboardKey.Escape) || IsKeyPressed(KeyboardKey.I) || IsKeyPressed(KeyboardKey.E)) panel = Panel.None;
        else if (panel == Panel.Bag)
        {
            if (IsKeyPressed(KeyboardKey.C)) Craft();
            if (IsKeyPressed(KeyboardKey.Q)) Drink();
        }
        else
        {
            if (IsKeyPressed(KeyboardKey.One)) Transfer("erva", "bau_erva", 99);
            if (IsKeyPressed(KeyboardKey.Two)) Transfer("bau_erva", "erva", 9);
            if (IsKeyPressed(KeyboardKey.Three)) Transfer("pocao", "bau_pocao", 99);
            if (IsKeyPressed(KeyboardKey.Four)) Transfer("bau_pocao", "pocao", PotionLimit);
        }
        return true;
    }

    string Quest(string id, string name, int have, int need) =>
        Flags.Contains(id + "_ok") ? $"{name}: concluída" :
        Flags.Contains(id) ? $"{name}: {Math.Min(have, need)}/{need}" : $"{name}: não iniciada";

    void DrawPanel()
    {
        if (panel == Panel.None) return;
        DrawRectangle(50, 26, 380, 222, new Color(20, 20, 30, 245));
        DrawRectangleLines(50, 26, 380, 222, Color.Gold);
        List<string> lines;
        if (panel == Panel.Bag)
        {
            var gear = string.Join(", ", new[] { ("picareta", "picareta"), ("botas", "botas"), ("mapa", "mapa"), ("lamina", "lâmina"), ("amuleto", "amuleto"), ("q:couraca_ok", "couraça") }
                .Where(g => Flags.Contains(g.Item1)).Select(g => g.Item2));
            lines =
            [
                "MOCHILA",
                $"Ervas curativas: {Get("erva")}/9     Poções: {Get("pocao")}/{PotionLimit}",
                $"Conchas {Count("concha")}/6   Plantas {Count("planta")}/5   Cristais {Crystals}",
                "Equipamento: " + (gear == "" ? "nenhum" : gear),
                $"Baús escondidos: {Count("tesouro")}/5",
                "", "MISSÕES",
                Quest("q:pincas", "Pinças (caranguejos)", Get("kill_crab"), 5),
                Quest("q:couraca", "Couraça (besouros)", Get("kill_beast"), 4),
                Quest("q:pedras", "Pedras que falam (inscrições)", Count("inscr"), 3),
                "", "C: criar poção (2 ervas)   Q: beber   I: fechar"
            ];
        }
        else lines =
        [
            "BAÚ DO ACAMPAMENTO", "",
            $"Com você: {Get("erva")} ervas, {Get("pocao")} poções",
            $"No baú: {Get("bau_erva")} ervas, {Get("bau_pocao")} poções", "",
            "1: guardar erva     2: pegar erva",
            "3: guardar poção    4: pegar poção", "", "E: fechar"
        ];
        lines.Add(note);
        for (var i = 0; i < lines.Count; i++)
            DrawText(lines[i], 64, 34 + i * 16, 10, i == 0 || lines[i] == "MISSÕES" ? Color.Gold : Color.White);
    }

    public void Engineer()
    {
        if (!Flags.Contains("picareta"))
        {
            if (Count("planta") >= 3) { Flags.Add("picareta"); Say("Engenheiro: Com essas fibras fiz o cabo. A picareta é sua!"); }
            else Say($"Engenheiro: Traga 3 plantas da Floresta Baixa para a picareta ({Count("planta")}/3).");
        }
        else if (!Flags.Contains("q:pincas_ok"))
            Mission("q:pincas", Get("kill_crab") >= 5, "Engenheiro: Derrote 5 caranguejos e eu faço uma bolsa maior para poções.",
                "Engenheiro: Ótimo! Agora você carrega 5 poções.");
        else if (!Flags.Contains("q:couraca_ok"))
            Mission("q:couraca", Get("kill_beast") >= 4, "Engenheiro: As cascas dos besouros dão uma boa couraça. Derrote 4.",
                "Engenheiro: Couraça pronta: +1 de vida máxima!");
        else Say("Engenheiro: Seu equipamento está em dia. Use a bancada para as melhorias.");
    }

    void Mission(string id, bool ready, string ask, string thanks)
    {
        if (Flags.Add(id)) { Say(ask); return; }
        if (!ready) { Say(ask + "|Abra a mochila com I para ver o progresso."); return; }
        Flags.Add(id + "_ok");
        Say(thanks);
    }

    bool ArchaeologistQuest()
    {
        if (Flags.Contains("q:pedras_ok")) return false;
        var started = !Flags.Add("q:pedras");
        if (started && Count("inscr") >= 3)
        {
            Flags.Add("q:pedras_ok");
            Give("pocao", 3);
            Say("Arqueólogo: Fumaça, guardião, partida... eles fugiram do vulcão!|Arqueólogo: Tome 3 poções. Se não couberem, estarão no baú.");
        }
        else Say($"Arqueólogo: Procure 3 pedras com inscrições: na Floresta Baixa, nas Ruínas e no Mirante ({Count("inscr")}/3).");
        return true;
    }
}
