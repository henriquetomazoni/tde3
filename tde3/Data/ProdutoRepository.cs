using tde3.Models;

namespace tde3.Data;

public class ProdutoRepository
{
    private readonly LojaDatabase _banco;

    public ProdutoRepository(LojaDatabase banco) => _banco = banco;

    public async Task<List<Produto>> ListarAsync()
    {
        var con = await _banco.ObterConexaoAsync();
        return await con.Table<Produto>().OrderBy(p => p.NomeProduto).ToListAsync();
    }

    /// <summary>Insere quando o código é 0; caso contrário atualiza.</summary>
    public async Task SalvarAsync(Produto produto)
    {
        var con = await _banco.ObterConexaoAsync();
        if (produto.CodigoProduto == 0)
            await con.InsertAsync(produto);
        else
            await con.UpdateAsync(produto);
    }

    public async Task<bool> PossuiVendasAsync(int codigoProduto)
    {
        var con = await _banco.ObterConexaoAsync();
        return await con.Table<ItemCompra>().Where(i => i.CodigoProduto == codigoProduto).CountAsync() > 0;
    }

    public async Task ExcluirAsync(Produto produto)
    {
        var con = await _banco.ObterConexaoAsync();
        await con.DeleteAsync(produto);
    }
}
