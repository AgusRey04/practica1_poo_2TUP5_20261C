using Microsoft.AspNetCore.Mvc;
using Web.Ej3;

namespace Web.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej3Controller : ControllerBase
{
    [HttpPost("Persona")]
    public IActionResult CreatePersona(string nombre)
    {
        if (nombre == null)
        {
            return BadRequest("Debe enviar el nombre de la persona.");
        }

        var persona = new Persona(nombre);
        return Ok(new
        {
            saludo = persona.Saludar()
        });
    }

    [HttpPost("Estudiante")]
    public IActionResult CreateEstudiante(string nombre, int edad)
    {
        if (nombre == null)
        {
            return BadRequest("Debe enviar el nombre del estudiante.");
        }

        var estudiante = new Estudiante(nombre);
        estudiante.SetEdad(edad);

        return Ok(new
        {
            saludo = estudiante.Saludar(),
            edad = estudiante.MostrarEdad(),
            estudiando = estudiante.Estudiar()
        });
    }

    [HttpPost("Profesor")]
    public IActionResult CreateProfesor(string nombre, int edad)
    {
        if (nombre == null)
        {
            return BadRequest("Debe enviar el nombre del profesor.");
        }

        var profesor = new Profesor(nombre);
        profesor.SetEdad(edad);

        return Ok(new
        {
            saludo = profesor.Saludar(),
            explicacion = profesor.Explicar()
        });
    }
}
