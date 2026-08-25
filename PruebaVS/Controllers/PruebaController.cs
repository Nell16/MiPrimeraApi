using Microsoft.AspNetCore.Mvc;

namespace PruebaVS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PruebaController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            string msn = "Hola mundo";
            return Ok(new { msn });
        }

        [HttpGet("iva")]
        public IActionResult CalcIVA([FromQuery] decimal precio)
        {
            decimal iva = precio * 0.15m;
            return Ok(new { precio, iva });
        }

        [HttpGet("presentacion")]
        public IActionResult Presentacion()
        {
            return Ok(new
            {
                nombre = "Nelson",
                apellido = "Lazo",
                cif = "23011829",
                carrera = "Ing. en Sistemas",
                edad = 22
            });
        }

        [HttpGet("clasificar-nota")]
        public IActionResult ClasificarNota([FromQuery] double nota = 85) //Modificar la nota
        {
            if (nota < 0 || nota > 100)
            {
                return BadRequest(new { mensaje = "La nota debe estar en un rango entre 0 y 100." });
            }

            string nivel;
            string descriptor;

            switch (nota)
            {
                case <= 59:
                    nivel = "Logro deficiente";
                    descriptor = "Dominio nulo: no se evidencian las habilidades, destrezas y capacidades esperadas.";
                    break;
                case <= 69:
                    nivel = "Logro en proceso inicial";
                    descriptor = "Dominio limitado: se evidencian habilidades parciales y dificultad para aplicarlas de forma autónoma.";
                    break;
                case <= 79:
                    nivel = "Logro en proceso intermedio";
                    descriptor = "Dominio parcial: aplica conocimientos esenciales, aunque requiere consolidar su integración y transferencia.";
                    break;
                case <= 89:
                    nivel = "Logrado suficientemente";
                    descriptor = "Dominio suficiente: aplica de manera integrada las habilidades y conocimientos en situaciones propias de la asignatura.";
                    break;
                default: // 90 – 100
                    nivel = "Logro destacado";
                    descriptor = "Dominio sobresaliente: evidencia autonomía, calidad técnica, innovación y transferencia del aprendizaje.";
                    break;
            }

            return Ok(new
            {
                nota,
                nivel,
                descriptor
            });
        }
    }
}