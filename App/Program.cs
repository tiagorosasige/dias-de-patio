using Microsoft.AspNetCore.Mvc;
using VendaERP.Core;
using VendaERP.Core.Security;

var builder = WebApplication.CreateBuilder(args);


// Conexão usada só no seu computador. Ela fica no appsettings.Local.json, que o Git ignora e que não vai
// para o servidor. No servidor a conexão vem da licença de quem abriu o app.
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

// Uma conexão por licença. O DBAccess de cada requisição recebe o banco da licença que está na sessão.
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ConexoesPorLicenca>();
builder.Services.AddSingleton<VisualDoParceiro>();
builder.Services.AddScoped(servicos => new DBAccess(LicencaMiddleware.BancoAtual(servicos.GetRequiredService<IHttpContextAccessor>().HttpContext)));

// Modo de exemplo: só em desenvolvimento e com DADOS_DE_EXEMPLO=1.
var dadosDeExemplo = builder.Environment.IsDevelopment()
    && Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO") == "1";

// No modo de exemplo os carros ficam na memória e o banco nem é aberto.
if (dadosDeExemplo)
    builder.Services.AddSingleton<App.Models.IPatio, App.Models.PatioMemoria>();
else
    builder.Services.AddScoped<App.Models.IPatio, App.Models.PatioBanco>();

// Add services to the container.
// Todo envio que não seja GET precisa do código antifalsificação que os formulários do app carregam.
builder.Services.AddControllersWithViews(opcoes =>
{
    // A prévia do VS Code não manda cookie, então o modo de exemplo não confere o antiforgery.
    if (!dadosDeExemplo)
        opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // Campo de valor aceita "1.234,56".
    opcoes.ModelBinderProviders.Insert(0, new NumeroBrasileiroBinderProvider());
});

// A prévia abre a página em um iframe, que o cabeçalho X-Frame-Options bloquearia.
if (dadosDeExemplo)
    builder.Services.AddAntiforgery(options => options.SuppressXFrameOptionsHeader = true);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(erro => erro.Run(contexto => contexto.Response.WriteAsync("Algo deu errado.")));
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Os cabeçalhos de segurança bloqueiam o iframe, então ficam de fora só no modo de exemplo.
if (!dadosDeExemplo)
    app.UseMiddleware<CabecalhosDeSeguranca>();

app.UseHttpsRedirection();
app.UseStaticFiles();

// Precisa ficar antes do UseRouting: é aqui que a requisição ganha a licença, ou vira a tela de aviso.
// Só com DADOS_DE_EXEMPLO=1, em desenvolvimento, o app abre sem licença: nesse modo nada vai ao banco.
if (!dadosDeExemplo)
    app.UseMiddleware<LicencaMiddleware>();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Patio}/{action=Index}/{id?}");

await app.RunAsync();
