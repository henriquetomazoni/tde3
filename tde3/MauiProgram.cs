using Microsoft.Extensions.Logging;
using tde3.Data;
using tde3.Services;
using tde3.ViewModels;
using tde3.Views;

namespace tde3;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Dados
        var caminhoBanco = Path.Combine(FileSystem.AppDataDirectory, "loja.db3");
        builder.Services.AddSingleton(new LojaDatabase(caminhoBanco));
        builder.Services.AddSingleton<ClienteRepository>();
        builder.Services.AddSingleton<ProdutoRepository>();
        builder.Services.AddSingleton<CompraRepository>();

        // Serviços
        builder.Services.AddSingleton<IDialogService, DialogService>();

        // ViewModels e páginas (o Shell resolve as páginas pelo container de DI)
        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ProdutosViewModel>();
        builder.Services.AddTransient<ComprasViewModel>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ProdutosPage>();
        builder.Services.AddTransient<ComprasPage>();

        return builder.Build();
    }
}
