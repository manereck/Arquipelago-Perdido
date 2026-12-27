using Raylib_cs;
using static Raylib_cs.Raylib;

namespace Arquipelago;

// Sons e músicas sintetizados em código
static class Audio
{
    const int Rate = 22050;
    static readonly Dictionary<string, Sound> Sounds = new();
    public static int MusicVolume = 5, EffectsVolume = 7;
    static string current = "";

    static Sound Make(float[] samples)
    {
        var stream = new MemoryStream();
        var w = new BinaryWriter(stream);
        w.Write("RIFF"u8); w.Write(36 + samples.Length * 2); w.Write("WAVEfmt "u8);
        w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(Rate); w.Write(Rate * 2);
        w.Write((short)2); w.Write((short)16); w.Write("data"u8); w.Write(samples.Length * 2);
        foreach (var v in samples) w.Write((short)(Math.Clamp(v, -1, 1) * 30000));
        var wave = LoadWaveFromMemory(".wav", stream.ToArray());
        var sound = LoadSoundFromWave(wave);
        UnloadWave(wave);
        return sound;
    }

    // Tom que desliza de uma frequência a outra; noise mistura chiado
    static float[] Tone(float from, float to, float seconds, float gain, float noise = 0)
    {
        var data = new float[(int)(Rate * seconds)];
        var random = new Random(1);
        float phase = 0;
        for (var i = 0; i < data.Length; i++)
        {
            var t = i / (float)data.Length;
            phase += (from + (to - from) * t) / Rate;
            var wave = MathF.Sin(phase * MathF.Tau) * (1 - noise) + ((float)random.NextDouble() * 2 - 1) * noise;
            data[i] = wave * gain * (1 - t) * Math.Min(1, i / 100f);
        }
        return data;
    }

    static float[] Song(float beat, params int[] notes) => notes.SelectMany(n =>
    {
        var f = n < 0 ? 0 : 220 * MathF.Pow(2, n / 12f);
        return Tone(f, f, beat, n < 0 ? 0 : 0.25f);
    }).ToArray();

    public static void Load()
    {
        InitAudioDevice();
        Sounds["attack"] = Make(Tone(600, 200, 0.12f, 0.3f, 0.6f));
        Sounds["hit"] = Make(Tone(220, 80, 0.12f, 0.6f, 0.3f));
        Sounds["hurt"] = Make(Tone(400, 100, 0.3f, 0.6f));
        Sounds["block"] = Make(Tone(1400, 1200, 0.1f, 0.4f));
        Sounds["charge"] = Make(Tone(120, 500, 0.5f, 0.4f, 0.1f));
        Sounds["pickup"] = Make(Tone(500, 1200, 0.18f, 0.4f));
        Sounds["dash"] = Make(Tone(300, 700, 0.12f, 0.25f, 0.8f));
        Sounds["step"] = Make(Tone(90, 60, 0.05f, 0.2f, 0.7f));
        Sounds["menu"] = Make(Tone(700, 700, 0.06f, 0.3f));
        Sounds["calm"] = Make(Song(0.35f, 3, 7, 10, 7, 5, 8, 12, 8, 3, 7, 10, 15, 14, 10, 7, -1));
        Sounds["forest"] = Make(Song(0.3f, 0, 3, 7, 3, 5, 3, 0, -1, -2, 2, 5, 2, 3, 2, -2, -1));
        Sounds["dark"] = Make(Song(0.5f, -12, -11, -12, -5, -12, -11, -6, -1));
    }

    public static void Play(string name)
    {
        SetSoundVolume(Sounds[name], EffectsVolume / 10f);
        PlaySound(Sounds[name]);
    }

    public static void Music(string name)
    {
        if (current != name && current != "") StopSound(Sounds[current]);
        current = name;
        SetSoundVolume(Sounds[name], MusicVolume / 10f);
        if (!IsSoundPlaying(Sounds[name])) PlaySound(Sounds[name]);
    }

    public static void Unload()
    {
        foreach (var s in Sounds.Values) UnloadSound(s);
        CloseAudioDevice();
    }
}
