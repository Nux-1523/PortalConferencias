namespace PortalConferencias.Models
{
    public class Registro
    {
        public int RegistroId { get; set; }

        public int ConferenciaId { get; set; }

        public int AsistenteId { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Campos para mostrar nombres en el listado
        public string? NombreConferencia { get; set; }

        public string? NombreAsistente { get; set; }
    }
}