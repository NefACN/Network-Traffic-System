namespace proyect.domain.Entidades
{
    // solo lectura > vw_resumen_campanias
    public class ResumenCampaniaVista
    {
        public int IdCampania { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string TipoEvaluacion { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string EstadoAprobacion { get; set; } = string.Empty;
        public DateTime? FechaInicioProgramada { get; set; }
        public DateTime? FechaFinProgramada { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public int Envios { get; set; }
        public int Participantes { get; set; }
        public int Aceptados { get; set; }
        public int Aperturas { get; set; }
        public int Clics { get; set; }
        public int Reportes { get; set; }
        public int Credenciales { get; set; }
        public int Capacitaciones { get; set; }
        public decimal? TasaClic { get; set; }
        public decimal? TasaReporte { get; set; }
    }

    // solo lectura >  vw_riesgo_por_area
    public class RiesgoAreaVista
    {
        public int IdArea { get; set; }
        public string Area { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public int ColaboradoresActivos { get; set; }
        public int Envios { get; set; }
        public int Clics { get; set; }
        public int Reportes { get; set; }
        public int Credenciales { get; set; }
        public decimal? TasaClic { get; set; }
        public decimal? TasaReporte { get; set; }
    }

    // solo lectura > vw_actividad_colaboradores
    public class ActividadColaboradorVista
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public int? IdSucursal { get; set; }
        public string? Sucursal { get; set; }
        public int? IdArea { get; set; }
        public string? Area { get; set; }
        public int CyberScore { get; set; }
        public int PuntosEducativos { get; set; }
        public int EnviosRecibidos { get; set; }
        public int Clics { get; set; }
        public int Reportes { get; set; }
        public int CursosCompletados { get; set; }
        public int CursosAprobados { get; set; }
        public DateTime? UltimaActividad { get; set; }
    }
}
