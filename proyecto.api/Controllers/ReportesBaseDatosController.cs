using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using proyect.application.Services;
using proyect.domain.Constants;

namespace proyecto.api.Controllers;

[ApiController]
[Route("api/reportes-bd")]
[Authorize(Roles = RolesSistemas.RolAdmin)]
public sealed class ReportesBaseDatosController(ReportesBaseDatosService service) : ControllerBase
{
    [HttpGet("campanias")]
    public async Task<IActionResult> Campanias(CancellationToken ct) => Ok(await service.CampaniasAsync(ct));

    [HttpGet("areas")]
    public async Task<IActionResult> Areas(CancellationToken ct) => Ok(await service.AreasAsync(ct));

    [HttpGet("colaboradores")]
    public async Task<IActionResult> Colaboradores(CancellationToken ct, int? idArea = null, int pagina = 1, int tamanio = 25)
        => Ok(await service.ColaboradoresAsync(idArea, pagina, tamanio, ct));

    [HttpGet("campanias/{id:int}/indicadores")]
    public async Task<IActionResult> Indicadores(int id, CancellationToken ct, int? idSucursal = null, int? idArea = null)
        => Ok(await service.IndicadoresCampaniaAsync(id, idSucursal, idArea, ct));

    [HttpGet("reincidentes")]
    public async Task<IActionResult> Reincidentes(DateTimeOffset desde, DateTimeOffset hasta, CancellationToken ct, int minimoClics = 2)
        => Ok(await service.ReincidentesAsync(desde, hasta, minimoClics, ct));

    [HttpPost("depurar-refresh-tokens")]
    public async Task<IActionResult> DepurarRefreshTokens(CancellationToken ct, int diasRetencion = 30)
        => Ok(await service.DepurarRefreshTokensAsync(diasRetencion, ct));
}
