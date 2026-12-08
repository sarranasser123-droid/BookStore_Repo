using System.ComponentModel.DataAnnotations;
using Book_Store.Models;
using Book_Store.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store.Controllers;

public class ContactDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, StringLength(150)]
    public string Subject { get; set; } = null!;

    [Required, StringLength(2000)]
    public string Message { get; set; } = null!;
}

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public ContactController(IUnitOfWork uow) => _uow = uow;

    [HttpPost]
    public async Task<IActionResult> Send(ContactDto dto)
    {
        await _uow.Repository<ContactMessage>().AddAsync(new ContactMessage
        {
            Name = dto.Name,
            Email = dto.Email,
            Subject = dto.Subject,
            Message = dto.Message
        });
        await _uow.CompleteAsync();

        return Ok(new { message = "Thanks, we received your message" });
    }
}
