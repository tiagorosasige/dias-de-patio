using App.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using VendaERP.Core.Security;

namespace App.Controllers
{
    public class PatioController : Controller
    {
        private static readonly object TravaDaVenda = new();
        // Por banco: o app atende várias licenças, e o clique de uma não pode segurar a venda de outra.
        private static readonly Dictionary<string, DateTime> UltimasVendas = new();

        private readonly IPatio _patio;

        public PatioController(IPatio patio) => _patio = patio;

        public IActionResult Index() => View(new TelaPatio
        {
            Carros = _patio.Listar(),
            Novo = new NovoCarro { Chave = ObjectId.GenerateNewId().ToString(), Entrada = Relogio.Hoje }
        });

        [HttpPost]
        public IActionResult Incluir([Bind(Prefix = "Novo")] NovoCarro novo)
        {
            if (ModelState.IsValid)
            {
                var id = _patio.Incluir(new Carro
                {
                    // A chave nasce junto com o formulário, então enviar duas vezes inclui uma só.
                    Id = ObjectId.TryParse(novo.Chave, out _) ? novo.Chave : ObjectId.GenerateNewId().ToString(),
                    Modelo = novo.Modelo!.Trim(),
                    Placa = novo.PlacaLimpa,
                    PlacaChave = Carro.ChaveDaPlaca(novo.PlacaLimpa),
                    Carroceria = novo.Tipo!.Value,
                    Cor = NovoCarro.Cores[novo.Cor!],
                    Custo = novo.CustoEmReais!.Value,
                    Entrada = DateTime.SpecifyKind(novo.Entrada!.Value.Date, DateTimeKind.Utc)
                });

                if (id != null) return VoltarPara(id);

                ModelState.AddModelError("Novo.Placa", "Já existe um carro com essa placa no pátio.");
            }

            // Com erro, a tela volta com o formulário aberto e o que já foi digitado.
            return View(nameof(Index), new TelaPatio { Carros = _patio.Listar(), Novo = novo, FormularioAberto = true });
        }

        [HttpPost]
        public IActionResult Marcar(string id, string etapa, bool feita)
        {
            _patio.Marcar(id, etapa, feita);
            return VoltarPara(id);
        }

        [HttpPost]
        public IActionResult Vendido(string id)
        {
            // No modo de exemplo não há licença, e a chave fica vazia.
            var banco = LicencaMiddleware.AcessoAtual(HttpContext)?.Banco?.DatabaseNamespace.DatabaseName ?? "";

            lock (TravaDaVenda)
            {
                // Quando a linha some, outra sobe para o mesmo lugar: o segundo toque de um
                // clique duplo não pode vender o carro seguinte.
                var ultima = UltimasVendas.GetValueOrDefault(banco);
                if (DateTime.UtcNow - ultima >= Carro.IntervaloDoCliqueRepetido && _patio.Vender(id))
                    UltimasVendas[banco] = DateTime.UtcNow;
            }

            return RedirectToAction(nameof(Index));
        }

        private IActionResult VoltarPara(string id) =>
            RedirectToAction(nameof(Index), null, null, $"carro-{id}");
    }
}
