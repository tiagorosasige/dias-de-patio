using System.Runtime.CompilerServices;
using MongoDB.Bson;
using MongoDB.Driver;
using VendaERP.Core;

namespace App.Models
{
    // Carros gravados no banco do ERP, na coleção PatioCarro.
    // Usa o driver direto porque Add, Update e Delete do MongoRepository do modelo não gravam.
    public class PatioBanco : IPatio
    {
        private const string Colecao = "PatioCarro";

        // Este objeto é criado a cada requisição. A lista lembra em quais bancos o índice já foi conferido.
        private static readonly ConditionalWeakTable<IMongoDatabase, object> BancosComIndice = new();

        private readonly DBAccess _db;
        private IMongoCollection<Carro>? _carros;

        public PatioBanco(DBAccess db) => _db = db;

        private static FilterDefinitionBuilder<Carro> Filtro => Builders<Carro>.Filter;

        private IMongoCollection<Carro> Carros
        {
            get
            {
                if (_carros != null) return _carros;

                var colecao = _db.GetCollection<Carro>(Colecao);

                if (!BancosComIndice.TryGetValue(colecao.Database, out _))
                {
                    // O próprio banco impede a mesma placa duas vezes na pista.
                    colecao.Indexes.CreateOne(new CreateIndexModel<Carro>(
                        Builders<Carro>.IndexKeys.Ascending(c => c.PlacaChave),
                        new CreateIndexOptions<Carro>
                        {
                            Name = "placa_unica_na_pista",
                            Unique = true,
                            PartialFilterExpression = Filtro.Eq(c => c.NaPista, true)
                        }));

                    BancosComIndice.AddOrUpdate(colecao.Database, Colecao);
                }

                return _carros = colecao;
            }
        }

        // A ordem e o teto ficam no banco: entrada mais antiga primeiro é o carro parado há mais tempo.
        public List<Carro> Listar() =>
            Carros.Find(Filtro.Eq(c => c.NaPista, true))
                .SortBy(c => c.Entrada)
                .Limit(Carro.MaximoNaTela)
                .ToList();

        public string? Incluir(Carro carro)
        {
            try
            {
                Carros.InsertOne(carro);
                return carro.Id;
            }
            catch (MongoWriteException erro) when (erro.WriteError.Category == ServerErrorCategory.DuplicateKey)
            {
                var mesmoEnvio = Carros.Find(Filtro.Eq(c => c.Id, carro.Id)).FirstOrDefault();

                // Não é o número que se repetiu: é a placa.
                if (mesmoEnvio == null) return null;
                if (mesmoEnvio.PlacaChave == carro.PlacaChave) return carro.Id;

                // Formulário antigo reenviado com outro carro (botão voltar): ganha um número novo.
                carro.Id = ObjectId.GenerateNewId().ToString();
                return Incluir(carro);
            }
        }

        public void Marcar(string id, string etapa, bool feita)
        {
            if (!Carro.NomesDasEtapas.Contains(etapa) || !ObjectId.TryParse(id, out _)) return;

            var agora = DateTime.UtcNow;
            var feitaEm = $"Etapas.{etapa}.FeitaEm";
            var alteradaEm = $"Etapas.{etapa}.AlteradaEm";

            // A condição vai junto na gravação, então entre dois cliques iguais só o primeiro altera.
            var filtro = Filtro.Eq(c => c.Id, id)
                & Filtro.Eq(c => c.NaPista, true)
                & (feita ? Filtro.Eq<DateTime?>(feitaEm, null) : Filtro.Ne<DateTime?>(feitaEm, null))
                & (Filtro.Eq<DateTime?>(alteradaEm, null)
                    | Filtro.Lt<DateTime?>(alteradaEm, agora - Carro.IntervaloDoCliqueRepetido));

            var gravar = Builders<Carro>.Update;
            Carros.UpdateOne(filtro, gravar.Combine(
                gravar.Set<DateTime?>(feitaEm, feita ? agora : null),
                gravar.Set<DateTime?>(alteradaEm, agora)));
        }

        public bool Vender(string id)
        {
            if (!ObjectId.TryParse(id, out _)) return false;

            var resultado = Carros.UpdateOne(
                Filtro.Eq(c => c.Id, id) & Filtro.Eq(c => c.NaPista, true),
                Builders<Carro>.Update
                    .Set(c => c.NaPista, false)
                    .Set(c => c.VendidoEm, DateTime.UtcNow));

            return resultado.ModifiedCount == 1;
        }
    }
}
