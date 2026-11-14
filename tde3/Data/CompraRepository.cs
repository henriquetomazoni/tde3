using tde3.Models;

namespace tde3.Data;

public class CompraRepository
{
    private const string SqlHistorico = @"
        SELECT c.CodigoCompra,
               c.DataCompra,
               c.ValorTotal,
               cl.Nome AS NomeCliente,
               (SELECT COALESCE(SUM(i.Quantidade), 0)
                  FROM ItemCompra i
                 WHERE i.CodigoCompra = c.CodigoCompra) AS QtdItens,
               COALESCE((SELECT GROUP_CONCAT(i.Quantidade || 'x ' || p.NomeProduto, ', ')
                           FROM ItemCompra i
                           JOIN Produto p ON p.CodigoProduto = i.CodigoProduto
                          WHERE i.CodigoCompra = c.CodigoCompra), '') AS ResumoItens
          FROM Compra c
          JOIN Cliente cl ON cl.CodigoCliente = c.CodigoCliente
         ORDER BY c.DataCompra DESC";

    private readonly LojaDatabase _banco;

    public CompraRepository(LojaDatabase banco) => _banco = banco;

    public async Task<List<CompraResumo>> ListarHistoricoAsync()
    {
        var con = await _banco.ObterConexaoAsync();
        return await con.QueryAsync<CompraResumo>(SqlHistorico);
    }

    /// <summary>
    /// Grava a compra e seus itens, baixa o estoque e calcula os valores a partir dos preços
    /// atuais do banco. Tudo numa transação: se algo falhar, nada é gravado.
    /// </summary>
    /// <exception cref="InvalidOperationException">Produto inexistente ou estoque insuficiente.</exception>
    public async Task RegistrarAsync(Compra compra, IReadOnlyList<ItemCompra> itens)
    {
        if (itens.Count == 0)
            throw new InvalidOperationException("A compra precisa ter ao menos um item.");

        var con = await _banco.ObterConexaoAsync();

        await con.RunInTransactionAsync(tx =>
        {
            decimal total = 0;

            foreach (var item in itens)
            {
                var produto = tx.Find<Produto>(item.CodigoProduto)
                    ?? throw new InvalidOperationException("Um dos produtos não existe mais.");

                if (produto.QtdEstoque < item.Quantidade)
                    throw new InvalidOperationException(
                        $"Estoque insuficiente para \"{produto.NomeProduto}\" (disponível: {produto.QtdEstoque}).");

                item.ValorParcial = produto.Preco * item.Quantidade;
                total += item.ValorParcial;

                produto.QtdEstoque -= item.Quantidade;
                tx.Update(produto);
            }

            compra.ValorTotal = total;
            tx.Insert(compra);

            foreach (var item in itens)
            {
                item.CodigoCompra = compra.CodigoCompra;
                tx.Insert(item);
            }
        });
    }

    /// <summary>Exclui a compra e devolve ao estoque os produtos que ela havia baixado.</summary>
    public async Task ExcluirAsync(int codigoCompra)
    {
        var con = await _banco.ObterConexaoAsync();

        await con.RunInTransactionAsync(tx =>
        {
            var itens = tx.Table<ItemCompra>().Where(i => i.CodigoCompra == codigoCompra).ToList();

            foreach (var item in itens)
            {
                var produto = tx.Find<Produto>(item.CodigoProduto);
                if (produto is not null)
                {
                    produto.QtdEstoque += item.Quantidade;
                    tx.Update(produto);
                }

                tx.Delete(item);
            }

            tx.Delete<Compra>(codigoCompra);
        });
    }
}
