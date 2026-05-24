using Microsoft.AspNetCore.Mvc;
using NanoGuardian.Api.Models;

namespace NanoGuardian.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertasController : ControllerBase
    {
        [HttpGet]
        public IActionResult ObtenerAlerta()
        {
            var alerta = new Alerta
            {
                Paciente = "Joseph",
                FuerzaImpactoG = 5,
                Estado = "Monitoreando"
            };

            return Ok(alerta);
        }
        [HttpGet("ultima")]
        public IActionResult ObtenerUltimaAlerta()
        {
            var alerta = new Alerta
            {
                Paciente = "Joseph",
                FuerzaImpactoG = 7,
                Estado = "¡Caída detectada!"
            };

            return Ok(alerta);
        }
    }
}
