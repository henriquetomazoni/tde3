namespace tde3.Services;

public class DialogService : IDialogService
{
    public Task AvisarAsync(string titulo, string mensagem) =>
        Shell.Current.DisplayAlertAsync(titulo, mensagem, "OK");

    public Task<bool> ConfirmarAsync(string titulo, string mensagem) =>
        Shell.Current.DisplayAlertAsync(titulo, mensagem, "Sim", "Não");
}
