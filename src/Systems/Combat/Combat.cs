using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

// Estados: 0 persegue, 1 prepara, 2 investe, 3 atordoado/recua
partial class Game
{
    record Move(float Sight, float Trigger, float Windup, float Time, float Speed, float Rest);

    Move MoveOf(Enemy e) => e.Kind switch
    {
        "boss" => new(260, 130, e.Hp <= 10 ? 0.75f : 1f, 0.45f, 240, 1.5f),
        "beast" => new(120, 70, 0.6f, 0.35f, 180, 1.2f),
        "bat" => new(90, 90, 0.4f, 0.5f, 160, 1f),
        "insect" => new(110, 0, 0, 0, 0, 0.7f),
        "dragon" => new(190, 150, 0.8f, 0.2f, 0, 1.8f),
        _ => new(95, 36, 0.35f, 0.18f, 160, 0.8f)
    };

    bool TryMove(Enemy e, Vector2 step)
    {
        var next = e.Pos + step;
        var flies = e.Kind is "bat" or "insect" or "dragon";
        var free = flies
            ? next.X > 8 && next.Y > 8 && next.X < area.Size.X - 8 && next.Y < area.Size.Y - 8
            : !area.Blocked(Feet(next));
        if (free) e.Pos = next;
        return free;
    }

    static void Set(Enemy e, int state, float timer) { e.State = state; e.Timer = timer; }

    void UpdateEnemies(float dt)
    {
        foreach (var e in area.Enemies)
        {
            var m = MoveOf(e);
            e.Flash = Math.Max(0, e.Flash - dt);
            e.Timer -= dt;
            var to = pos - e.Pos;
            var dist = to.Length();
            var dir = dist > 1 ? to / dist : Vector2.Zero;

            if (e.State == 0 && dist < m.Sight)
            {
                var step = dir;
                if (e.Kind == "insect") step += new Vector2(-dir.Y, dir.X) * MathF.Sin((float)GetTime() * 7 + e.Pos.X * 0.05f) * 1.2f;
                if (e.Kind == "crab") step = new(dir.X * 1.3f, dir.Y * 0.5f);
                if (e.Kind != "bat" && (e.Kind != "dragon" || dist > 80)) TryMove(e, step * e.Speed * dt);
                if (m.Windup > 0 && dist < m.Trigger && e.Timer <= 0)
                {
                    e.Dir = dir;
                    Set(e, 1, m.Windup);
                    Audio.Play("charge");
                }
            }
            else if (e.State == 1 && e.Timer <= 0)
            {
                Set(e, 2, m.Time);
                if (e.Kind == "dragon") Breathe(e);
            }
            else if (e.State == 2)
            {
                var hitWall = !TryMove(e, e.Dir * m.Speed * dt);
                if (hitWall || e.Timer <= 0) Set(e, 3, m.Rest);
            }
            else if (e.State == 3)
            {
                if (e.Kind is "bat" or "insect") TryMove(e, -dir * e.Speed * dt);
                if (e.Timer <= 0) Set(e, 0, e.Kind == "boss" ? 1.6f : 0.6f);
            }

            var reach = e.Kind == "boss" ? 22 : e.Kind == "dragon" ? 16 : 11;
            if (e.State != 3 && Vector2.Distance(e.Pos, pos) < reach && invulnerable == 0)
            {
                hp--;
                shake = 0.3f;
                invulnerable = 1.2f;
                Audio.Play("hurt");
                var away = pos - e.Pos;
                away = away.Length() > 0.1f ? Vector2.Normalize(away) : new(0, 1);
                for (var i = 0; i < 4; i++)
                    if (!area.Blocked(Feet(pos + away * 5))) pos += away * 5;
                if (e.Kind == "insect") Set(e, 3, m.Rest);
            }
        }
    }

    void Hit(Enemy e)
    {
        // A pinça do caranguejo bloqueia golpes vindos de baixo (de frente)
        var d = pos - e.Pos;
        if (e.Kind == "crab" && e.State == 0 && d.Y > Math.Abs(d.X))
        {
            Burst(e.Pos - new Vector2(0, 6), Color.Gray);
            Audio.Play("block");
            return;
        }
        e.Hp -= Flags.Contains("lamina") ? 2 : 1;
        e.Flash = 0.2f;
        Burst(e.Pos - new Vector2(0, 6), Color.White);
        Audio.Play("hit");
        // Knockback: maior em inimigos leves; o chefe recua mais quando atordoado
        var push = e.Kind != "boss" ? 18 : e.State == 3 ? 12 : e.State == 2 ? 0 : 6;
        for (var i = 0; i < push; i += 3) TryMove(e, facing * 3);
    }

    void DrawTelegraphs()
    {
        foreach (var e in area.Enemies.Where(e => e.State == 1))
        {
            var m = MoveOf(e);
            var alpha = (int)(GetTime() * 10) % 2 == 0 ? 150 : 70;
            DrawLineEx(e.Pos, e.Pos + e.Dir * (e.Kind == "dragon" ? 150 : m.Speed * m.Time), e.Kind == "boss" ? 30 : 10, new Color(255, 40, 40, alpha));
            DrawCircleV(e.Pos - new Vector2(0, 8), e.Kind == "boss" ? 30 : 11, new Color(255, 60, 60, alpha));
        }
    }

    void DrawStuns()
    {
        foreach (var e in area.Enemies.Where(e => e.State == 3 && e.Kind is "boss" or "beast" or "crab"))
            for (var i = 0; i < 3; i++)
            {
                var a = (float)GetTime() * 5 + i * 2.1f;
                var top = e.Kind == "boss" ? 54 : 18;
                DrawRectangle((int)(e.Pos.X + MathF.Cos(a) * 10), (int)(e.Pos.Y - top + MathF.Sin(a) * 3), 3, 3, Color.Yellow);
            }
    }
}
