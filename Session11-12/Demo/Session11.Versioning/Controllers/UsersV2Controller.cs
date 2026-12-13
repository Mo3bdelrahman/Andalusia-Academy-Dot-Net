using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Session11.Versioning.Controllers;

// ===== 5.4 The v2 contract: the breaking change (notes §5.4) =====
// "name" is split in two. Old clients keep calling v1, new clients call v2.
[ApiController]
[ControllerName("Users")]           // both classes are the same "Users" API (notes §6.2)
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/users")]
public class UsersV2Controller : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id) =>
        Ok(new
        {
            id,
            firstName = "Ahmed",
            lastName = "Hassan",
            createdAt = DateTime.UtcNow,
        });
}
