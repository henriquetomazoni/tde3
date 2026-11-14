namespace tde3.Services;

/// <summary>Abstrai os alertas para que os ViewModels não dependam de nenhuma Page.</summary>
public interface IDialogService
{
    Task AvisarAsync(string titulo, string mensagem);
    Task<bool> ConfirmarAsync(string titulo, string mensagem);
}
