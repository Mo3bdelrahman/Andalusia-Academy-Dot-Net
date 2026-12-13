using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Session11.Versioning.Controllers;

// ===== 4.3 Query string and header versioning (notes §4.3) =====
// One controller, two versions, NO version in the URL: the client picks with ?api-version= or Api-Version:.
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    [HttpGet("{id}")]
    [MapToApiVersion("1.0")]
    public IActionResult GetV1(int id) => Ok(new { id, name = "Keyboard", price = 750 });

    [HttpGet("{id}")]
    [MapToApiVersion("2.0")]
    public IActionResult GetV2(int id, ApiVersion version) =>
        Ok(new { id, name = "Keyboard", price = new { amount = 750, currency = "EGP" }, version = version.ToString() });
}
