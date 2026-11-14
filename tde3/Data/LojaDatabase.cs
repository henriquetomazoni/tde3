using SQLite;
using tde3.Models;

namespace tde3.Data;

/// <summary>
/// Dona da conexão SQLite. As tabelas são criadas sob demanda (sem bloquear a thread de UI).
/// </summary>
public class LojaDatabase
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly SQLiteAsyncConnection _conexao;
    private readonly SemaphoreSlim _trava = new(1, 1);
    private bool _inicializado;

    public LojaDatabase(string caminhoDoArquivo)
    {
        _conexao = new SQLiteAsyncConnection(caminhoDoArquivo, Flags);
    }

    public async Task<SQLiteAsyncConnection> ObterConexaoAsync()
    {
        if (_inicializado)
            return _conexao;

        await _trava.WaitAsync();
        try
        {
            if (!_inicializado)
            {
                await _conexao.CreateTablesAsync<Cliente, Produto, Compra, ItemCompra>();
                _inicializado = true;
            }
        }
        finally
        {
            _trava.Release();
        }

        return _conexao;
    }
}
