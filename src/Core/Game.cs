using System.Numerics;
using System.Text.Json;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

record SaveData(string Area, float X, float Y, string[] Flags, Dictionary<string, int>? Items = null);

partial class Game
{
    const float Speed = 80;
    static readonly string SavePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ArquipelagoPerdido", "save.json");

    public HashSet<string> Flags = new();
    Area area;
    Vector2 pos = new(320, 340);
    string? message;
    int MaxHp => 5 + new[] { "coracao", "selo", "amuleto", "q:couraca_ok" }.Count(Flags.Contains);
    int hp = 5;
    float dash, dashWait;
    readonly List<(Vector2 P, Vector2 V, float Life, Color C)> sparks = new();
    public int Count(string prefix) => Flags.Count(f => f.StartsWith(prefix + ":"));
    public void Burst(Vector2 at, Color c)
    {
        for (var i = 0; i < 12; i++)
            sparks.Add((at, new Vector2(MathF.Cos(i * 0.52f), MathF.Sin(i * 0.52f)) * (30 + i % 3 * 20), 0.4f, c));
    }
    Vector2 facing = new(0, 1);
    float attack, invulnerable, walk;

    public Game()
    {
        area = Areas.Load("CV01", this);
        if (File.Exists(SavePath)) Load();
    }

    public void OpenBench() => Workbench();

    public void Say(string text)
    {
        pages.Clear();
        foreach (var page in text.Split('|')) pages.Enqueue(page);
        message = pages.Dequeue();
    }

    static Rectangle Feet(Vector2 p) => new(p.X - 5, p.Y - 6, 10, 6);

    public void Update(float dt)
    {
        if (UpdatePanel()) return;
        if (UpdateMenu()) return;
        if (IsKeyPressed(KeyboardKey.K)) Save();
        if (IsKeyPressed(KeyboardKey.L)) Load();
        fade = Math.Max(0, fade - dt * 4);
        if (Flags.Contains("mapa") && IsKeyPressed(KeyboardKey.M)) mapOpen = !mapOpen;
        if (mapOpen) return;
        if (IsKeyPressed(KeyboardKey.Tab)) listOpen = !listOpen;
        if (listOpen) return;
        shake = Math.Max(0, shake - dt);
        for (var i = corpses.Count - 1; i >= 0; i--)
        {
            var c = corpses[i];
            corpses[i] = (c.Kind, c.Pos, c.Life - dt);
            if (c.Life <= dt) corpses.RemoveAt(i);
        }
        if (faint > 0)
        {
            faint -= dt;
            if (faint > 0) return;
            faint = 0;
            hp = MaxHp;
            Travel("CV01", MapLoader.Spawn("CV01", "start"));
            Say("Você desmaiou e foi levado de volta ao acampamento.");
            return;
        }
        if (message != null)
        {
            if (IsKeyPressed(KeyboardKey.E)) { message = pages.Count > 0 ? pages.Dequeue() : null; vista = false; }
            return;
        }
        if (IsKeyPressed(KeyboardKey.E)) Interact();
        dash = Math.Max(0, dash - dt);
        boost = Math.Max(0, boost - dt);
        dashWait = Math.Max(0, dashWait - dt);
        if (IsKeyPressed(KeyboardKey.LeftShift) && dashWait == 0) { dash = 0.15f; dashWait = 0.6f; Audio.Play("dash"); }
        for (var i = sparks.Count - 1; i >= 0; i--)
        {
            var s = sparks[i];
            sparks[i] = (s.P + s.V * dt, s.V, s.Life - dt, s.C);
            if (s.Life <= dt) sparks.RemoveAt(i);
        }

        attack = Math.Max(0, attack - dt);
        invulnerable = Math.Max(0, invulnerable - dt);
        if (IsKeyDown(KeyboardKey.Space) && attack == 0) Attack();

        var dir = new Vector2(
            Axis(KeyboardKey.D, KeyboardKey.Right) - Axis(KeyboardKey.A, KeyboardKey.Left),
            Axis(KeyboardKey.S, KeyboardKey.Down) - Axis(KeyboardKey.W, KeyboardKey.Up));
        if (dir != Vector2.Zero && (int)((walk + dt) / 0.3f) != (int)(walk / 0.3f)) Audio.Play("step");
        walk = dir == Vector2.Zero ? 0 : walk + dt;
        if (dir != Vector2.Zero) facing = Vector2.Normalize(dir);
        var wanted = dir == Vector2.Zero ? Vector2.Zero : facing * (Flags.Contains("botas") ? 115 : 85) * (boost > 0 ? 1.3f : 1);
        velocity = Vector2.Lerp(velocity, wanted, 1 - MathF.Exp(-20 * dt));
        var move = (dash > 0 ? facing * 250 : velocity) * dt;
        if (!area.Blocked(Feet(pos + new Vector2(move.X, 0)))) pos.X += move.X;
        if (!area.Blocked(Feet(pos + new Vector2(0, move.Y)))) pos.Y += move.Y;

        foreach (var item in area.Props)
            if (item.Visible && item.PickupId != null && Vector2.Distance(item.Pos, pos) < 12)
            {
                if (item.PickupId == "erva")
                {
                    if (Get("erva") >= 9) continue;
                    Items["erva"] = Get("erva") + 1;
                }
                else Flags.Add(item.PickupId);
                item.Visible = false;
                Burst(item.Pos, Color.Gold);
                Audio.Play("pickup");
            }

        UpdateEnemies(dt);
        if (hp <= 0)
        {
            faint = 1.5f;
            return;
        }

        var exit = area.Exits.Find(e => CheckCollisionRecs(Feet(pos), e.Rect));
        if (exit != null)
        {
            Travel(exit.Dest, MapLoader.Spawn(exit.Dest, exit.Spawn));
        }
    }

