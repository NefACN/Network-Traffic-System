using Microsoft.EntityFrameworkCore;
using proyect.domain.Entidades;

namespace proyect.infrastructure.Persistence;

//mapeados de vistas de reportes
internal static class VistasReportesConfiguration
{
    public static void ConfigureVistasReportes(this ModelBuilder b)
    {
        b.Entity<ResumenCampaniaVista>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_resumen_campanias");
            e.Property(x => x.IdCampania).HasColumnName("id_campania");
            e.Property(x => x.Titulo).HasColumnName("titulo");
            e.Property(x => x.TipoEvaluacion).HasColumnName("tipo_evaluacion");
            e.Property(x => x.Estado).HasColumnName("estado");
            e.Property(x => x.EstadoAprobacion).HasColumnName("estado_aprobacion");
            e.Property(x => x.FechaInicioProgramada).HasColumnName("fecha_inicio_programada");
            e.Property(x => x.FechaFinProgramada).HasColumnName("fecha_fin_programada");
            e.Property(x => x.FechaFinalizacion).HasColumnName("fecha_finalizacion");
            e.Property(x => x.Envios).HasColumnName("envios");
            e.Property(x => x.Participantes).HasColumnName("participantes");
            e.Property(x => x.Aceptados).HasColumnName("aceptados");
            e.Property(x => x.Aperturas).HasColumnName("aperturas");
            e.Property(x => x.Clics).HasColumnName("clics");
            e.Property(x => x.Reportes).HasColumnName("reportes");
            e.Property(x => x.Credenciales).HasColumnName("credenciales");
            e.Property(x => x.Capacitaciones).HasColumnName("capacitaciones");
            e.Property(x => x.TasaClic).HasColumnName("tasa_clic");
            e.Property(x => x.TasaReporte).HasColumnName("tasa_reporte");
        });

        b.Entity<RiesgoAreaVista>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_riesgo_por_area");
            e.Property(x => x.IdArea).HasColumnName("id_area");
            e.Property(x => x.Area).HasColumnName("area");
            e.Property(x => x.Activo).HasColumnName("activo");
            e.Property(x => x.ColaboradoresActivos).HasColumnName("colaboradores_activos");
            e.Property(x => x.Envios).HasColumnName("envios");
            e.Property(x => x.Clics).HasColumnName("clics");
            e.Property(x => x.Reportes).HasColumnName("reportes");
            e.Property(x => x.Credenciales).HasColumnName("credenciales");
            e.Property(x => x.TasaClic).HasColumnName("tasa_clic");
            e.Property(x => x.TasaReporte).HasColumnName("tasa_reporte");
        });

        b.Entity<ActividadColaboradorVista>(e =>
        {
            e.HasNoKey();
            e.ToView("vw_actividad_colaboradores");
            e.Property(x => x.IdUsuario).HasColumnName("id_usuario");
            e.Property(x => x.NombreCompleto).HasColumnName("nombre_completo");
            e.Property(x => x.Activo).HasColumnName("activo");
            e.Property(x => x.IdSucursal).HasColumnName("id_sucursal");
            e.Property(x => x.Sucursal).HasColumnName("sucursal");
            e.Property(x => x.IdArea).HasColumnName("id_area");
            e.Property(x => x.Area).HasColumnName("area");
            e.Property(x => x.CyberScore).HasColumnName("cyber_score");
            e.Property(x => x.PuntosEducativos).HasColumnName("puntos_educativos");
            e.Property(x => x.EnviosRecibidos).HasColumnName("envios_recibidos");
            e.Property(x => x.Clics).HasColumnName("clics");
            e.Property(x => x.Reportes).HasColumnName("reportes");
            e.Property(x => x.CursosCompletados).HasColumnName("cursos_completados");
            e.Property(x => x.CursosAprobados).HasColumnName("cursos_aprobados");
            e.Property(x => x.UltimaActividad).HasColumnName("ultima_actividad");
        });
    }
}
