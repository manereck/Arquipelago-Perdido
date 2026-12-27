namespace Arquipelago;

// Todas as áreas vêm de mapas do Tiled
static class Areas
{
    public static readonly Dictionary<string, string> Files = new()
    {
        ["CV01"] = "CV01_Acampamento.tmj", ["CV02"] = "CV02_Praia.tmj", ["CV03"] = "CV03_Floresta_Baixa.tmj",
        ["CV04"] = "CV04_Floresta_Profunda.tmj", ["CV05"] = "CV05_Ruinas.tmj", ["CV06"] = "CV06_Caverna.tmj",
        ["CV07"] = "CV07_Mirante.tmj", ["CV08"] = "CV08_Bosque_Cerejeiras.tmj"
    };

    public static Area Load(string id, Game game) =>
        MapLoader.Load(Files.ContainsKey(id) ? id : "CV01", game);
}
