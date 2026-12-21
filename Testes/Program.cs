// Testes das regras do pátio, só com os carros em memória: não abrem banco nem sobem o app.
// Rodar: dotnet run --project Testes
using App.Models;
using MongoDB.Bson;

var falhas = 0;

void Confere(string descricao, bool passou)
{
    if (!passou) falhas++;
    Console.WriteLine($"{(passou ? "ok    " : "FALHOU")} {descricao}");
}

Carro NovoCarroNoPatio(string placa, int dias, decimal custo = 30_000m) => new()
{
    Id = ObjectId.GenerateNewId().ToString(),
    Modelo = "Teste",
    Placa = placa,
    PlacaChave = Carro.ChaveDaPlaca(placa),
    Custo = custo,
    Entrada = Relogio.Hoje.AddDays(-dias)
};

// Dias parados
Confere("entrou hoje: 0 dias", NovoCarroNoPatio("AAA1111", 0).DiasParado == 0);
Confere("entrou há 45 dias: 45 dias", NovoCarroNoPatio("AAA1111", 45).DiasParado == 45);

// Custo de 1,5% ao mês, proporcional aos dias
Confere("30 dias de R$ 30.000 = R$ 450", NovoCarroNoPatio("AAA1111", 30).CustoParado == 450m);
Confere("60 dias de R$ 30.000 = R$ 900", NovoCarroNoPatio("AAA1111", 60).CustoParado == 900m);
Confere("10 dias de R$ 30.000 = R$ 150", NovoCarroNoPatio("AAA1111", 10).CustoParado == 150m);
Confere("arredonda no centavo: 7 dias de R$ 12.345 = R$ 43,21",
    NovoCarroNoPatio("AAA1111", 7, 12_345m).CustoParado == 43.21m);

// Quatro etapas prontas
{
    var patio = new PatioMemoria();
    var id = patio.Incluir(NovoCarroNoPatio("TST1A11", 1))!;
    Carro Ler() => patio.Listar().Single(c => c.Id == id);

    foreach (var etapa in Carro.NomesDasEtapas.Take(3)) patio.Marcar(id, etapa, true);
    Confere("com três etapas ainda não está na vitrine", !Ler().NaVitrine);

    patio.Marcar(id, Carro.NomesDasEtapas[3], true);
    Confere("com as quatro etapas está na vitrine", Ler().NaVitrine);
}

// Placa repetida
{
    var patio = new PatioMemoria();
    var antes = patio.Listar().Count;
    Confere("placa nova entra", patio.Incluir(NovoCarroNoPatio("TST1234", 1)) != null);
    Confere("placa repetida não entra", patio.Incluir(NovoCarroNoPatio("TST1234", 1)) == null);
    Confere("a mesma placa em Mercosul não entra", patio.Incluir(NovoCarroNoPatio("TST1C34", 1)) == null);
    Confere("só um carro a mais na pista", patio.Listar().Count == antes + 1);
}

// Carro vendido
{
    var patio = new PatioMemoria();
    var id = patio.Incluir(NovoCarroNoPatio("TST2B22", 1))!;
    var antes = patio.Listar().Count;

    Confere("vender tira o carro da pista", patio.Vender(id) && patio.Listar().All(c => c.Id != id));
    Confere("vender de novo não conta", !patio.Vender(id) && patio.Listar().Count == antes - 1);
    Confere("a placa vendida pode voltar", patio.Incluir(NovoCarroNoPatio("TST2B22", 0)) != null);
}

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} teste(s) falharam.");
return falhas == 0 ? 0 : 1;
