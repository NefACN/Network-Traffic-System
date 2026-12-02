using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using proyect.application.Abstractions;
using proyect.application.Dtos;
using proyect.application.Exceptions;
using proyect.domain.Entidades;

namespace proyect.application.Services;

// consultas que leen las vistas y llaman a las funciones y procedimientos
public sealed class ReportesBaseDatosService(IApplicationDbContext db)
{
    public Task<List<ResumenCampaniaVista>> CampaniasAsync(CancellationToken ct) =>
        db.Set<ResumenCampaniaVista>().AsNoTracking()
            .OrderByDescending(c => c.IdCampania)
            .ToListAsync(ct);

    public Task<List<RiesgoAreaVista>> AreasAsync(CancellationToken ct) =>
        db.Set<RiesgoAreaVista>().AsNoTracking()
            .OrderByDescending(a => a.TasaClic ?? 0)
            .ThenBy(a => a.Area)
            .ToListAsync(ct);

    public async Task<object> ColaboradoresAsync(int? idArea, int pagina, int tamanio, CancellationToken ct)
    {
        if (tamanio is < 1 or > 200 || pagina < 1 || pagina > int.MaxValue / tamanio || idArea is < 1)
            throw new BusinessRuleException("La paginación o el área solicitada están fuera del rango permitido.");

        var q = db.Set<ActividadColaboradorVista>().AsNoTracking();
        if (idArea.HasValue)
            q = q.Where(c => c.IdArea == idArea);

        return new {
            pagina,
            tamanio,
            total = await q.CountAsync(ct),
            items = await q.OrderBy(c => c.NombreCompleto)
                .ThenBy(c => c.IdUsuario)
                .Skip((pagina - 1) * tamanio)
                .Take(tamanio)
                .ToListAsync(ct)
        };
    }

    public async Task<IndicadoresCampaniaDto> IndicadoresCampaniaAsync(int id, int? idSucursal, int? idArea, CancellationToken ct)
    {
        if (idSucursal is < 1 || idArea is < 1)
            throw new BusinessRuleException("Revisa la sucursal y el área.");

        if (!await db.CampaniasSimulacion.AnyAsync(c => c.Id_Campania == id, ct))
            throw new BusinessRuleException("La campaña no existe.", BusinessError.NotFound);

        return (await db.Database.SqlQuery<IndicadoresCampaniaDto>($"""
            SELECT envios AS "Envios", aceptados AS "Aceptados", aperturas AS "Aperturas", clics AS "Clics",
                   reportes AS "Reportes", credenciales AS "Credenciales", capacitaciones AS "Capacitaciones",
                   tasa_clic AS "TasaClic", tasa_reporte AS "TasaReporte"
            FROM fn_indicadores_campania({id}, CAST({idSucursal} AS integer), CAST({idArea} AS integer))
            """).ToListAsync(ct)).Single();
    }

    public Task<List<ColaboradorReincidenteDto>> ReincidentesAsync(DateTimeOffset desde, DateTimeOffset hasta, int minimoClics, CancellationToken ct)
    {
        if (desde > hasta || minimoClics is < 1 or > 100)
            throw new BusinessRuleException("Revisa el intervalo de fechas y el mínimo de clics (1 a 100).");

        return db.Database.SqlQuery<ColaboradorReincidenteDto>($"""
            SELECT id_usuario AS "IdUsuario", nombre_completo AS "NombreCompleto", id_area AS "IdArea",
                   area AS "Area", clics AS "Clics", ultima_vulneracion AS "UltimaVulneracion"
            FROM fn_colaboradores_reincidentes({desde.UtcDateTime}, {hasta.UtcDateTime}, {minimoClics})
            """).ToListAsync(ct);
    }

    public async Task<DepuracionTokensDto> DepurarRefreshTokensAsync(int diasRetencion, CancellationToken ct)
    {
        if (diasRetencion is < 1 or > 3650)
            throw new BusinessRuleException("Los días de retención deben estar entre 1 y 3650.");


        var conexion = db.Database.GetDbConnection();
        var abierta = conexion.State == System.Data.ConnectionState.Open;

        if (!abierta)
            await conexion.OpenAsync(ct);

        try
        {
            await using var comando = conexion.CreateCommand();
            comando.CommandText = "CALL sp_depurar_refresh_tokens(@dias, NULL)";
            comando.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();

            var parametro = comando.CreateParameter();
            parametro.ParameterName = "dias";
            parametro.Value = diasRetencion;
            comando.Parameters.Add(parametro);

            return new DepuracionTokensDto(Convert.ToInt32(await comando.ExecuteScalarAsync(ct)));
        }
        finally
        {
            if (!abierta)
                await conexion.CloseAsync();
        }
    }
}
