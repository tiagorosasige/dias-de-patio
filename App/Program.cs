using VendaERP.Core;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<DBSettings>(builder.Configuration.GetSection("MongoConnection"));

builder.Services.AddSingleton<DBAccess>();

// Modo de exemplo: só em desenvolvimento e com DADOS_DE_EXEMPLO=1.
var dadosDeExemplo = builder.Environment.IsDevelopment()
    && Environment.GetEnvironmentVariable("DADOS_DE_EXEMPLO") == "1";

// No modo de exemplo os carros ficam na memória e o banco nem é aberto.
if (dadosDeExemplo)
    builder.Services.AddSingleton<App.Models.IPatio, App.Models.PatioMemoria>();
else
    builder.Services.AddSingleton<App.Models.IPatio, App.Models.PatioBanco>();

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // A prévia do VS Code não manda cookie, então o modo de exemplo não confere o antiforgery.
    if (!dadosDeExemplo)
        options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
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

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Patio}/{action=Index}/{id?}");

app.Run();
