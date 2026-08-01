using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace CityInfo.API.Controllers;

[Route("api/files")]
[ApiController]
public class FilesController : ControllerBase
{
    private readonly FileExtensionContentTypeProvider _fileExtesioncontentTypeProvider;

    public FilesController(FileExtensionContentTypeProvider fileExtensionContentTypeProvider)
    {
        _fileExtesioncontentTypeProvider = fileExtensionContentTypeProvider
                                           ?? throw new ArgumentNullException(nameof(fileExtensionContentTypeProvider));
    }

    [HttpGet("{fileId}")]
    public ActionResult GetFile(string fileId)
    {
        var pathToFile = "";
        
        if (!System.IO.File.Exists(fileId))
            return NotFound();
        
        if (!_fileExtesioncontentTypeProvider.TryGetContentType(pathToFile, out var contentType))
            contentType = "application/octet-stream";
        
        var bytes = System.IO.File.ReadAllBytes(fileId);
        
        return File(bytes, contentType, Path.GetFileName(pathToFile));
    }
}