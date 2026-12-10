using Microsoft.AspNetCore.Mvc;
using Session09.CommonMistakes.Models;

namespace Session09.CommonMistakes.Controllers;

// ✅ The same endpoints, with the status code doing the talking (notes §6, §9).
[ApiController]
[Route("api/right")]
public class RightController : ControllerBase
{
    // ✅ 1. A missing resource is a 404
    [HttpGet("orders/{id:int}")]
    public IActionResult GetOrder(int id)
    {
        Order? order = Store.Orders.FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound() : Ok(order);
    }

    // ✅ 2. A failed login is a 401
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        bool valid = request.Username == "sara" && request.Password == "correct-horse";
        return valid ? Ok(new { message = "welcome" }) : Unauthorized();
    }

    // ✅ 3. A create is a 201 with a Location header
    [HttpPost("orders")]
    public IActionResult CreateOrder(Order order)
    {
        order.Id = Store.NextId();
        Store.Orders.Add(order);
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    // ✅ 4. Changing one field of a resource is a PATCH on the resource's URL
    [HttpPatch("orders/{id:int}")]
    public IActionResult UpdateOrder(int id, OrderPatch patch)
    {
        Order? order = Store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }
        if (patch.IsShipped is not null)
        {
            order.IsShipped = patch.IsShipped.Value;
        }
        return Ok(order);
    }

    // ✅ 5. Check for null yourself and return 404
    [HttpGet("orders/maybe/{id:int}")]
    public IActionResult GetMaybe(int id)
    {
        Order? order = Store.Orders.FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound() : Ok(order);
    }

    // ✅ 6. No identity → 401; known but not allowed → 403
    [HttpGet("reports")]
    public IActionResult Reports()
    {
        string? user = Request.Headers["X-User"];
        string? role = Request.Headers["X-Role"];
        if (string.IsNullOrEmpty(user))
        {
            return Unauthorized();
        }
        if (role != "admin")
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }
        return Ok(new { report = "sales" });
    }

    // ✅ 7. Without an authentication scheme, send the 403 yourself
    [HttpGet("secrets")]
    public IActionResult Secrets()
    {
        return Problem(statusCode: StatusCodes.Status403Forbidden, title: "You can't read secrets");
    }
}

public class OrderPatch
{
    public bool? IsShipped { get; set; }
}
