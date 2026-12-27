using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

partial class Game
{
    Vector2 velocity;
    bool mapOpen, vista;
    float fade;

    static readonly Dictionary<string, string> Names = new()
    {
        ["CV01"] = "Acampamento", ["CV02"] = "Praia", ["CV03"] = "Floresta Baixa", ["CV04"] = "Floresta Profunda",
        ["CV05"] = "Ruínas", ["CV06"] = "Caverna", ["CV07"] = "Mirante", ["CV08"] = "Bosque das Cerejeiras"
    };

    public void Travel(string dest, Vector2 arrival)
    {
        pos = arrival;
        velocity = Vector2.Zero;
        area = Areas.Load(dest, this);
        fade = 1;
        sparks.Clear();
        corpses.Clear();
        Write();
    }

    public void ShowVista()
    {
        vista = true;
        Flags.Add("vista");
        Say("Ao longe, o vulcão de outra ilha. A passagem marítima será a próxima aventura.");
    }

    void Workbench()
    {
        var got = "";
        if (Count("concha") >= 4 && Flags.Add("botas")) got += " Botas Ligeiras!";
        if (Count("planta") >= 5 && Flags.Add("mapa")) got += " Mapa (tecla M)!";
        if (Crystals >= 3 && Flags.Add("lamina")) got += " Lâmina de Cristal!";
        if (Flags.Contains("picareta") && Count("minerio") >= 4 && Flags.Add("picareta2")) got += " Picareta de Ferro!";
        string State(string flag, string cost) => Flags.Contains(flag) ? "pronto" : cost;
        Say((got == "" ? "Bancada." : "Criado:" + got) +
            $" Botas: {State("botas", "4 conchas")}. Mapa: {State("mapa", "5 plantas")}. Lâmina: {State("lamina", "3 cristais")}." +
            $"|Picareta de Ferro: {State("picareta2", "picareta + 4 minérios da caverna")}.");
    }

    void DrawMap(Rectangle box)
    {
        var s = Math.Min(box.Width / area.Size.X, box.Height / area.Size.Y);
        Rectangle Fit(Rectangle r) => new(box.X + r.X * s, box.Y + r.Y * s, r.Width * s, r.Height * s);
        MapRenderer.DrawMini(area.Map, box, s);
        foreach (var w in area.Walls) DrawRectangleRec(Fit(w), Color.DarkGray);
        void Dot(Vector2 p, Color c) => DrawRectangle((int)(box.X + p.X * s) - 1, (int)(box.Y + p.Y * s) - 1, 3, 3, c);
        foreach (var p in area.Props)
            if (p.Visible && (p.PickupId != null || p.Kind is "artifact" or "breakable" or "lever"))
                Dot(p.Pos, p.Kind == "breakable" ? Color.Brown : Color.Gold);
        foreach (var e in area.Enemies) Dot(e.Pos, Color.Red);
        Dot(pos, Color.White);
    }

    void DrawDarkness(Vector2 view)
    {
        if (area.Id == "CV06")
        {
            var eye = pos - view + new Vector2(240, 125);
            DrawRing(eye, 80, 115, 0, 360, 48, new Color(0, 0, 0, 130));
            DrawRing(eye, 115, 700, 0, 360, 48, new Color(0, 0, 0, 235));
        }
    }

    void DrawOverlay()
    {
        var boss = area.Enemies.Find(e => e.Kind == "boss");
        if (boss != null)
        {
            DrawText("Guardião das Profundezas", 175, 24, 10, Color.White);
            DrawRectangle(140, 36, 200, 6, Color.DarkGray);
            DrawRectangle(140, 36, boss.Hp * 10, 6, Color.Red);
        }
        if (Flags.Contains("mapa")) DrawMap(new(408, 22, 68, 56));
        if (mapOpen)
        {
            DrawRectangle(0, 0, 480, 270, new Color(10, 10, 20, 220));
            DrawMap(new(110, 30, 260, 210));
            DrawText(Names[area.Id] + " (M fecha)", 110, 14, 10, Color.White);
            DrawText("Acampamento > Praia > Floresta Baixa > Floresta Profunda", 90, 246, 10, Color.Gold);
            DrawText("Da Profunda: Ruínas (N), Caverna (L), Mirante (O)", 110, 258, 10, Color.Gold);
        }
        if (vista)
        {
            DrawRectangle(0, 0, 480, 200, new Color(120, 190, 235, 255));
            DrawRectangle(0, 140, 480, 60, new Color(40, 110, 170, 255));
            DrawTriangle(new(240, 50), new(150, 150), new(330, 150), new Color(75, 60, 70, 255));
            DrawTriangle(new(240, 50), new(222, 68), new(258, 68), Color.Orange);
            for (var i = 0; i < 4; i++)
                DrawCircle(245 + i * 12 + (int)(Math.Sin(GetTime() + i) * 4), 40 - i * 9, 7 + i * 2, Color.LightGray);
        }
        if (fade > 0) DrawRectangle(0, 0, 480, 270, new Color(0, 0, 0, (int)(fade * 255)));
    }
}
