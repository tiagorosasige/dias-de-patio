using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace App.Models
{
    // O que vem do formulário "Incluir carro".
    public class NovoCarro : IValidatableObject
    {
        public static readonly Dictionary<string, string> Cores = new()
        {
            ["Branco"] = "#f2f2f2",
            ["Preto"] = "#101113",
            ["Prata"] = "#b8bec6",
            ["Cinza"] = "#6b7078",
            ["Vermelho"] = "#c62828",
            ["Azul"] = "#1f5fbf",
            ["Verde"] = "#2e7d4f",
            ["Amarelo"] = "#e8b800",
            ["Marrom"] = "#7a4b2b"
        };

        // Identifica este preenchimento do formulário, para o envio repetido.
        [StringLength(24, ErrorMessage = "Abra o formulário de novo.")]
        public string? Chave { get; set; }

        [Required(ErrorMessage = "Informe o modelo.")]
        [StringLength(40, ErrorMessage = "O modelo pode ter até 40 letras.")]
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "Informe a placa.")]
        [StringLength(10, ErrorMessage = "Placa inválida. Use ABC1234 ou ABC1D23.")]
        public string? Placa { get; set; }

        [Required(ErrorMessage = "Escolha o tipo.")]
        public Carroceria? Tipo { get; set; }

        [Required(ErrorMessage = "Escolha a cor.")]
        [StringLength(20, ErrorMessage = "Escolha uma cor da lista.")]
        public string? Cor { get; set; }

        [Required(ErrorMessage = "Informe o custo.")]
        [StringLength(20, ErrorMessage = "Custo inválido. Exemplo: 45.000,00.")]
        public string? Custo { get; set; }

        [Required(ErrorMessage = "Informe a data de entrada.")]
        [DataType(DataType.Date)]
        public DateTime? Entrada { get; set; }

        // Placa sem traço nem espaço, em maiúsculas.
        public string PlacaLimpa => (Placa ?? "").Replace("-", "").Replace(" ", "").ToUpperInvariant();

        // Aceita 45000, 45.000 ou 45.000,50. Ponto é só separador de milhar.
        public decimal? CustoEmReais
        {
            get
            {
                var texto = (Custo ?? "").Replace("R$", "").Trim();
                // No máximo dois grupos de milhar (999.999.999): o número sempre cabe no decimal.
                if (texto.Length > 20 || !Regex.IsMatch(texto, @"^([0-9]{1,3}(\.[0-9]{3}){1,2}|[0-9]{1,9})(,[0-9]{1,2})?$")) return null;

                return decimal.TryParse(texto.Replace(".", "").Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out var valor)
                    && valor > 0 && valor <= 100_000_000m ? valor : null;
            }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
        {
            // Formato antigo (ABC1234) ou Mercosul (ABC1D23).
            if (!Regex.IsMatch(PlacaLimpa, "^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
                yield return new ValidationResult("Placa inválida. Use ABC1234 ou ABC1D23.", new[] { nameof(Placa) });

            if (!Cores.ContainsKey(Cor ?? ""))
                yield return new ValidationResult("Escolha uma cor da lista.", new[] { nameof(Cor) });

            if (CustoEmReais == null)
                yield return new ValidationResult("Custo inválido. Exemplo: 45.000,00.", new[] { nameof(Custo) });

            if (Entrada?.Date > Relogio.Hoje)
                yield return new ValidationResult("A entrada não pode ser no futuro.", new[] { nameof(Entrada) });
            else if (Entrada?.Year < 2000)
                yield return new ValidationResult("Confira o ano da data de entrada.", new[] { nameof(Entrada) });
        }
    }

    // Tudo o que a tela mostra.
    public class TelaPatio
    {
        public List<Carro> Carros { get; init; } = new();
        public NovoCarro Novo { get; init; } = new();
        public bool FormularioAberto { get; init; }
    }
}
