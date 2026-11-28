using System.Transactions;
using RetroGames.Model.Model;
using RetroGames.Repository.Interfaces;
using RetroGames.Repository.Modelos;
using RetroGames.Services.Erros;
using RetroGames.Services.Interfaces;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services.Services;

/// <summary>
/// Catálogo e regras de negócio dos jogos. Junta com LINQ o que o Repository entrega
/// separado (jogos, plataformas, condições, gêneros e vínculos) e grava o jogo e os seus
/// gêneros numa transação: ou tudo é gravado, ou nada.
/// </summary>
public class JogoService(IRepositorySet repositorio, IUsuarioAtualService usuarioAtual) : IJogoService
{
    public async Task<ResultadoPaginado<JogoDetalheServiceModel>> ListarAsync(JogoFiltro filtro, int? idGenero = null)
    {
        if (idGenero is not null)
        {
            // O gênero está em outra tabela (tb_jogo_genero). O LINQ só escolhe os ids dos jogos
            // do gênero; a contagem e a paginação continuam no SQL do JogoRepository.
            var vinculos = await repositorio.JogoGenero.ListarTodosAsync();
            filtro.Ids = vinculos
                .Where(vinculo => vinculo.IdGenero == idGenero) // só os vínculos do gênero
                .Select(vinculo => vinculo.IdJogo)              // de cada vínculo, o id do jogo
                .ToList();                                      // executa e devolve List<int>
        }

        // RN04: inativos só aparecem para o administrador. Para os demais, o pedido é ignorado.
        filtro.IncluirInativos = filtro.IncluirInativos && usuarioAtual.EhAdministrador;

        var pagina = await repositorio.Jogo.ListarAsync(filtro);

        return new ResultadoPaginado<JogoDetalheServiceModel>
        {
            Itens = await MontarDetalhesAsync(pagina.Itens),
            Total = pagina.Total,
        };
    }

    public async Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id)
    {
        var jogo = await repositorio.Jogo.BuscarPorIdAsync(id)
            ?? throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);

        // RN04: para quem não é administrador, jogo inativo é como se não existisse.
        if (!jogo.Ativo && !usuarioAtual.EhAdministrador)
        {
            throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        var detalhes = await MontarDetalhesAsync([jogo]);
        return detalhes[0];
    }

    public async Task<JogoDetalheServiceModel> InserirAsync(Jogo jogo, List<int> idsGeneros)
    {
        jogo.Nome = jogo.Nome.Trim();
        jogo.Ativo = true;
        jogo.DataCadastro = DateTime.UtcNow;
        idsGeneros = idsGeneros.Distinct().ToList(); // o mesmo gênero duas vezes violaria a PK composta

        await ConferirReferenciasAsync(jogo, idsGeneros); // RN05

        // Dois comandos (jogo e vínculos): os dois entram, ou nenhum entra.
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            jogo.Id = await repositorio.Jogo.InserirAsync(jogo);
            await repositorio.JogoGenero.InserirAsync(jogo.Id, idsGeneros);
            transactionScope.Complete(); // só depois da última gravação; sem ele, tudo é desfeito
        }

        return await BuscarPorIdAsync(jogo.Id);
    }

    public async Task<JogoDetalheServiceModel> AlterarAsync(Jogo jogo, List<int> idsGeneros)
    {
        var atual = await repositorio.Jogo.BuscarPorIdAsync(jogo.Id)
            ?? throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);

        jogo.Nome = jogo.Nome.Trim();
        jogo.DataCadastro = atual.DataCadastro; // a data de cadastro não muda na alteração
        idsGeneros = idsGeneros.Distinct().ToList();

        await ConferirReferenciasAsync(jogo, idsGeneros); // RN05

        // Três comandos (jogo, remover vínculos antigos, gravar os novos) numa transação só.
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            await repositorio.Jogo.AlterarAsync(jogo);
            await repositorio.JogoGenero.RemoverPorJogoAsync(jogo.Id);
            await repositorio.JogoGenero.InserirAsync(jogo.Id, idsGeneros);
            transactionScope.Complete();
        }

        return await BuscarPorIdAsync(jogo.Id);
    }

    public async Task DesativarAsync(int id)
    {
        _ = await repositorio.Jogo.BuscarPorIdAsync(id)
            ?? throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);

        // RN03: exclusão lógica. O registro e os seus vínculos são preservados.
        await repositorio.Jogo.DesativarAsync(id);
    }

    /// <summary>
    /// RN05: a plataforma, a condição e todos os gêneros informados precisam existir.
    /// Lança o erro do catálogo da primeira referência que não existir.
    /// </summary>
    private async Task ConferirReferenciasAsync(Jogo jogo, List<int> idsGeneros)
    {
        if (await repositorio.Plataforma.BuscarPorIdAsync(jogo.IdPlataforma) is null)
        {
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA);
        }

        var condicoes = await repositorio.CondicaoJogo.ListarAsync();
        if (!condicoes.Any(condicao => condicao.Id == jogo.IdCondicaoJogo))
        {
            throw new BusinessRuleException(BusinessErrors.CONDICAO_NAO_ENCONTRADA);
        }

        var generos = await repositorio.Genero.ListarAsync();
        if (!idsGeneros.All(idGenero => generos.Any(genero => genero.Id == idGenero)))
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);
        }
    }

    /// <summary>
    /// Monta o detalhe de uma lista de jogos com um número fixo de consultas (quatro),
    /// qualquer que seja o tamanho da lista: nunca uma consulta por jogo.
    /// </summary>
    private async Task<List<JogoDetalheServiceModel>> MontarDetalhesAsync(List<Jogo> jogos)
    {
        if (jogos.Count == 0)
        {
            return [];
        }

        var plataformas = await repositorio.Plataforma.ListarAsync();
        var condicoes = await repositorio.CondicaoJogo.ListarAsync();
        var generos = await repositorio.Genero.ListarAsync();
        var vinculos = await repositorio.JogoGenero.ListarPorJogosAsync(jogos.Select(jogo => jogo.Id).ToList());

        // Sintaxe de consulta do LINQ: parecida com um SELECT ... JOIN do SQL, mas em memória.
        // O join mantém a ordem da lista de jogos, que já veio ordenada do SQL.
        return (from jogo in jogos
                join plataforma in plataformas on jogo.IdPlataforma equals plataforma.Id
                join condicao in condicoes on jogo.IdCondicaoJogo equals condicao.Id
                select new JogoDetalheServiceModel
                {
                    Jogo = jogo,
                    NomePlataforma = plataforma.Nome,
                    DescricaoCondicaoJogo = condicao.Descricao,
                    Generos = (from vinculo in vinculos
                               where vinculo.IdJogo == jogo.Id
                               join genero in generos on vinculo.IdGenero equals genero.Id
                               orderby genero.Nome
                               select genero).ToList(),
                }).ToList();
    }
}
