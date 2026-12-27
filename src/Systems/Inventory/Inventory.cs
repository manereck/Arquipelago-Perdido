using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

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
            if (IsKeyPressed(KeyboardKey.R)) DrinkCherry();
            if (!IsKeyPressed(KeyboardKey.I)) return false;
            panel = Panel.Bag;
            note = "";
            return true;
        }
        if (IsKeyPressed(KeyboardKey.Escape) || IsKeyPressed(KeyboardKey.I) || IsKeyPressed(KeyboardKey.E)) panel = Panel.None;
        else if (panel == Panel.Bag)
        {
            if (IsKeyPressed(KeyboardKey.C)) Craft();
            if (IsKeyPressed(KeyboardKey.V)) CraftCherry();
            if (IsKeyPressed(KeyboardKey.R)) DrinkCherry();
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
