using Microsoft.AspNetCore.Mvc;
using Web.Ej2;

namespace Web.Controllers;

[ApiController]
[Route("[controller]")]
public class Ej2Controller : ControllerBase
{
    private static readonly List<PhotoBook> albums = [];

    [HttpPost("AlbunStandar")]
    public string PostPhotoBookStandard([FromQuery] int numPages)
    {
        PhotoBook photoBook;
        if (numPages <= 0)
        {
            photoBook = new PhotoBook();
        }
        else
        {
            photoBook = new PhotoBook(numPages);
        }

        albums.Add(photoBook);

        return $"Se ha creado un fotolibro con {photoBook.GetNumberPages()}, ID: {photoBook.Id}";
    }

    [HttpPost("AlbunGrande")]
    public string PostBigPhotoBook()
    {
        var bigPhotoBook = new BigPhotoBook();
        albums.Add(bigPhotoBook);

        return $"Se ha creado un fotolibro grande con {bigPhotoBook.GetNumberPages()}, ID: {bigPhotoBook.Id}";
    }

    [HttpGet("ById")]
    public string GetAlbumByIdQuery([FromQuery] int id)
    {
        var album = albums.FirstOrDefault(a => a.Id == id);

        if (album == null)
        {
            return $" No se encontró un fotolibro con el ID {id}.";
        }

        return $"Se encontró un fotolibro con el ID {id}: {album.GetNumberPages()} páginas.";
    }

    [HttpGet("ByIdRoute/{id}")]
    public string GetAlbumByIdRoute(int id)
    {
        var album = albums.FirstOrDefault(a => a.Id == id);

        if (album == null)
        {
            return $" No se encontró un fotolibro con el ID {id}.";
        }

        return $"Se encontró un fotolibro con el ID {id}: {album.GetNumberPages()} páginas.";
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var result = albums.Select(a => new { Id = a.Id, NumberPages = a.GetNumberPages() }).ToList();
        return Ok(result);
    }
}