using SQLite;

namespace tde3.Models;

[Table("ItemCompra")]
public class ItemCompra
{
    [PrimaryKey, AutoIncrement]
    public int CodigoItem { get; set; }

    [Indexed]
    public int CodigoCompra { get; set; }

    [Indexed]
    public int CodigoProduto { get; set; }

    public int Quantidade { get; set; }

    public decimal ValorParcial { get; set; }
}
