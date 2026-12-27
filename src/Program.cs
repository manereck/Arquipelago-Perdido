using Arquipelago;
using Raylib_cs;
using static Raylib_cs.Raylib;

SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
InitWindow(1440, 810, "Arquipélago Perdido");
SetTargetFPS(144);
Art.Load();
Audio.Load();
SetExitKey(KeyboardKey.Null);
var screen = LoadRenderTexture(480, 270);
SetTextureFilter(screen.Texture, TextureFilter.Point);
var game = new Game();

while (!WindowShouldClose() && !game.Quit)
{
    if (IsKeyPressed(KeyboardKey.F11)) ToggleBorderlessWindowed();
    game.PlayMusic();
    game.Update(Math.Min(GetFrameTime(), 0.05f));

    BeginTextureMode(screen);
    ClearBackground(Color.Black);
    game.Draw();
    EndTextureMode();

    // Mantém a proporção em qualquer tamanho de janela
    var scale = Math.Min(GetScreenWidth() / 480f, GetScreenHeight() / 270f);
    float w = 480 * scale, h = 270 * scale;
    BeginDrawing();
    ClearBackground(Color.Black);
    DrawTexturePro(screen.Texture, new(0, 0, 480, -270),
        new((GetScreenWidth() - w) / 2, (GetScreenHeight() - h) / 2, w, h), new(0, 0), 0, Color.White);
    EndDrawing();
}

Audio.Unload();
MapLoader.Unload();
Art.Unload();
UnloadRenderTexture(screen);
CloseWindow();
