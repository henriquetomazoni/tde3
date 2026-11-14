using SQLite;

namespace tde3.Models;

[Table("Produto")]
public class Produto
{
    [PrimaryKey, AutoIncrement]
    public int CodigoProduto { get; set; }

    [MaxLength(50), NotNull]
    public string NomeProduto { get; set; } = string.Empty;

    [MaxLength(50), NotNull]
    public string Tipo { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int QtdEstoque { get; set; }

    /// <summary>Texto exibido no seletor de produtos da tela de compras.</summary>
    [Ignore]
    public string Descricao => $"{NomeProduto} - R$ {Preco:N2} ({QtdEstoque} un)";
}
