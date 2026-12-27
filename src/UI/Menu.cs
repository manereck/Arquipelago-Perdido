using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

partial class Game
{
    enum Screen { Title, Play, Pause, Controls, Confirm }
    Screen screen = Screen.Title, back = Screen.Title;
    int choice;
    public bool Quit;

    string[] Options() => screen switch
    {
        Screen.Title => [File.Exists(SavePath) ? "Continuar" : "Jogar", "Novo jogo", "Controles", "Música", "Efeitos", "Sair"],
        Screen.Pause => ["Continuar", "Salvar jogo", "Controles", "Música", "Efeitos", "Menu principal", "Sair"],
        Screen.Confirm => ["Cancelar", "Apagar e começar"],
        _ => ["Voltar"]
    };

    void Open(Screen next) { screen = next; choice = 0; }

    void NewGame()
    {
        Flags.Clear();
        Items.Clear();
        panel = Panel.None;
        hp = 5;
        message = null;
        mapOpen = vista = listOpen = false;
        faint = shake = 0;
        Travel("CV01", MapLoader.Spawn("CV01", "start"));
        Open(Screen.Play);
    }

    bool UpdateMenu()
    {
        var escape = IsKeyPressed(KeyboardKey.Escape);
        if (screen == Screen.Play)
        {
            if (escape || IsKeyPressed(KeyboardKey.P)) Open(Screen.Pause);
            return screen != Screen.Play;
        }
        var options = Options();
        var move = (IsKeyPressed(KeyboardKey.S) || IsKeyPressed(KeyboardKey.Down) ? 1 : 0)
                 - (IsKeyPressed(KeyboardKey.W) || IsKeyPressed(KeyboardKey.Up) ? 1 : 0);
        if (move != 0) { choice = (choice + move + options.Length) % options.Length; Audio.Play("menu"); }
        var side = (IsKeyPressed(KeyboardKey.D) || IsKeyPressed(KeyboardKey.Right) ? 1 : 0)
                 - (IsKeyPressed(KeyboardKey.A) || IsKeyPressed(KeyboardKey.Left) ? 1 : 0);
        var pick = options[choice];
        if (side != 0 && pick == "Música") Audio.MusicVolume = Math.Clamp(Audio.MusicVolume + side, 0, 10);
        if (side != 0 && pick == "Efeitos") { Audio.EffectsVolume = Math.Clamp(Audio.EffectsVolume + side, 0, 10); Audio.Play("menu"); }
        if (escape)
        {
            if (screen == Screen.Pause) Open(Screen.Play);
            else if (screen is Screen.Controls or Screen.Confirm) Open(back);
            return true;
        }
        if (!IsKeyPressed(KeyboardKey.Enter) && !IsKeyPressed(KeyboardKey.E)) return true;
        Audio.Play("menu");
        switch (pick)
        {
            case "Continuar" or "Jogar": Open(Screen.Play); break;
            case "Novo jogo":
                if (File.Exists(SavePath)) { back = Screen.Title; Open(Screen.Confirm); }
                else NewGame();
                break;
            case "Apagar e começar": NewGame(); break;
            case "Controles": back = screen; Open(Screen.Controls); break;
            case "Cancelar" or "Voltar": Open(back); break;
            case "Salvar jogo": Save(); Open(Screen.Play); break;
            case "Menu principal": Write(); Open(Screen.Title); break;
            case "Sair":
                if (screen == Screen.Pause) Write();
                Quit = true;
                break;
        }
        return true;
    }

    static void Center(string text, int y, int size, Color color) =>
        DrawText(text, 240 - MeasureText(text, size) / 2, y, size, color);

    void DrawMenu()
    {
        if (screen == Screen.Play) return;
        DrawRectangle(0, 0, 480, 270, new Color(10, 20, 35, 225));
        Center("ARQUIPÉLAGO PERDIDO", 30, 30, Color.Gold);
        Center(screen == Screen.Pause ? "Pausa" : screen == Screen.Confirm ? "Isso apaga o progresso salvo." : "Costa Verde", 66, 10, Color.LightGray);
        if (screen == Screen.Controls)
        {
            string[] lines = ["WASD ou setas: andar", "Espaço: atacar     Shift: esquivar", "E: interagir   I: mochila   Q/R: poções   M: mapa-múndi",
                "Tab: objetivos     K: salvar     L: carregar     Esc ou P: pausa", "F11: tela cheia"];
            for (var i = 0; i < lines.Length; i++) Center(lines[i], 90 + i * 18, 10, Color.White);
        }
        var options = Options();
        var top = screen == Screen.Controls ? 200 : 96;
        for (var i = 0; i < options.Length; i++)
        {
            var text = options[i] switch
            {
                "Música" => $"Música  < {Audio.MusicVolume} >",
                "Efeitos" => $"Efeitos  < {Audio.EffectsVolume} >",
                var other => other
            };
            Center(i == choice ? $"> {text} <" : text, top + i * 18, 10, i == choice ? Color.Yellow : Color.White);
        }
        Center("W/S escolhe   A/D ajusta   Enter confirma", 250, 10, Color.Gray);
    }

    public void PlayMusic() => Audio.Music(screen == Screen.Title ? "calm" : area.Id switch
    {
        "CV03" or "CV04" => "forest", "CV05" or "CV06" => "dark", _ => "calm"
    });
}
