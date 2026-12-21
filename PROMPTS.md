# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 20:03:39

Leia a pasta dias-de-patio. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para revenda de carros usados: uma tela só, que mostra há quantos dias cada carro está parado e o que falta para ele ir para a vitrine. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 20:05:02

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 20:05:49

Agora a página. Deixe só uma, abrindo direto no início, com o título Dias de Pátio. Troque a barra cinza do modelo por um topo próprio, com a média de dias parados bem grande, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 20:08:57

Desenhe a tela. Cada carro é uma linha, com a silhueta em SVG na cor do carro: hatch, sedã, picape ou SUV. A silhueta anda da esquerda para a direita em uma pista que vai de zero a noventa dias. Do lado, o modelo, a placa e quatro etapas em desenho: lavagem, mecânica, documento e fotos. Etapa feita fica cheia, e a que falta fica só no contorno. Quem está parado há mais tempo vem primeiro. Cores: fundo branco, asfalto em cinza bem escuro, e amarelo de faixa só depois de 60 dias. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes. Crie seis carros de exemplo.

## Pedido 5, 19/12/2026 às 20:11:03

Agora o funcionamento, com a conta no servidor, em C#. Tocar em uma etapa marca ou desmarca. Com as quatro prontas, aparece Na vitrine. Um botão Vendido tira o carro da pista. Cada carro tem o custo, e a tela mostra quanto ele já custou parado, com 1,5% ao mês sobre o custo, proporcional aos dias. Um botão no topo inclui carro: modelo, placa, tipo, cor, custo e data de entrada.

## Pedido 6, 19/12/2026 às 20:13:01

Grave no banco do ERP, em uma coleção própria, usando o DBAccess. Guarde cada carro com a entrada, as etapas, a data de cada etapa e a venda. Uma placa não pode estar duas vezes na pista. Placa no padrão antigo ou Mercosul. Clique repetido conta uma vez só. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 20:21:09

Por último, crie um projeto Testes, pequeno e sem banco de dados: dias parados, custo de 1,5% ao mês, quatro etapas prontas, placa repetida e carro vendido. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
