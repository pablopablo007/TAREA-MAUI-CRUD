using System.Collections.ObjectModel;
using RegistroUsuariosMaui.Models;

namespace RegistroUsuariosMaui.Services;

public static class UsuarioService
{
    private static readonly ObservableCollection<Usuario> usuarios = [];

    public static ObservableCollection<Usuario> Usuarios => usuarios;

    public static void AgregarUsuario(Usuario usuario)
    {
        usuarios.Add(usuario);
    }

    public static bool ActualizarUsuario(Usuario usuarioActual, Usuario usuarioActualizado)
    {
        int indice = usuarios.IndexOf(usuarioActual);

        if (indice == -1)
        {
            return false;
        }

        usuarios[indice] = usuarioActualizado;
        return true;
    }

    public static bool EliminarUsuario(Usuario usuario)
    {
        return usuarios.Remove(usuario);
    }
}
