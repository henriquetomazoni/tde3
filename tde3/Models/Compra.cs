using SQLite;

namespace tde3.Models;

[Table("Compra")]
public class Compra
{
    [PrimaryKey, AutoIncrement]
    public int CodigoCompra { get; set; }

    public DateTime DataCompra { get; set; }

    public decimal ValorTotal { get; set; }

    [Indexed]
    public int CodigoCliente { get; set; }
}
