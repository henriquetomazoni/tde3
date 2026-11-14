using tde3.Models;

namespace tde3.Data;

public class ClienteRepository
{
    private readonly LojaDatabase _banco;

    public ClienteRepository(LojaDatabase banco) => _banco = banco;

    public async Task<List<Cliente>> ListarAsync()
    {
        var con = await _banco.ObterConexaoAsync();
        return await con.Table<Cliente>().OrderBy(c => c.Nome).ToListAsync();
    }

    /// <summary>Insere quando o código é 0; caso contrário atualiza.</summary>
    public async Task SalvarAsync(Cliente cliente)
    {
        var con = await _banco.ObterConexaoAsync();
        if (cliente.CodigoCliente == 0)
            await con.InsertAsync(cliente);
        else
            await con.UpdateAsync(cliente);
    }

    public async Task<bool> PossuiComprasAsync(int codigoCliente)
    {
        var con = await _banco.ObterConexaoAsync();
        return await con.Table<Compra>().Where(c => c.CodigoCliente == codigoCliente).CountAsync() > 0;
    }

    public async Task ExcluirAsync(Cliente cliente)
    {
        var con = await _banco.ObterConexaoAsync();
        await con.DeleteAsync(cliente);
    }
}
