using System.Collections.ObjectModel;
using System.Windows.Input;
using tde3.Data;
using tde3.Models;
using tde3.Services;

namespace tde3.ViewModels;

public class ClientesViewModel : BaseViewModel
{
    private readonly ClienteRepository _repositorio;
    private readonly IDialogService _dialogo;

    private Cliente? _selecionado;
    private string _nome = string.Empty;
    private string _rg = string.Empty;
    private string _telefone = string.Empty;

    public ClientesViewModel(ClienteRepository repositorio, IDialogService dialogo)
    {
        _repositorio = repositorio;
        _dialogo = dialogo;

        SalvarCommand = new Command(async () => await SalvarAsync());
        ExcluirCommand = new Command(async () => await ExcluirAsync());
        NovoCommand = new Command(LimparFormulario);
    }

    public ObservableCollection<Cliente> Clientes { get; } = new();

    public string Nome
    {
        get => _nome;
        set => SetProperty(ref _nome, value);
    }

    public string RG
    {
        get => _rg;
        set => SetProperty(ref _rg, value);
    }

    public string Telefone
    {
        get => _telefone;
        set => SetProperty(ref _telefone, value);
    }

    /// <summary>Cliente tocado na lista; ao selecionar, o formulário é preenchido para edição.</summary>
    public Cliente? Selecionado
    {
        get => _selecionado;
        set
        {
            if (!SetProperty(ref _selecionado, value))
                return;

            if (value is not null)
            {
                Nome = value.Nome;
                RG = value.RG;
                Telefone = value.Telefone;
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

        Clientes.Clear();
        foreach (var cliente in lista)
            Clientes.Add(cliente);
    }

    private async Task SalvarAsync()
    {
        var nome = Nome.Trim();
        var rg = SomenteDigitos(RG);
        var telefone = SomenteDigitos(Telefone);

        var erro = Validar(nome, rg, telefone);
        if (erro is not null)
        {
            await _dialogo.AvisarAsync("Dados inválidos", erro);
            return;
        }

        try
        {
            var cliente = _selecionado ?? new Cliente();
            var novo = cliente.CodigoCliente == 0;

            cliente.Nome = nome;
            cliente.RG = rg;
            cliente.Telefone = telefone;

            await _repositorio.SalvarAsync(cliente);
            await CarregarAsync();
            LimparFormulario();

            await _dialogo.AvisarAsync("Pronto", novo ? "Cliente cadastrado." : "Cliente atualizado.");
        }
        catch (Exception ex)
        {
            await _dialogo.AvisarAsync("Erro", $"Não foi possível salvar o cliente: {ex.Message}");
        }
    }

    private async Task ExcluirAsync()
    {
        if (_selecionado is null)
        {
            await _dialogo.AvisarAsync("Atenção", "Toque em um cliente da lista para excluí-lo.");
            return;
        }

        var cliente = _selecionado;

        try
        {
            if (await _repositorio.PossuiComprasAsync(cliente.CodigoCliente))
            {
                await _dialogo.AvisarAsync("Não foi possível excluir",
                    $"{cliente.Nome} possui compras registradas. Exclua as compras primeiro.");
                return;
            }

            if (!await _dialogo.ConfirmarAsync("Confirmar exclusão", $"Excluir o cliente {cliente.Nome}?"))
                return;

            await _repositorio.ExcluirAsync(cliente);
            await CarregarAsync();
            LimparFormulario();
        }
        catch (Exception ex)
        {
            await _dialogo.AvisarAsync("Erro", $"Não foi possível excluir o cliente: {ex.Message}");
        }
    }

    private void LimparFormulario()
    {
        Selecionado = null;
        Nome = string.Empty;
        RG = string.Empty;
        Telefone = string.Empty;
    }

    private static string? Validar(string nome, string rg, string telefone)
    {
        if (nome.Length < 2)
            return "Informe o nome do cliente.";

        if (rg.Length is < 5 or > 12)
            return "O RG deve ter entre 5 e 12 dígitos (somente números).";

        if (telefone.Length is not (10 or 11))
            return "O telefone deve ter DDD + número (10 ou 11 dígitos).";

        return null;
    }
}
