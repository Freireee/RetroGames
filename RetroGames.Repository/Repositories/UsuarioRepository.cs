using System.Data;
using System.Data.Common;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository.Base;
using RetroGames.Repository.Interfaces;

namespace RetroGames.Repository.Repositories;

/// <summary>
/// Todo o SQL da tabela tb_usuario. Lê e grava o hash da senha (ds_senha_hash), nunca a
/// senha: quem gera e confere o hash é o AutenticacaoService.
/// </summary>
public class UsuarioRepository(RepositoryConfig config) : RepositoryBase(config), IUsuarioRepository
{
    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        const string sql = """
            SELECT co_seq_usuario, no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil
            FROM tb_usuario
            WHERE ds_email = @email
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@email", email);
        await using var leitor = await comando.ExecuteReaderAsync();

        return await leitor.ReadAsync() ? Mapear(leitor) : null;
    }

    public async Task<Usuario?> BuscarPorIdAsync(int id)
    {
        const string sql = """
            SELECT co_seq_usuario, no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil
            FROM tb_usuario
            WHERE co_seq_usuario = @id
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@id", id);
        await using var leitor = await comando.ExecuteReaderAsync();

        return await leitor.ReadAsync() ? Mapear(leitor) : null;
    }

    public async Task<bool> ExisteAdministradorAsync()
    {
        const string sql = """
            SELECT COUNT(*)
            FROM tb_usuario
            WHERE co_perfil = @id_perfil
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@id_perfil", PerfilIds.Administrador);

        var quantidade = Convert.ToInt64(await comando.ExecuteScalarAsync());
        return quantidade > 0;
    }

    public async Task<int> InserirAsync(Usuario usuario)
    {
        const string sql = """
            INSERT INTO tb_usuario (no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil)
            VALUES (@nome, @email, @senha_hash, @ativo, @data_cadastro, @id_perfil)
            """;

        await using var conexao = await CriarConexaoAsync();
        await using var comando = CriarComando(conexao, sql);
        AdicionarParametro(comando, "@nome", usuario.Nome);
        AdicionarParametro(comando, "@email", usuario.Email);
        AdicionarParametro(comando, "@senha_hash", usuario.SenhaHash);
        AdicionarParametro(comando, "@ativo", usuario.Ativo);
        AdicionarParametro(comando, "@data_cadastro", usuario.DataCadastro);
        AdicionarParametro(comando, "@id_perfil", usuario.IdPerfil);

        await ExecutarGravacaoAsync(comando); // ds_email é UNIQUE: 1062 vira RegistroDuplicadoException
        return (int)comando.LastInsertedId;
    }

    private static Usuario Mapear(DbDataReader leitor) => new()
    {
        Id = leitor.GetInt32("co_seq_usuario"),
        Nome = leitor.GetString("no_usuario"),
        Email = leitor.GetString("ds_email"),
        SenhaHash = leitor.GetString("ds_senha_hash"),
        Ativo = leitor.GetBoolean("st_ativo"),
        DataCadastro = DateTime.SpecifyKind(leitor.GetDateTime("dt_cadastro"), DateTimeKind.Utc),
        IdPerfil = leitor.GetInt32("co_perfil"),
    };
}
