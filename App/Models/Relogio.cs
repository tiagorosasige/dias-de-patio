namespace App.Models
{
    // O "hoje" e o "agora" do app são sempre os de Brasília, não os do servidor.
    public static class Relogio
    {
        private static readonly TimeZoneInfo Brasilia = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "E. South America Standard Time" : "America/Sao_Paulo");

        public static DateTime ParaBrasilia(DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Brasilia);

        public static DateTime Hoje => ParaBrasilia(DateTime.UtcNow).Date;
    }
}
