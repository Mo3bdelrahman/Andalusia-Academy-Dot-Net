using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Session11.Versioning.Controllers;

// ===== 5.3 The v1 contract (notes §5.3) =====
// Deprecated = true: still works, but every response says "move to v2" (notes §6.1).
[ApiController]
[ControllerName("Users")]           // both classes are the same "Users" API (notes §6.2)
[ApiVersion("1.0", Deprecated = true)]
[Route("api/v{version:apiVersion}/users")]
public class UsersV1Controller : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult Get(int id) =>
        Ok(new { id, name = "Ahmed Hassan" });
}
