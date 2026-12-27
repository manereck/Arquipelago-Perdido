namespace Arquipelago;

// Liga o interaction_id do mapa ao comportamento
static class Interactions
{
    public static Action Bind(Game game, Area area, Prop prop, string id, Func<string, string?> text)
    {
        var flag = text("hide_flag") ?? "";
        var message = text("text") ?? "";
        return id switch
        {
            "message" or "research_table" => () => game.Say(message != "" ? message : "Mesa de pesquisa: mapas e anotações sobre a Costa Verde."),
            "bench" => game.OpenBench,
            "chest" => game.OpenChest,
            "save" => game.Save,
            "archaeologist" => game.Talk,
            "engineer" => game.Engineer,
            "vista" => game.ShowVista,
            "east_gate" => game.OpenEast,
            "cat" => game.PetCat,
            "cherry" => () =>
            {
                if (!game.PickCherries()) return;
                prop.Kind = "sakura";
                prop.Action = null;
            },
            "collect" => () =>
            {
                game.Flags.Add(flag);
                prop.Visible = false;
                game.Say(message);
            },
            "treasure" => () => { prop.Visible = false; game.OpenTreasure(flag); },
            "stele" => () => { game.Flags.Add("inscr:" + area.Id); game.Say(message); },
            "breakable" => () =>
            {
                if (!game.Flags.Contains("picareta")) { game.Say("Rochas rachadas. Uma picareta daria conta."); return; }
                game.Flags.Add(flag);
                prop.Visible = false;
                prop.Solid = null;
                game.Burst(prop.Pos - new System.Numerics.Vector2(0, 16), Art.Hex("a1887f"));
            },
            "cave" => () =>
            {
                if (game.Flags.Contains("caverna")) game.Travel("CV06", MapLoader.Spawn("CV06", "from_CV04"));
                else game.Say("A entrada da caverna está atrás das rochas rachadas.");
            },
            "lever" => () => Lever(game, area, int.Parse(text("order") ?? "0"), text("symbol") ?? "?"),
            _ => throw new InvalidDataException($"{area.Id}: interaction_id desconhecido: {id}")
        };
    }

    static void Lever(Game game, Area area, int order, string name)
    {
        if (game.Flags.Contains("selo")) game.Say("O mecanismo já foi resolvido.");
        else if (!game.Flags.Contains("artefato")) game.Say("O mecanismo não reage. Parece precisar de um artefato.");
        else if (order != area.PuzzleStep) { area.PuzzleStep = 0; game.Say($"Símbolo {name}. Ordem errada, o mecanismo voltou ao início."); }
        else if (++area.PuzzleStep < 3) game.Say($"Símbolo {name}. Algo estalou...");
        else { game.Flags.Add("selo"); game.Say("O mecanismo abriu um compartimento: Selo Antigo, +1 de vida máxima!"); }
    }
}
