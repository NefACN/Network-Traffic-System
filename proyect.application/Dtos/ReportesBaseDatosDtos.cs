namespace proyect.application.Dtos;

public sealed record IndicadoresCampaniaDto(
    int Envios,
    int Aceptados,
    int Aperturas,
    int Clics,
    int Reportes,
    int Credenciales,
    int Capacitaciones,
    decimal? TasaClic,
    decimal? TasaReporte);

public sealed record ColaboradorReincidenteDto(
    int IdUsuario,
    string NombreCompleto,
    int? IdArea,
    string? Area,
    int Clics,
    DateTime UltimaVulneracion);

public sealed record DepuracionTokensDto(int Eliminados);
