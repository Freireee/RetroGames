using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;
using RetroGames.Services.Erros;
using RetroGames.Services.Interfaces;

namespace RetroGames.Services.Services;

/// <summary>
/// Regras de negócio das plataformas. Confere as regras consultando o Repository e só
/// depois manda gravar. Não conhece SQL nem HTTP: recebe o <see cref="IRepositorySet"/>
/// pelo construtor (injeção de dependência) e, quando uma regra é violada, lança
/// <see cref="BusinessRuleException"/> com o erro do catálogo.
/// </summary>
public class PlataformaService(IRepositorySet repositorio) : IPlataformaService
{
    public async Task<List<Plataforma>> ListarAsync()
    {
        return await repositorio.Plataforma.ListarAsync();
    }

    public async Task<Plataforma> BuscarPorIdAsync(int id)
    {
        // O Repository devolve null quando não acha; quem decide que isso é um erro é o Service.
        return await repositorio.Plataforma.BuscarPorIdAsync(id)
            ?? throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA);
    }

    public async Task<Plataforma> InserirAsync(Plataforma plataforma)
    {
        plataforma.Nome = plataforma.Nome.Trim();

        // RN01: a conferência devolve a mensagem clara no caso comum.
        if (await repositorio.Plataforma.ExisteComNomeAsync(plataforma.Nome))
        {
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        try
        {
            plataforma.Id = await repositorio.Plataforma.InserirAsync(plataforma);
        }
        catch (RegistroDuplicadoException)
        {
            // Caso raro: outra requisição gravou o mesmo nome entre a conferência e o INSERT.
            // O UNIQUE do banco recusou (erro 1062) e o resultado é o mesmo erro de negócio.
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        return plataforma;
    }

    public async Task<Plataforma> AlterarAsync(Plataforma plataforma)
    {
        await BuscarPorIdAsync(plataforma.Id); // lança PLATAFORMA_NAO_ENCONTRADA se não existir

        plataforma.Nome = plataforma.Nome.Trim();

        // Passa o próprio id para ser ignorado: manter o mesmo nome não é duplicidade.
        if (await repositorio.Plataforma.ExisteComNomeAsync(plataforma.Nome, plataforma.Id))
        {
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        try
        {
            await repositorio.Plataforma.AlterarAsync(plataforma);
        }
        catch (RegistroDuplicadoException)
        {
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NOME_DUPLICADO);
        }

        return plataforma;
    }

    public async Task ExcluirAsync(int id)
    {
        await BuscarPorIdAsync(id); // lança PLATAFORMA_NAO_ENCONTRADA se não existir

        // RN02: sem esta conferência, o banco recusaria com o erro 1451 (FK) e a API responderia 500.
        if (await repositorio.Plataforma.PossuiJogosAsync(id))
        {
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_POSSUI_JOGOS);
        }

        await repositorio.Plataforma.ExcluirAsync(id);
    }
}
