using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

// Bolas de fogo dos dragões, rastro de velocidade e o gato do acampamento
partial class Game
{
    float rush;
    bool catLeft;
    readonly List<(Vector2 P, Vector2 V, float Life)> fireballs = new();

    void UpdateExtras(float dt)
    {
        rush = Math.Max(0, rush - dt);
        if ((rush > 0 || boost > 0) && velocity.Length() > 20 && GetRandomValue(0, 2) == 0)
            sparks.Add((pos - new Vector2(0, 4), -velocity * 0.2f, 0.25f, Color.SkyBlue));

        foreach (var cat in area.Props.Where(p => p.Kind == "cat"))
        {
            // passeia perto de casa e para quando o jogador chega perto
            if (Vector2.Distance(cat.Pos, pos) < 34) continue;
            var next = 190 + MathF.Sin((float)GetTime() * 0.4f) * 34;
            if (Math.Abs(next - cat.Pos.X) > 0.05f) catLeft = next < cat.Pos.X;
            cat.Pos.X += Math.Clamp(next - cat.Pos.X, -20 * dt, 20 * dt);
        }

        for (var i = fireballs.Count - 1; i >= 0; i--)
        {
            var f = fireballs[i];
            f = (f.P + f.V * dt, f.V, f.Life - dt);
            fireballs[i] = f;
            var hit = Vector2.Distance(f.P, pos - new Vector2(0, 8)) < 11;
            if (hit && invulnerable == 0)
            {
                hp--;
                invulnerable = 1.2f;
                shake = 0.3f;
                Audio.Play("hurt");
            }
            if (hit || f.Life <= 0) fireballs.RemoveAt(i);
        }
    }

    void Breathe(Enemy e)
    {
        var mouth = e.Pos - new Vector2(0, 14);
        fireballs.Add((mouth, Vector2.Normalize(pos - new Vector2(0, 8) - mouth) * 140, 1.6f));
    }

    public void PetCat()
    {
        Burst(pos - new Vector2(0, 20), Color.Pink);
        Say("Miau! O gato preto ronrona e se esfrega na sua perna.");
    }

    void DrawFire()
    {
        foreach (var f in fireballs)
        {
            DrawCircleV(f.P, 6, Color.Red);
            DrawCircleV(f.P, 4, Color.Orange);
            DrawCircleV(f.P, 2, Color.Yellow);
        }
    }
}
