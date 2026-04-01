using Microsoft.AspNetCore.Mvc;
using Web.Ej1;

namespace Web.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej1Controller : ControllerBase
{

    [HttpGet]
    public List<string> Get(string persona1, string persona2, string persona3)
    {
        var personas = new List<string>();
        var p1 = new Persona(persona1);
        var p2 = new Persona(persona2);
        var p3 = new Persona(persona3);
        personas.Add(p1.GetSaludo());
        personas.Add(p2.GetSaludo());
        personas.Add(p3.GetSaludo());


        return personas;
    }
}