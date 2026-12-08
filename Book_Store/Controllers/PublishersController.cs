using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublishersController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public PublishersController(IUnitOfWork uow) => _uow = uow;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var publishers = await _uow.Repository<Publisher>().Query()
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new { p.Id, p.Name, BooksCount = p.Books.Count })
            .ToListAsync();

        return Ok(publishers);
    }
}