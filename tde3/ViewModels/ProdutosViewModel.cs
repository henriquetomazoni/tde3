using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using tde3.Data;
using tde3.Models;
using tde3.Services;

namespace tde3.ViewModels;

public class ProdutosViewModel : BaseViewModel
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    private readonly ProdutoRepository _repositorio;
    private readonly IDialogService _dialogo;

    private Produto? _selecionado;
    private string _nome = string.Empty;
    private string _tipo = string.Empty;
    private string _preco = string.Empty;
    private string _estoque = string.Empty;

    public ProdutosViewModel(ProdutoRepository repositorio, IDialogService dialogo)
    {
        _repositorio = repositorio;
        _dialogo = dialogo;

        SalvarCommand = new Command(async () => await SalvarAsync());
        ExcluirCommand = new Command(async () => await ExcluirAsync());
        NovoCommand = new Command(LimparFormulario);
    }

    public ObservableCollection<Produto> Produtos { get; } = new();

    public string Nome
    {
        get => _nome;
        set => SetProperty(ref _nome, value);
    }

    public string Tipo
    {
        get => _tipo;
        set => SetProperty(ref _tipo, value);
    }

    public string Preco
    {
        get => _preco;
        set => SetProperty(ref _preco, value);
    }

    public string Estoque
    {
        get => _estoque;
        set => SetProperty(ref _estoque, value);
    }

    public Produto? Selecionado
    {
        get => _selecionado;
        set
        {
            if (!SetProperty(ref _selecionado, value))
                return;

            if (value is not null)
            {
                Nome = value.NomeProduto;
                Tipo = value.Tipo;
                Preco = value.Preco.ToString("0.00", PtBr);
                Estoque = value.QtdEstoque.ToString(CultureInfo.InvariantCulture);
            }

            OnPropertyChanged(nameof(EmEdicao));
            OnPropertyChanged(nameof(TextoSalvar));
        }
    }

    public bool EmEdicao => _selecionado is not null;
    public string TextoSalvar => EmEdicao ? "Atualizar" : "Cadastrar";

    public ICommand SalvarCommand { get; }
    public ICommand ExcluirCommand { get; }
    public ICommand NovoCommand { get; }

    public async Task CarregarAsync()
    {
        var lista = await _repositorio.ListarAsync();

        Produtos.Clear();
        foreach (var produto in lista)
            Produtos.Add(produto);
    }

    private async Task SalvarAsync()
    {
        var nome = Nome.Trim();
        var tipo = Tipo.Trim();

        if (nome.Length == 0 || tipo.Length == 0)
        {
            await _dialogo.AvisarAsync("Dados inválidos", "Informe o nome e o tipo do produto.");
            return;
        }

        if (!TentarLerPreco(Preco, out var preco) || preco <= 0)
        {
            await _dialogo.AvisarAsync("Dados inválidos", "Informe um preço válido maior que zero (ex: 10,50).");
            return;
        }

        if (!int.TryParse(Estoque.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var estoque))
        {
            await _dialogo.AvisarAsync("Dados inválidos", "O estoque deve ser um número inteiro, zero ou maior.");
            return;
        }

        try
        {
            var produto = _selecionado ?? new Produto();
            var novo = produto.CodigoProduto == 0;

            produto.NomeProduto = nome;
            produto.Tipo = tipo;
            produto.Preco = preco;
            produto.QtdEstoque = estoque;

            await _repositorio.SalvarAsync(produto);
            await CarregarAsync();
            LimparFormulario();

            await _dialogo.AvisarAsync("Pronto", novo ? "Produto cadastrado." : "Produto atualizado.");
        }
        catch (Exception ex)
        {
            await _dialogo.AvisarAsync("Erro", $"Não foi possível salvar o produto: {ex.Message}");
        }
    }

    private async Task ExcluirAsync()
    {
        if (_selecionado is null)
        {
            await _dialogo.AvisarAsync("Atenção", "Toque em um produto da lista para excluí-lo.");
            return;
        }

        var produto = _selecionado;

        try
        {
            if (await _repositorio.PossuiVendasAsync(produto.CodigoProduto))
            {
                await _dialogo.AvisarAsync("Não foi possível excluir",
                    $"\"{produto.NomeProduto}\" já aparece em compras registradas.");
                return;
            }

            if (!await _dialogo.ConfirmarAsync("Confirmar exclusão", $"Excluir o produto {produto.NomeProduto}?"))
                return;

            await _repositorio.ExcluirAsync(produto);
            await CarregarAsync();
            LimparFormulario();
        }
        catch (Exception ex)
        {
            await _dialogo.AvisarAsync("Erro", $"Não foi possível excluir o produto: {ex.Message}");
        }
    }

    private void LimparFormulario()
    {
        Selecionado = null;
        Nome = string.Empty;
        Tipo = string.Empty;
        Preco = string.Empty;
        Estoque = string.Empty;
    }

    /// <summary>Aceita vírgula ou ponto como separador decimal, independente do idioma do aparelho.</summary>
    private static bool TentarLerPreco(string texto, out decimal preco) =>
        decimal.TryParse(texto.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out preco);
}
