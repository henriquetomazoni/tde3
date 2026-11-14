using SQLite;

namespace tde3.Models;

[Table("Cliente")]
public class Cliente
{
    [PrimaryKey, AutoIncrement]
    public int CodigoCliente { get; set; }

    [MaxLength(50), NotNull]
    public string Nome { get; set; } = string.Empty;

    // RG é guardado como texto: com 10 dígitos ele estouraria um int.
    [MaxLength(12), NotNull]
    public string RG { get; set; } = string.Empty;

    [MaxLength(15), NotNull]
    public string Telefone { get; set; } = string.Empty;
}
