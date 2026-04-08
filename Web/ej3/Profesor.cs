namespace Web.Ej3;

public class Profesor : Persona
{
    public Profesor(string nombre) : base(nombre)
    {
    }

    public override string Saludar()
    {
        return $"Hola soy el profesor {Nombre}";
    }

    public string Explicar()
    {
        return "Estoy explicando";
    }
}
