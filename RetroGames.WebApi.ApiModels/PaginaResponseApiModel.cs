namespace RetroGames.WebApi.ApiModels;

/// <summary>Uma página de resultados: os itens e os números para o front-end montar a paginação.</summary>
public class PaginaResponseApiModel<T>
{
    public List<T> Itens { get; set; } = [];

    /// <summary>Página atual, começando em 1.</summary>
    public int Pagina { get; set; }

    public int TamanhoPagina { get; set; }

    /// <summary>Total de itens encontrados com os filtros, em todas as páginas.</summary>
    public int TotalItens { get; set; }

    /// <summary>Total de páginas: TotalItens dividido por TamanhoPagina, arredondado para cima.</summary>
    public int TotalPaginas { get; set; }
}
