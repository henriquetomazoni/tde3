namespace tde3.Models;

/// <summary>Linha do histórico de compras (resultado de um JOIN, não é uma tabela).</summary>
public class CompraResumo
{
    public int CodigoCompra { get; set; }
    public DateTime DataCompra { get; set; }
    public decimal ValorTotal { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public int QtdItens { get; set; }
    public string ResumoItens { get; set; } = string.Empty;
}
