using App.Models;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace App.Controllers
{
    public class PatioController : Controller
    {
        private static readonly object TravaDaVenda = new();
        private static DateTime _ultimaVenda;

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
            lock (TravaDaVenda)
            {
                // Quando a linha some, outra sobe para o mesmo lugar: o segundo toque de um
                // clique duplo não pode vender o carro seguinte.
                if (DateTime.UtcNow - _ultimaVenda >= Carro.IntervaloDoCliqueRepetido && _patio.Vender(id))
                    _ultimaVenda = DateTime.UtcNow;
            }

            return RedirectToAction(nameof(Index));
        }

        private IActionResult VoltarPara(string id) =>
            RedirectToAction(nameof(Index), null, null, $"carro-{id}");
    }
}
