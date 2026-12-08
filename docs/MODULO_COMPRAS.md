# Módulo de Compras — versão básica (C01 a C05)

Complemento da especificação **RetroGames — Arquitetura e Stack** com o que o Módulo de Compras acrescentou.
Versão básica (grupo de 1 estudante). Objetivo da sprint: **o cliente se cadastra, compra e acompanha os pedidos.**

## 1. Histórias de usuário

| Código | História | Critérios de aceite |
| --- | --- | --- |
| C01 | Como **visitante**, quero **criar uma conta**, para **comprar na loja**. | Nome, e-mail válido e senha (mínimo 6 caracteres). Cria usuário ativo, perfil Cliente, senha em hash (RS04). A sessão já começa. E-mail repetido: 409, código 106. Formato inválido: 400, código 3. |
| C02 | Como **cliente logado**, quero **ver Carrinho e Meus pedidos no menu**, para **chegar rápido às minhas compras**. | O menu mostra Carrinho (com contador) e Meus pedidos. O cliente não vê a Administração. |
| C03 | Como **cliente**, quero **montar um carrinho**, para **comprar vários jogos de uma vez**. | Adicionar pelo detalhe do jogo (não para esgotado), quantidade de 1 a 10 (e até o estoque), remover e ver o total. Fica no `localStorage`, sem dado de sessão (RS01). |
| C04 | Como **cliente logado**, quero **finalizar a compra**, para **receber os jogos**. | Sem sessão: 401, código 4. Pedido vazio ou quantidade fora de 1 a 10: 400, código 3. Jogo inexistente ou inativo: 400, código 110. Estoque insuficiente: 409, código 111. Preço do banco, total no Service, pedido Pendente, data em UTC. Pedido, itens e baixa de estoque numa só transação. |
| C05 | Como **cliente logado**, quero **ver meus pedidos**, para **acompanhar as compras**. | Só os pedidos do cliente logado, do mais recente ao mais antigo, com situação, data, total e itens (jogo, quantidade e preço pago). |

## 2. Endpoints

| Método | Rota | Acesso | Resposta |
| --- | --- | --- | --- |
| POST | `/api/Autenticacao/cadastrar` | Público (`[AllowAnonymous]`) | 201 + usuário logado · 400 (3) · 409 (106) |
| POST | `/api/Pedido` | Usuário logado (política padrão) | 201 + pedido · 400 (3, 110) · 401 (4) · 409 (111) |
| GET | `/api/Pedido/meus` | Usuário logado (política padrão) | 200 + lista de pedidos · 401 (4) |

Corpo do `POST /api/Pedido` — só jogos e quantidades; preço, total, data e situação são definidos pela API:

```json
{ "itens": [ { "idJogo": 3, "quantidade": 2 } ] }
```

## 3. Banco de dados

As tabelas `tb_situacao_pedido`, `tb_pedido` e `tb_item_pedido` já estavam no `001_criar_tabelas.sql`.
O script `database/009_compras.sql` acrescenta os dados fixos das situações (1 Pendente, 2 Pago, 3 Enviado,
4 Cancelado) e guarda as consultas dos repositórios. Sem trigger, function, `CHECK` ou ação referencial.

| Repository | Tabela | Métodos |
| --- | --- | --- |
| `PedidoRepository` | `tb_pedido` | `InserirAsync`, `ListarPorUsuarioAsync` |
| `ItemPedidoRepository` | `tb_item_pedido` | `InserirAsync`, `ListarPorPedidosAsync` |
| `SituacaoPedidoRepository` | `tb_situacao_pedido` | `ListarAsync` |
| `JogoRepository` (novos) | `tb_jogo` | `BuscarPorIdsAsync`, `BaixarEstoqueAsync` |
| `UsuarioRepository` | `tb_usuario` | `BuscarPorEmailAsync`, `InserirAsync` (já existentes) |

`BaixarEstoqueAsync` usa `WHERE qt_estoque >= @quantidade`: se outra compra levou o estoque entre a
conferência e a gravação, nenhuma linha é alterada, o `PedidoService` lança `ESTOQUE_INSUFICIENTE` dentro
da transação e o banco desfaz pedido e itens.

## 4. Códigos de erro acrescentados (`BusinessErrors`)

| Código · Status | Constante | Mensagem |
| --- | --- | --- |
| 106 · 409 | `EMAIL_JA_CADASTRADO` | Já existe uma conta com este e-mail. |
| 110 · 400 | `JOGO_INDISPONIVEL` | Um ou mais jogos não estão disponíveis para venda. |
| 111 · 409 | `ESTOQUE_INSUFICIENTE` | Estoque insuficiente. |

## 5. Rastreabilidade (seção 7.1)

| Requisito | Back-end | Front-end | Testes |
| --- | --- | --- | --- |
| C01 | `AutenticacaoController.Cadastrar`, `CadastrarRequestValidator`, `AutenticacaoService.CadastrarClienteAsync` | `pages/Cadastro/Cadastro.jsx`, link na tela de Login | `AutenticacaoServiceTests` (2) |
| C02 | — | `components/Layout.jsx` (menu por perfil, contador do carrinho) | — |
| C03 | — | `contexts/CarrinhoProvider.jsx`, `components/AdicionarAoCarrinho.jsx`, `pages/Carrinho/Carrinho.jsx` | — |
| C04 | `PedidoController.Inserir`, `InserirPedidoRequestValidator`, `PedidoService.CriarAsync` (transação) | `pages/Carrinho/Carrinho.jsx` (Finalizar compra) | `PedidoServiceTests` (5) |
| C05 | `PedidoController.ListarMeus`, `PedidoService.ListarMeusAsync` (LINQ) | `pages/Pedidos/MeusPedidos.jsx` | `PedidoServiceTests` (1) |

## 6. Heurísticas de Nielsen nas telas de compra

| Heurística | Onde |
| --- | --- |
| 1. Visibilidade do status | Contador no botão Carrinho, que "pula" a cada item; "Finalizando..." com o botão desabilitado; "Adicionado!" no detalhe; selos "Últimas unidades" e "Última unidade!" |
| 2. Correspondência com o mundo real | Preço em R$, data dd/mm/aaaa, "Esgotado", situação "Pendente" |
| 3. Controle e liberdade | Remover item, "Continuar comprando", "Voltar ao catálogo", "Continuar no catálogo" na tela Game Over (404) |
| 4. Consistência e padrões | Botão principal sempre roxo; Remover/Excluir sempre em vermelho; preço sempre na etiqueta amarela; cada plataforma sempre com a mesma cor |
| 5. Prevenção de erros | Quantidade limitada a 1–10 e ao estoque; jogo esgotado não entra no carrinho |
| 6. Reconhecer em vez de lembrar | Listas de plataformas e gêneros nos filtros, com rótulos visíveis; resumo do pedido ao lado do botão Finalizar |
| 7. Flexibilidade e eficiência | Filtros na URL (link compartilhável); Enter envia a busca |
| 8. Estética e design minimalista | Cartucho do jogo só com capa, nome, plataforma, preço e um botão |
| 9. Diagnosticar e corrigir erros | Erros embaixo de cada campo no cadastro; "Estoque insuficiente." mantendo o carrinho |
| 10. Ajuda e documentação | "Como comprar" em 3 passos na vitrine; regra da senha no cadastro; carrinho vazio indica o próximo passo |

**Identidade visual:** cada jogo é um cartucho na cor da sua plataforma, com uma capa em pixel-art escolhida pelo gênero (desenhada em código, sem imagens externas); a vitrine mostra uma TV de tubo com a tela de título da loja. Tudo é CSS e SVG, sem pacotes novos.
