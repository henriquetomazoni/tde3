using System.Collections.ObjectModel;
using System.Windows.Input;
using tde3.Data;
using tde3.Models;
using tde3.Services;

namespace tde3.ViewModels;

public class ComprasViewModel : BaseViewModel
{
    private readonly ClienteRepository _clientes;
    private readonly ProdutoRepository _produtos;
    private readonly CompraRepository _compras;
    private readonly IDialogService _dialogo;

    private Cliente? _clienteSelecionado;
    private Produto? _produtoSelecionado;
    private string _quantidade = "1";

    public ComprasViewModel(
        ClienteRepository clientes,
        ProdutoRepository produtos,
        CompraRepository compras,
        IDialogService dialogo)
    {
        _clientes = clientes;
        _produtos = produtos;
        _compras = compras;
        _dialogo = dialogo;

        Carrinho.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(CarrinhoVazio));
        };

        AdicionarItemCommand = new Command(async () => await AdicionarItemAsync());
        RemoverItemCommand = new Command<ItemCarrinho>(RemoverItem);
        FinalizarCommand = new Command(async () => await FinalizarAsync());
        ExcluirCompraCommand = new Command<CompraResumo>(async c => await ExcluirCompraAsync(c));
    }

    public ObservableCollection<Cliente> Clientes { get; } = new();
    public ObservableCollection<Produto> Produtos { get; } = new();
    public ObservableCollection<ItemCarrinho> Carrinho { get; } = new();
    public ObservableCollection<CompraResumo> Historico { get; } = new();

    public Cliente? ClienteSelecionado
    {
        get => _clienteSelecionado;
        set => SetProperty(ref _clienteSelecionado, value);
    }

    public Produto? ProdutoSelecionado
    {
        get => _produtoSelecionado;
        set => SetProperty(ref _produtoSelecionado, value);
    }

    public string Quantidade
    {
        get => _quantidade;
        set => SetProperty(ref _quantidade, value);
    }

    public decimal Total => Carrinho.Sum(i => i.Subtotal);
    public bool CarrinhoVazio => Carrinho.Count == 0;

    public ICommand AdicionarItemCommand { get; }
    public ICommand RemoverItemCommand { get; }
    public ICommand FinalizarCommand { get; }
    public ICommand ExcluirCompraCommand { get; }

    /// <summary>Recarrega clientes, produtos e histórico (chamado sempre que a tela aparece).</summary>
    public async Task CarregarAsync()
    {
        var codigoCliente = ClienteSelecionado?.CodigoCliente;
        var codigoProduto = ProdutoSelecionado?.CodigoProduto;

        var clientes = await _clientes.ListarAsync();
        var produtos = await _produtos.ListarAsync();
        var historico = await _compras.ListarHistoricoAsync();

        Preencher(Clientes, clientes);
        Preencher(Produtos, produtos);
        Preencher(Historico, historico);

        // Mantém a escolha do usuário depois de recarregar as listas.
        ClienteSelecionado = Clientes.FirstOrDefault(c => c.CodigoCliente == codigoCliente);
        ProdutoSelecionado = Produtos.FirstOrDefault(p => p.CodigoProduto == codigoProduto);
    }

    private async Task AdicionarItemAsync()
    {
        if (ProdutoSelecionado is null)
        {
            await _dialogo.AvisarAsync("Atenção", "Escolha um produto.");
            return;
        }

        if (!int.TryParse(Quantidade.Trim(), out var quantidade) || quantidade <= 0)
        {
            await _dialogo.AvisarAsync("Atenção", "A quantidade deve ser um número inteiro maior que zero.");
            return;
        }

        var produto = ProdutoSelecionado;
        var existente = Carrinho.FirstOrDefault(i => i.CodigoProduto == produto.CodigoProduto);
        var jaNoCarrinho = existente?.Quantidade ?? 0;
        var disponivel = produto.QtdEstoque - jaNoCarrinho;

        if (quantidade > disponivel)
        {
            await _dialogo.AvisarAsync("Estoque insuficiente",
                $"Ainda há {Math.Max(disponivel, 0)} unidade(s) de \"{produto.NomeProduto}\" disponíveis.");
            return;
        }

        if (existente is null)
        {
            Carrinho.Add(new ItemCarrinho(produto.CodigoProduto, produto.NomeProduto, produto.Preco, quantidade));
        }
        else
        {
            var posicao = Carrinho.IndexOf(existente);
            Carrinho[posicao] = existente with { Quantidade = existente.Quantidade + quantidade };
        }

        Quantidade = "1";
    }

    private void RemoverItem(ItemCarrinho? item)
    {
        if (item is not null)
            Carrinho.Remove(item);
    }

    private async Task FinalizarAsync()
    {
        if (ClienteSelecionado is null)
        {
            await _dialogo.AvisarAsync("Atenção", "Escolha o cliente da compra.");
            return;
        }

        if (Carrinho.Count == 0)
        {
            await _dialogo.AvisarAsync("Atenção", "Adicione pelo menos um produto ao carrinho.");
            return;
        }

        var compra = new Compra
        {
            CodigoCliente = ClienteSelecionado.CodigoCliente,
            DataCompra = DateTime.Now
        };

        var itens = Carrinho
            .Select(i => new ItemCompra { CodigoProduto = i.CodigoProduto, Quantidade = i.Quantidade })
            .ToList();

        try
        {
            await _compras.RegistrarAsync(compra, itens);
        }
        catch (InvalidOperationException ex)
        {
            // Ex.: o estoque mudou desde que o produto foi adicionado ao carrinho.
            await _dialogo.AvisarAsync("Não foi possível finalizar", ex.Message);
            await CarregarAsync();
            return;
        }
        catch (Exception ex)
        {
            await _dialogo.AvisarAsync("Erro", $"Não foi possível registrar a compra: {ex.Message}");
            return;
        }

        Carrinho.Clear();
        ClienteSelecionado = null;
        ProdutoSelecionado = null;
        await CarregarAsync();

        await _dialogo.AvisarAsync("Compra registrada", $"Total: R$ {compra.ValorTotal:N2}");
    }

    private async Task ExcluirCompraAsync(CompraResumo? resumo)
    {
        if (resumo is null)
            return;

        var confirmou = await _dialogo.ConfirmarAsync("Excluir compra",
            $"Excluir a compra #{resumo.CodigoCompra} de {resumo.NomeCliente}? Os produtos voltam para o estoque.");

        if (!confirmou)
            return;

        try
        {
            await _compras.ExcluirAsync(resumo.CodigoCompra);
            await CarregarAsync();
        }
        catch (Exception ex)
        {
            await _dialogo.AvisarAsync("Erro", $"Não foi possível excluir a compra: {ex.Message}");
        }
    }

    private static void Preencher<T>(ObservableCollection<T> destino, IEnumerable<T> origem)
    {
        destino.Clear();
        foreach (var item in origem)
            destino.Add(item);
    }
}
