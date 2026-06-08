using RegistroUsuariosMaui.Models;
using RegistroUsuariosMaui.Services;
using RegistroUsuariosMaui.Views;

namespace RegistroUsuariosMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void RegistrarButton_Clicked(object? sender, EventArgs e)
    {
        string nombre = NombreEntry.Text?.Trim() ?? string.Empty;
        string apellido = ApellidoEntry.Text?.Trim() ?? string.Empty;
        string correo = CorreoEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            MensajeLabel.TextColor = Colors.Red;
            MensajeLabel.Text = "Ingrese el nombre del usuario.";
            return;
        }

        UsuarioService.AgregarUsuario(new Usuario
        {
            Nombre = nombre,
            Apellido = apellido,
            Correo = correo
        });

        NombreEntry.Text = string.Empty;
        ApellidoEntry.Text = string.Empty;
        CorreoEntry.Text = string.Empty;

        MensajeLabel.TextColor = Color.FromArgb("#2E7D32");
        MensajeLabel.Text = "Usuario registrado correctamente.";
    }

    private async void ListarButton_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListarUsuariosPage));
    }
}
