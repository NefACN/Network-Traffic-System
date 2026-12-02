using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyect.infrastructure.Persistence.Migrations
{
    // vistas, funciones y procedimiento de reportes
    public partial class VistasYProcedimientosReportes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE VIEW vw_resumen_campanias AS
                SELECT c.id_campania,
                       c.titulo,
                       c.tipo_evaluacion,
                       e.nombre_estado AS estado,
                       c.estado_aprobacion,
                       c.fecha_inicio_programada,
                       c.fecha_fin_programada,
                       c.fecha_finalizacion,
                       m.envios,
                       m.participantes,
                       m.aceptados,
                       m.aperturas,
                       m.clics,
                       m.reportes,
                       m.credenciales,
                       m.capacitaciones,
                       round(100.0 * m.clics / NULLIF(m.aceptados, 0), 2) AS tasa_clic,
                       round(100.0 * m.reportes / NULLIF(m.aceptados, 0), 2) AS tasa_reporte
                FROM campanias_simulacion c
                JOIN estados_flujo e ON e.id_estado = c.id_estado
                CROSS JOIN LATERAL (
                    SELECT count(*)::int AS envios,
                           count(DISTINCT s.id_usuario)::int AS participantes,
                           count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted')::int AS aceptados,
                           count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.fue_abierto)::int AS aperturas,
                           count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.hizo_clic)::int AS clics,
                           count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.fecha_reporte IS NOT NULL)::int AS reportes,
                           count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.ingreso_credenciales)::int AS credenciales,
                           count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.capacitacion_completa)::int AS capacitaciones
                    FROM envios_simulacion s
                    WHERE s.id_campania = c.id_campania
                ) m;
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE VIEW vw_riesgo_por_area AS
                SELECT a.id_area,
                       a.nombre AS area,
                       a.activo,
                       (SELECT count(*)::int FROM usuarios u WHERE u.id_area = a.id_area AND u.activo) AS colaboradores_activos,
                       m.envios,
                       m.clics,
                       m.reportes,
                       m.credenciales,
                       round(100.0 * m.clics / NULLIF(m.envios, 0), 2) AS tasa_clic,
                       round(100.0 * m.reportes / NULLIF(m.envios, 0), 2) AS tasa_reporte
                FROM areas_operativas a
                CROSS JOIN LATERAL (
                    SELECT count(*)::int AS envios,
                           count(*) FILTER (WHERE s.hizo_clic)::int AS clics,
                           count(*) FILTER (WHERE s.fecha_reporte IS NOT NULL)::int AS reportes,
                           count(*) FILTER (WHERE s.ingreso_credenciales)::int AS credenciales
                    FROM envios_simulacion s
                    WHERE s."IdAreaRegistro" = a.id_area
                      AND s."EstadoEntrega" = 'accepted'
                ) m;
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE VIEW vw_actividad_colaboradores AS
                SELECT u.id_usuario,
                       u.nombre || ' ' || u.apellido AS nombre_completo,
                       u.activo,
                       u.id_sucursal,
                       su.nombre AS sucursal,
                       u.id_area,
                       ar.nombre AS area,
                       u.cyber_score,
                       u."PuntosEducativos" AS puntos_educativos,
                       e.envios_recibidos,
                       e.clics,
                       e.reportes,
                       i.cursos_completados,
                       i.cursos_aprobados,
                       GREATEST(e.ultima, i.ultima) AS ultima_actividad
                FROM usuarios u
                LEFT JOIN sucursales su ON su.id_sucursal = u.id_sucursal
                LEFT JOIN areas_operativas ar ON ar.id_area = u.id_area
                CROSS JOIN LATERAL (
                    SELECT count(*)::int AS envios_recibidos,
                           count(*) FILTER (WHERE s.hizo_clic)::int AS clics,
                           count(*) FILTER (WHERE s.fecha_reporte IS NOT NULL)::int AS reportes,
                           max(GREATEST(s."FechaApertura", s.fecha_vulneracion, s.fecha_reporte, s.fecha_capacitacion)) AS ultima
                    FROM envios_simulacion s
                    WHERE s.id_usuario = u.id_usuario
                ) e
                CROSS JOIN LATERAL (
                    SELECT count(*) FILTER (WHERE c.fecha_completado IS NOT NULL)::int AS cursos_completados,
                           count(*) FILTER (WHERE c.exitoso)::int AS cursos_aprobados,
                           max(COALESCE(c.fecha_completado, c.fecha_inicio)) AS ultima
                    FROM intentos_curso_voluntario c
                    WHERE c.id_usuario = u.id_usuario
                ) i;
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION fn_indicadores_campania(
                    p_id_campania integer,
                    p_id_sucursal integer DEFAULT NULL,
                    p_id_area integer DEFAULT NULL)
                RETURNS TABLE (
                    envios integer,
                    aceptados integer,
                    aperturas integer,
                    clics integer,
                    reportes integer,
                    credenciales integer,
                    capacitaciones integer,
                    tasa_clic numeric,
                    tasa_reporte numeric)
                LANGUAGE sql
                STABLE
                AS $$
                    SELECT m.envios, m.aceptados, m.aperturas, m.clics, m.reportes, m.credenciales, m.capacitaciones,
                           round(100.0 * m.clics / NULLIF(m.aceptados, 0), 2),
                           round(100.0 * m.reportes / NULLIF(m.aceptados, 0), 2)
                    FROM (
                        SELECT count(*)::int AS envios,
                               count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted')::int AS aceptados,
                               count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.fue_abierto)::int AS aperturas,
                               count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.hizo_clic)::int AS clics,
                               count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.fecha_reporte IS NOT NULL)::int AS reportes,
                               count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.ingreso_credenciales)::int AS credenciales,
                               count(*) FILTER (WHERE s."EstadoEntrega" = 'accepted' AND s.capacitacion_completa)::int AS capacitaciones
                        FROM envios_simulacion s
                        WHERE s.id_campania = p_id_campania
                          AND (p_id_sucursal IS NULL OR s."IdSucursalRegistro" = p_id_sucursal)
                          AND (p_id_area IS NULL OR s."IdAreaRegistro" = p_id_area)
                    ) m;
                $$;
                """);

            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION fn_colaboradores_reincidentes(
                    p_desde timestamp with time zone,
                    p_hasta timestamp with time zone,
                    p_minimo_clics integer DEFAULT 2)
                RETURNS TABLE (
                    id_usuario integer,
                    nombre_completo text,
                    id_area integer,
                    area character varying,
                    clics integer,
                    ultima_vulneracion timestamp with time zone)
                LANGUAGE sql
                STABLE
                AS $$
                    SELECT u.id_usuario,
                           u.nombre || ' ' || u.apellido,
                           u.id_area,
                           ar.nombre,
                           count(*)::int,
                           max(s.fecha_vulneracion)
                    FROM envios_simulacion s
                    JOIN usuarios u ON u.id_usuario = s.id_usuario
                    LEFT JOIN areas_operativas ar ON ar.id_area = u.id_area
                    WHERE s.hizo_clic
                      AND s.fecha_vulneracion BETWEEN p_desde AND p_hasta
                    GROUP BY u.id_usuario, u.nombre, u.apellido, u.id_area, ar.nombre
                    HAVING count(*) >= p_minimo_clics
                    ORDER BY count(*) DESC, max(s.fecha_vulneracion) DESC;
                $$;
                """);

            // solo borra tokens ya vencidos; los revocados vigentes se conservan para detectar reutilizacion
            migrationBuilder.Sql("""
                CREATE OR REPLACE PROCEDURE sp_depurar_refresh_tokens(
                    p_dias_retencion integer,
                    INOUT p_eliminados integer DEFAULT NULL)
                LANGUAGE plpgsql
                AS $$
                BEGIN
                    IF p_dias_retencion IS NULL OR p_dias_retencion < 1 THEN
                        RAISE EXCEPTION 'p_dias_retencion debe ser mayor o igual a 1';
                    END IF;

                    DELETE FROM refresh_tokens
                    WHERE fecha_expiracion < now() - make_interval(days => p_dias_retencion);

                    GET DIAGNOSTICS p_eliminados = ROW_COUNT;
                END;
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_depurar_refresh_tokens(integer, integer);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS fn_colaboradores_reincidentes(timestamp with time zone, timestamp with time zone, integer);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS fn_indicadores_campania(integer, integer, integer);");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_actividad_colaboradores;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_riesgo_por_area;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_resumen_campanias;");
        }
    }
}
