# Dias de Pátio

App simples para revenda de carros usados, feito sobre o modelo de telas do Venda ERP (ASP.NET Core MVC, .NET 8). Uma tela só: há quantos dias cada carro está parado e o que falta para ele ir para a vitrine.

## Regras

### Tela
- Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript.
- Nada de Angular, de outro framework ou de biblioteca nova.

### Limites
- Trabalhar só nesta pasta (`dias-de-patio`).
- Não alterar a pasta `App/VendaERP.Core` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Não alterar as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware` em `App/Program.cs`.
- Não abrir o `appsettings.Local.json`.

### Execução
- O app já roda com `dotnet watch` na porta 5210. Não iniciar outro.
- Não abrir navegador: a página já fica aberta ao lado, na prévia do VS Code.
- Mudar os arquivos pela edição normal, sem script no terminal.
- Não instalar pacotes nem baixar programas.

### Modo de exemplo (`DADOS_DE_EXEMPLO=1`, só em desenvolvimento)
- Os dados ficam só na memória.
- A página precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.
- Fora desse modo, nada disso vale: a proteção normal (cookie, antiforgery, bloqueio de iframe) não pode ser afrouxada.
