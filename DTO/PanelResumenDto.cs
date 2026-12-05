namespace ProyectoFinalGrupo3.DTO
{
    public class PanelResumenDto
    {
        public int EquiposActivos { get; set; }
        public int UnidadesDisponibles { get; set; }
        public int AlquileresActivos { get; set; }
        public int AlquileresVencidos { get; set; }
        public decimal IngresosMes { get; set; }
        public List<PanelAlquilerDto> AlquileresPendientes { get; set; } = new();
    }

    public class PanelAlquilerDto
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
