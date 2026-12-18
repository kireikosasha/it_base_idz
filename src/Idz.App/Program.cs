using Idz.App.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Idz.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var services = Bootstrap.Build();
        Application.Run(services.GetRequiredService<MainForm>());
    }
}
