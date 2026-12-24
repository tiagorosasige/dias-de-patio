using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using VendaERP.Core;

namespace App.Models
{
    public enum Carroceria { Hatch, Sedan, Picape, Suv }

    // Os instantes são gravados em UTC, como o MongoDB faz, e exibidos no horário de Brasília.
    public class EtapaCarro
    {
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? FeitaEm { get; set; }

        // Última marcação ou desmarcação, para ignorar o clique repetido.
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? AlteradaEm { get; set; }
    }

    public class Carro : Entity
    {
        public const decimal TaxaAoMes = 0.015m;
        public static readonly string[] NomesDasEtapas = { "Lavagem", "Mecânica", "Documento", "Fotos" };
        public static readonly TimeSpan IntervaloDoCliqueRepetido = TimeSpan.FromSeconds(1);

        // Teto de carros na tela. Passou disso, aparecem os parados há mais tempo.
        public const int MaximoNaTela = 500;

        public string Modelo { get; set; } = "";
        public string Placa { get; set; } = "";

        // A mesma placa nos dois padrões (ABC1234 e ABC1C34) tem a mesma chave.
        public string PlacaChave { get; set; } = "";

        [BsonRepresentation(BsonType.String)]
        public Carroceria Carroceria { get; set; }

        public string Cor { get; set; } = "";

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Custo { get; set; }

        // Só a data, sem hora.
        [BsonDateTimeOptions(DateOnly = true)]
        public DateTime Entrada { get; set; }

        public Dictionary<string, EtapaCarro> Etapas { get; set; } =
            NomesDasEtapas.ToDictionary(nome => nome, _ => new EtapaCarro());

        // Fica false na venda. O carro continua gravado.
        public bool NaPista { get; set; } = true;

        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? VendidoEm { get; set; }

        public int DiasParado => (Relogio.Hoje - Entrada.Date).Days;

        public bool Feita(string etapa) => Etapas.TryGetValue(etapa, out var e) && e.FeitaEm != null;

        public bool NaVitrine => NomesDasEtapas.All(Feita);

        // 1,5% do custo a cada 30 dias, proporcional aos dias parados, sem juros sobre juros.
        public decimal CustoParado =>
            Math.Round(Custo * TaxaAoMes * DiasParado / 30m, 2, MidpointRounding.AwayFromZero);

        public static string ChaveDaPlaca(string placa)
        {
            // Na conversão para o Mercosul, o 5º caractere troca o número 0-9 pela letra A-J.
            var letras = placa.ToCharArray();
            if (letras.Length == 7 && letras[4] is >= 'A' and <= 'J')
                letras[4] = (char)('0' + (letras[4] - 'A'));
            return new string(letras);
        }

        public Carro Copia()
        {
            var copia = (Carro)MemberwiseClone();
            copia.Etapas = Etapas.ToDictionary(
                e => e.Key,
                e => new EtapaCarro { FeitaEm = e.Value.FeitaEm, AlteradaEm = e.Value.AlteradaEm });
            return copia;
        }
    }

    public interface IPatio
    {
        // Carros na pista, do parado há mais tempo para o mais recente.
        List<Carro> Listar();

        // Devolve o número do carro, ou null se a placa já está na pista.
        // Repetir o mesmo envio (mesmo Id e placa) devolve o carro já incluído.
        string? Incluir(Carro carro);

        // Recebe o estado desejado, e não "inverter": dois cliques iguais contam uma vez.
        void Marcar(string id, string etapa, bool feita);

        // Devolve true só quando o carro sai da pista agora.
        bool Vender(string id);
    }

    // Modo de exemplo: os carros ficam só na memória e voltam ao começo quando o app reinicia.
    public class PatioMemoria : IPatio
    {
        private readonly object _trava = new();
        private readonly List<Carro> _carros = new();

        public PatioMemoria()
        {
            Exemplo("Chevrolet Onix 2019", "QRA4F21", Carroceria.Hatch, "Vermelho", 52_000m, 94, "Documento");
            Exemplo("Fiat Strada 2020", "PLM7C08", Carroceria.Picape, "Branco", 68_500m, 71, "Lavagem", "Mecânica", "Fotos");
            Exemplo("Jeep Renegade 2021", "RTB2H55", Carroceria.Suv, "Azul", 89_900m, 48, "Fotos");
            Exemplo("Volkswagen Virtus 2020", "QOX9A13", Carroceria.Sedan, "Prata", 71_000m, 33);
            Exemplo("Hyundai HB20 2022", "SDF1J76", Carroceria.Hatch, "Verde", 63_500m, 17, "Mecânica", "Fotos");
            Exemplo("Toyota Corolla 2017", "PQT5E40", Carroceria.Sedan, "Preto", 82_000m, 5, Carro.NomesDasEtapas);
        }

        public List<Carro> Listar()
        {
            lock (_trava)
            {
                return _carros
                    .Where(c => c.NaPista)
                    .OrderByDescending(c => c.DiasParado)
                    .Take(Carro.MaximoNaTela)
                    .Select(c => c.Copia())
                    .ToList();
            }
        }

        public string? Incluir(Carro carro)
        {
            lock (_trava)
            {
                var mesmoEnvio = _carros.FirstOrDefault(c => c.Id == carro.Id);
                if (mesmoEnvio?.PlacaChave == carro.PlacaChave) return carro.Id;
                if (_carros.Any(c => c.NaPista && c.PlacaChave == carro.PlacaChave)) return null;

                var novo = carro.Copia();
                if (mesmoEnvio != null) novo.Id = ObjectId.GenerateNewId().ToString();
                _carros.Add(novo);
                return novo.Id;
            }
        }

        public void Marcar(string id, string etapa, bool feita)
        {
            var agora = DateTime.UtcNow;

            lock (_trava)
            {
                var carro = _carros.FirstOrDefault(c => c.Id == id && c.NaPista);
                if (carro == null || !carro.Etapas.TryGetValue(etapa, out var atual)) return;

                if ((atual.FeitaEm != null) == feita) return;
                if (agora - atual.AlteradaEm < Carro.IntervaloDoCliqueRepetido) return;

                atual.FeitaEm = feita ? agora : null;
                atual.AlteradaEm = agora;
            }
        }

        public bool Vender(string id)
        {
            lock (_trava)
            {
                var carro = _carros.FirstOrDefault(c => c.Id == id && c.NaPista);
                if (carro == null) return false;

                carro.NaPista = false;
                carro.VendidoEm = DateTime.UtcNow;
                return true;
            }
        }

        private void Exemplo(string modelo, string placa, Carroceria carroceria, string cor, decimal custo, int dias,
            params string[] pendencias)
        {
            var carro = new Carro
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Modelo = modelo,
                Placa = placa,
                PlacaChave = Carro.ChaveDaPlaca(placa),
                Carroceria = carroceria,
                Cor = NovoCarro.Cores[cor],
                Custo = custo,
                Entrada = Relogio.Hoje.AddDays(-dias)
            };

            foreach (var etapa in Carro.NomesDasEtapas.Except(pendencias))
                carro.Etapas[etapa].FeitaEm = DateTime.SpecifyKind(carro.Entrada.AddHours(15), DateTimeKind.Utc);

            _carros.Add(carro);
        }
    }
}
