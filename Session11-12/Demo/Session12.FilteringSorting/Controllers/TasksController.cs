using Microsoft.AspNetCore.Mvc;
using Session12.FilteringSorting.Models;
using Session12.FilteringSorting.Services;

namespace Session12.FilteringSorting.Controllers;

// ===== 11.6 A thin controller (notes §11.6) =====
[ApiController]
[Route("api/tasks")]
public class TasksController(TaskService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] TaskFilterParams filters) =>
        Ok(service.GetAll(filters));
}
