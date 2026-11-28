-- =====================================================================
-- RetroGames · Módulo de Compras (C04) — dados fixos e SQL dos repositórios
-- As tabelas tb_situacao_pedido, tb_pedido e tb_item_pedido já foram
-- criadas no 001_criar_tabelas.sql. Este script só acrescenta os dados
-- fixos das situações e guarda as consultas usadas pelos repositórios.
-- Rode uma vez, com o banco do RetroGames selecionado.
-- =====================================================================

-- Situações do pedido (tabela de tipo: chave fixa, sem AUTO_INCREMENT)
INSERT INTO tb_situacao_pedido (co_situacao_pedido, ds_situacao_pedido) VALUES
    (1, 'Pendente'),
    (2, 'Pago'),
    (3, 'Enviado'),
    (4, 'Cancelado');

-- Conferência · esperado: 4 linhas
SELECT co_situacao_pedido, ds_situacao_pedido
FROM tb_situacao_pedido
ORDER BY co_situacao_pedido;

-- ---------------------------------------------------------------------
-- Consultas dos repositórios (exemplos com valores fixos; no código,
-- todo valor entra como parâmetro @nome)
-- ---------------------------------------------------------------------

-- JogoRepository · BuscarPorIds: os jogos de um carrinho
SELECT co_seq_jogo, no_jogo, ds_jogo, co_plataforma, co_condicao_jogo,
       nu_ano_lancamento, vl_preco, qt_estoque, st_ativo, dt_cadastro
FROM tb_jogo
WHERE co_seq_jogo IN (1, 2, 3);

-- JogoRepository · BaixarEstoque: só baixa se houver estoque suficiente.
-- Se outra compra levou o estoque antes, nenhuma linha é afetada (0).
UPDATE tb_jogo
SET qt_estoque = qt_estoque - 1
WHERE co_seq_jogo = 1 AND qt_estoque >= 1;

-- PedidoRepository · ListarPorUsuario: do mais recente para o mais antigo
SELECT co_seq_pedido, dt_pedido, vl_total, co_usuario, co_situacao_pedido
FROM tb_pedido
WHERE co_usuario = 2
ORDER BY dt_pedido DESC, co_seq_pedido DESC;

-- ItemPedidoRepository · ListarPorPedidos: os itens de vários pedidos
SELECT co_seq_item_pedido, qt_item, vl_unitario, co_pedido, co_jogo
FROM tb_item_pedido
WHERE co_pedido IN (1, 2);
