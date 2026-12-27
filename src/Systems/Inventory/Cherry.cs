using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

// Cerejas, poção de cereja e Picareta de Ferro
partial class Game
{
    float boost;

    public bool PickCherries()
    {
        if (Get("cereja") >= 9) { Say("Você já carrega cerejas demais."); return false; }
        Items["cereja"] = Math.Min(9, Get("cereja") + 2);
        Audio.Play("pickup");
        return true;
    }

    void CraftCherry()
    {
        if (Get("cereja") < 3) note = "Precisa de 3 cerejas.";
        else if (Get("pocao_cereja") >= 3) note = "Não cabem mais poções de cereja.";
        else { Items["cereja"] -= 3; Items["pocao_cereja"] = Get("pocao_cereja") + 1; note = "Poção de cereja criada!"; Audio.Play("pickup"); }
    }

    void DrinkCherry()
    {
        if (Get("pocao_cereja") == 0) { note = "Sem poção de cereja."; return; }
        Items["pocao_cereja"]--;
        hp = MaxHp;
        boost = 10;
        Burst(pos, Color.Pink);
        Audio.Play("pickup");
        note = "Vida cheia e mais velocidade por 10s!";
    }

    public void OpenEast()
    {
        if (!Flags.Contains("picareta2"))
        {
            Say($"Rochas grandes demais para a picareta comum. Forje a Picareta de Ferro na bancada com 4 minérios da caverna ({Math.Min(Count("minerio"), 4)}/4).");
            return;
        }
        Flags.Add("leste");
        Travel("CV02", pos);
        Say("A Picareta de Ferro abriu o caminho para o leste!");
    }

    void DrawPetals()
    {
        if (area.Id != "CV08") return;
        var t = (float)GetTime();
        for (var i = 0; i < 60; i++)
        {
            var x = (i * 137 + t * (8 + i % 5 * 3)) % area.Size.X;
            var y = (i * 89 + t * (18 + i % 7 * 3)) % area.Size.Y;
            DrawRectangle((int)(x + MathF.Sin(t * 2 + i) * 6), (int)y, 3, 2, Art.Hex("ffc1d9"));
        }
    }
}