    void Attack()
    {
        attack = 0.3f;
        Audio.Play("attack");
        foreach (var e in area.Enemies)
            if (Vector2.Distance(e.Pos, pos + facing * 14) < (e.Kind == "boss" ? 28 : 16) + (Flags.Contains("lamina") ? 8 : 0))
                Hit(e);
        if (area.Enemies.Any(c => c.Kind == "boss" && c.Hp <= 0))
        {
            Flags.Add("guardiao");
            area.Reveal("guardiao");
            Say("O Guardião das Profundezas caiu! Algo brilha na câmara.");
        }
        foreach (var c in area.Enemies.Where(c => c.Hp <= 0)) {
            corpses.Add((c.Kind, c.Pos, 0.4f));
            var mission = c.Kind == "crab" ? "q:pincas" : c.Kind == "beast" ? "q:couraca" : null;
            if (mission != null && Flags.Contains(mission)) Items["kill_" + c.Kind] = Get("kill_" + c.Kind) + 1;
        }
        area.Enemies.RemoveAll(c => c.Hp <= 0);
    }

    static int Axis(KeyboardKey a, KeyboardKey b) => IsKeyDown(a) || IsKeyDown(b) ? 1 : 0;

    bool Near(Prop p)
    {
        var point = p.Solid is { } r
            ? Vector2.Clamp(pos, new(r.X, r.Y), new(r.X + r.Width, r.Y + r.Height)) : p.Pos;
        return p.Visible && p.Action != null && Vector2.Distance(point, pos) < 24;
    }

    void Interact() => area.Props.Where(Near)
        .OrderBy(p => Vector2.Distance(p.Pos, pos))
        .FirstOrDefault()?.Action!();

    public void Save()
    {
        if (area.Id == "CV01") hp = MaxHp;
        Say(Write() ? "Progresso salvo." : "Não foi possível salvar.");
    }

