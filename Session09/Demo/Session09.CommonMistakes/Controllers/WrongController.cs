using Microsoft.AspNetCore.Mvc;
using Session09.CommonMistakes.Models;

namespace Session09.CommonMistakes.Controllers;

// ❌ Every endpoint here "works", but sends the WRONG signal (notes §6, §9). Compare with RightController.
[ApiController]
[Route("api/wrong")]
public class WrongController : ControllerBase
{
    // ❌ 1. 200 with an error in the body
    [HttpGet("orders/{id:int}")]
    public IActionResult GetOrder(int id)
    {
        Order? order = Store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return Ok(new { error = "order not found" });
        }
        return Ok(order);
    }

    // ❌ 2. 200 on a failed login
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        bool valid = request.Username == "sara" && request.Password == "correct-horse";
        return Ok(new { success = valid, message = valid ? "welcome" : "wrong password" });
    }

    // ❌ 3. 200 on a create: no 201, no Location header
    [HttpPost("orders")]
    public IActionResult CreateOrder(Order order)
    {
        order.Id = Store.NextId();
        Store.Orders.Add(order);
        return Ok(order);
    }

    // ❌ 4. The RPC trap: a verb in the URL, POST for everything
    [HttpPost("orders/ship/{id:int}")]
    public IActionResult ShipOrder(int id)
    {
        Order? order = Store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }
        order.IsShipped = true;
        return Ok(order);
    }

    // ❌ 5. Ok(null): you expect "200 null", ASP.NET Core actually sends 204 No Content
    [HttpGet("orders/maybe/{id:int}")]
    public IActionResult GetMaybe(int id)
    {
        return Ok(Store.Orders.FirstOrDefault(o => o.Id == id));
    }

    // ❌ 6. 401 for someone we DO know (should be 403)
    [HttpGet("reports")]
    public IActionResult Reports()
    {
        string? role = Request.Headers["X-Role"];
        if (role != "admin")
        {
            return Unauthorized();
        }
        return Ok(new { report = "sales" });
    }

    // ❌ 7. Forbid() when no authentication is set up → 500 InvalidOperationException
    [HttpGet("secrets")]
    public IActionResult Secrets()
    {
        return Forbid();
    }
}
