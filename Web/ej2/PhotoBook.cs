namespace Web.Ej2;

public class PhotoBook
{

    private static int nextId = 1;

    public int Id { get; private set; }
    protected int NumPages { get; set; }

    public PhotoBook(int numPages)
    {
        Id = nextId++;
        NumPages = numPages;
    }
    public PhotoBook()
    {
        Id = nextId++;
        NumPages = 16;
    }

    public string GetNumberPages()
    {
        return $"El numero de paginas del fotolibro es: {NumPages}";
    }
}