    bool Write()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
            var data = new SaveData(area.Id, pos.X, pos.Y, Flags.ToArray(), Items);
            File.WriteAllText(SavePath, JsonSerializer.Serialize(data));
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    void Load()
    {
        if (!File.Exists(SavePath)) { Say("Nenhum jogo salvo."); return; }
        try
        {
            var data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(SavePath));
            if (data?.Area == null || data.Flags == null) { Say("Salvamento inválido."); return; }
            Flags = data.Flags.ToHashSet();
            Items = data.Items ?? new();
            boost = 0;
            panel = Panel.None;
            sparks.Clear();
            pos = new(data.X, data.Y);
            hp = MaxHp;
            invulnerable = 1;
            area = Areas.Load(data.Area, this);
            message = null;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            Say("Não foi possível carregar.");
        }
    }

    Vector2 cam;

    public void Draw()
    {
        var goal = new Vector2(Math.Clamp(pos.X, 240, area.Size.X - 240),
                               Math.Clamp(pos.Y, 135, area.Size.Y - 135));
        cam = Vector2.Distance(cam, goal) > 150 ? goal : Vector2.Lerp(cam, goal, 1 - MathF.Exp(-10 * GetFrameTime()));
        var view = new Vector2(MathF.Round(cam.X), MathF.Round(cam.Y))
            + (shake > 0 ? new Vector2(GetRandomValue(-3, 3), GetRandomValue(-3, 3)) : Vector2.Zero);
        var time = GetTime();

        BeginMode2D(new Camera2D(new(240, 135), view, 0, 1));
        MapRenderer.Draw(area.Map, view, above: false);
        for (var x = Math.Max(0, (int)(view.X - 240) / 16); x <= (view.X + 240) / 16 && x < area.Map.Width; x++)
            for (var y = Math.Max(0, (int)(view.Y - 135) / 16); y <= (view.Y + 135) / 16 && y < area.Map.Height; y++)
                if (area.Map.IsWater(x, y))
                {
                    var wave = (int)(MathF.Sin((float)time * 2 + x * 0.8f + y) * 3);
                    DrawRectangle(x * 16 + 4 + wave, y * 16 + 4 + (x * 5 + y * 3) % 8, 7, 1, Art.Hex("7fc4ea"));
                    DrawFoam(x, y);
                }

        DrawTelegraphs();
        var items = area.Props.Where(p => p.Visible).Select(p => (p.Kind, p.Pos))
            .Concat(area.Enemies.Select(c => (c.Kind, Pos: c.Pos)))
            .Append((Kind: "player", Pos: pos)).OrderBy(i => i.Pos.Y);
        DrawCorpses();
        foreach (var (kind, at) in items) DrawActor(kind, at);
        MapRenderer.Draw(area.Map, view, above: true);
        if (attack > 0.15f)
        {
            var angle = MathF.Atan2(facing.Y, facing.X) * 180 / MathF.PI;
            DrawRing(pos - new Vector2(0, 10), 13, 19, angle - 60, angle + 60, 12, new Color(255, 255, 255, 200));
        }
        foreach (var p in area.Props)
            if (message == null && Near(p))
                DrawText("E", (int)p.Pos.X - 2, (int)p.Pos.Y - 46 + (int)(Math.Sin(time * 5) * 2), 10, Color.Yellow);
        foreach (var c in area.Enemies)
            if (c.Flash > 0) DrawCircleV(c.Pos - new Vector2(0, 6), 8, new Color(255, 255, 255, 150));
        foreach (var s in sparks) DrawRectangle((int)s.P.X, (int)s.P.Y, 2, 2, s.C);
        DrawStuns();
        DrawPetals();
        EndMode2D();
        DrawDarkness(view);

        DrawRectangle(4, 4, MaxHp * 11 + 7, 16, new Color(20, 20, 30, 190));
        DrawText($"Poções {Get("pocao")} (Q)   Cereja {Get("pocao_cereja")} (R)   Mochila (I)", 8, 23, 10, Color.White);
        for (var i = 0; i < MaxHp; i++)
        {
            var c = i < hp ? Color.Red : Color.DarkGray;
            var hx = 9 + i * 11;
            DrawRectangle(hx, 8, 3, 3, c); DrawRectangle(hx + 4, 8, 3, 3, c);
            DrawRectangle(hx, 10, 7, 3, c); DrawRectangle(hx + 2, 13, 3, 2, c);
        }
        DrawText(Names[area.Id], Math.Min(190, 290 - MeasureText(Names[area.Id], 10)), 6, 10, Color.White);
        DrawText($"Conchas {Count("concha")}  Plantas {Count("planta")}  Cristais {Crystals}", 300, 6, 10, Color.White);
        DrawOverlay();
        if (message == null) DrawText("Objetivo: " + Objective() + "  (Tab)", 8, 256, 10, Color.Gold);
        if (message != null) DrawBox(message);
        DrawPanel();
        DrawHurt();
        DrawList();
        DrawMenu();
    }

    static void DrawBox(string text)
    {
        DrawRectangle(40, 205, 400, 58, new Color(20, 20, 30, 235));
        DrawRectangleLines(40, 205, 400, 58, Color.Gold);
        string line = "";
        var y = 213;
        foreach (var word in text.Split(' '))
        {
            var next = line == "" ? word : line + " " + word;
            if (MeasureText(next, 10) > 380)
            {
                DrawText(line, 50, y, 10, Color.White);
                line = word;
                y += 13;
            }
            else line = next;
        }
        DrawText(line, 50, y, 10, Color.White);
    }
}
