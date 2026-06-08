namespace RegistroUsuariosMaui.Models;

public class Usuario
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();
}
