namespace tde3.ViewModels;

/// <summary>Item ainda não gravado, mostrado no carrinho da tela de compras.</summary>
public record ItemCarrinho(int CodigoProduto, string NomeProduto, decimal PrecoUnitario, int Quantidade)
{
    public decimal Subtotal => PrecoUnitario * Quantidade;

    public string Resumo => $"{Quantidade} x R$ {PrecoUnitario:N2} = R$ {Subtotal:N2}";
}
