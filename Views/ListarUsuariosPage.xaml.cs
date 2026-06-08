using RegistroUsuariosMaui.Services;
using RegistroUsuariosMaui.Models;

namespace RegistroUsuariosMaui.Views;

public partial class ListarUsuariosPage : ContentPage
{
    private Usuario? usuarioSeleccionado;

    public ListarUsuariosPage()
    {
        InitializeComponent();
        UsuariosCollectionView.ItemsSource = UsuarioService.Usuarios;
        CambiarEstadoBotones(false);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ActualizarMensajeListaVacia();
    }

    private void UsuariosCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        usuarioSeleccionado = e.CurrentSelection.FirstOrDefault() as Usuario;

        if (usuarioSeleccionado is null)
        {
            LimpiarFormulario();
            CambiarEstadoBotones(false);
            return;
        }

        NombreEditEntry.Text = usuarioSeleccionado.Nombre;
        ApellidoEditEntry.Text = usuarioSeleccionado.Apellido;
        CorreoEditEntry.Text = usuarioSeleccionado.Correo;

        MensajeLabel.Text = string.Empty;
        CambiarEstadoBotones(true);
    }

    private void ActualizarButton_Clicked(object? sender, EventArgs e)
    {
        if (usuarioSeleccionado is null)
        {
            MostrarMensaje("Seleccione un usuario.", Colors.Red);
            return;
        }

        string nombre = NombreEditEntry.Text?.Trim() ?? string.Empty;
        string apellido = ApellidoEditEntry.Text?.Trim() ?? string.Empty;
        string correo = CorreoEditEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarMensaje("El nombre no puede estar vacio.", Colors.Red);
            return;
        }

        Usuario usuarioActualizado = new()
        {
            Nombre = nombre,
            Apellido = apellido,
            Correo = correo
        };

        bool actualizado = UsuarioService.ActualizarUsuario(usuarioSeleccionado, usuarioActualizado);

        if (actualizado)
        {
            usuarioSeleccionado = usuarioActualizado;
            UsuariosCollectionView.SelectedItem = usuarioActualizado;
            MostrarMensaje("Usuario actualizado correctamente.", Color.FromArgb("#2E7D32"));
        }
    }

    private async void EliminarButton_Clicked(object? sender, EventArgs e)
    {
        if (usuarioSeleccionado is null)
        {
            MostrarMensaje("Seleccione un usuario.", Colors.Red);
            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Eliminar",
            $"Desea eliminar a {usuarioSeleccionado.NombreCompleto}?",
            "Si",
            "No");

        if (!confirmar)
        {
            return;
        }

        bool eliminado = UsuarioService.EliminarUsuario(usuarioSeleccionado);

        if (eliminado)
        {
            UsuariosCollectionView.SelectedItem = null;
            usuarioSeleccionado = null;
            LimpiarFormulario();
            CambiarEstadoBotones(false);
            ActualizarMensajeListaVacia();
            MostrarMensaje("Usuario eliminado correctamente.", Color.FromArgb("#2E7D32"));
        }
    }

    private void LimpiarFormulario()
    {
        NombreEditEntry.Text = string.Empty;
        ApellidoEditEntry.Text = string.Empty;
        CorreoEditEntry.Text = string.Empty;
    }

    private void CambiarEstadoBotones(bool activo)
    {
        ActualizarButton.IsEnabled = activo;
        EliminarButton.IsEnabled = activo;
    }

    private void ActualizarMensajeListaVacia()
    {
        VacioLabel.IsVisible = UsuarioService.Usuarios.Count == 0;
    }

    private void MostrarMensaje(string mensaje, Color color)
    {
        MensajeLabel.Text = mensaje;
        MensajeLabel.TextColor = color;
    }
}
