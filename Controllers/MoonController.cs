using Luna.Models;
using Luna.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luna.Controllers;

[ApiController]
[Route("api/moon")]
public class MoonController : ControllerBase
{
    private readonly IMoonService _service;

    
    public MoonController(IMoonService service)
    {
        _service = service;
    }

    
    [HttpGet("month/{year:int}/{month:int}")]
    public ActionResult<MonthInfo> GetMonth(int year, int month)
    {
        if (year < 1900 || year > 2100 || month < 1 || month > 12)
        {
            return BadRequest("Год должен быть от 1900 до 2100, месяц от 1 до 12.");
        }
        return _service.GetMonth(year, month);
    }

   
}