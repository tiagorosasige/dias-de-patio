# Dias de Pátio no Venda ERP

Uma tela só, para revenda de veículos, que mostra há quantos dias cada carro está parado e o que falta para vender, e roda dentro do Venda ERP. Feita em ASP.NET Razor, C#, SVG e MongoDB, sem nenhum framework de tela, a partir do modelo oficial de telas customizadas.

**Veja o projeto sendo feito, do código ao app no ar:** https://youtu.be/Cv1kWqvvM8E

![Carros na pista, do mais parado ao mais novo](docs/1-pista.png)

## O que ele faz

- O carro mais parado aparece primeiro, e a faixa fica amarela depois de 60 dias.
- Toque em uma etapa para dar baixa. Com as quatro prontas, o carro mostra **Na vitrine**.
- O custo parado é o custo do carro vezes 1,5% ao mês, proporcional aos dias.
- **Vendido** tira o carro da pista, e o registro continua no banco.

![Incluir um carro](docs/2-incluir.png)

![No celular](docs/3-celular.png)

O 1,5% ao mês é um exemplo. Troque pelo custo do dinheiro na sua loja. Os dias seguem o horário de Brasília.

## Os pedidos feitos ao Claude

Estão todos em [PROMPTS.md](PROMPTS.md), com data, hora e o texto inteiro.

## Não altere a conexão com o banco

Deixe como estão:

- a pasta `App/VendaERP.Core`, inclusive `Security/`
- o arquivo `App/GlobalData.cs`, que o Painel troca sozinho no envio
- as linhas do `App/Program.cs` que registram `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware`

Dentro do ERP, o aplicativo recebe a conexão da licença de quem abriu, e cada cliente usa a própria base. Se você mudar esses trechos, o aplicativo não grava.

## Ver com dados de exemplo

Não precisa de banco de dados. Instale o SDK do .NET 8 ou mais novo e rode:

```powershell
$env:DADOS_DE_EXEMPLO = '1'
dotnet watch --project App
```

Se você só tem uma versão mais nova do .NET, rode antes `$env:DOTNET_ROLL_FORWARD = 'Major'`.

A tela é uma página Razor. Mude o HTML na pasta `App/Views` e o navegador atualiza sozinho.

## Ligar na sua conta de teste

1. Copie `App/appsettings.Local.exemplo.json` para `App/appsettings.Local.json` e preencha com os dados da sua **conta de teste**, que você cria no Painel do Parceiro.
2. Rode sem a variável `DADOS_DE_EXEMPLO`.

O git já ignora o `appsettings.Local.json`. Ele fica só no seu computador: não envie para o GitHub e não inclua no `.zip` do projeto.

## Testes

Não precisam de banco de dados:

```powershell
dotnet run --project Testes
```

## Onde está cada coisa

| Pasta ou arquivo | Conteúdo |
|---|---|
| `App/Views` | A página, em Razor e SVG |
| `App/wwwroot` | CSS da tela e o pouco de JavaScript |
| `App/Controllers` | Rotas do pátio, das etapas e da venda |
| `App/Models` | Conta dos dias e gravação no banco |
| `App/VendaERP.Core` | Parte do modelo oficial, não altere |
| `Testes` | Testes das regras |

O primeiro commit é o modelo oficial e o segundo é o Dias de Pátio. A diferença entre os dois mostra tudo o que foi programado.

## Colocar no ar

1. No Painel do Parceiro, abra **Marketplace, Projetos** e crie o projeto. O nome só aceita letras, sem acento.
2. Envie o código em um arquivo `.zip` que leve só a pasta `App`, dentro de uma pasta com o nome do projeto, sem `bin`, `obj` e `appsettings.Local.json`. As outras pastas do repositório ficam de fora: a análise reprova o envio com outro arquivo de projeto além do `App.csproj`.
3. Cadastre o aplicativo, com preço, descrição, imagens e lugar no menu.
4. Aguarde a homologação, que leva até 24 horas.
5. Inclua o aplicativo no plano e marque na licença do cliente.

Quer criar o seu? https://devs.vendaerp.com.br

Todos os dados das imagens são fictícios.
