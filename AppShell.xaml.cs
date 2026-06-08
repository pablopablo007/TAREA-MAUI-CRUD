using RegistroUsuariosMaui.Views;

namespace RegistroUsuariosMaui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ListarUsuariosPage), typeof(ListarUsuariosPage));
    }
}
