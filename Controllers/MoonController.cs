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
    public MonthInfo GetMonth(int year, int month)
    {
        return _service.GetMonth(year, month);
    }

    
    [HttpGet("day/{year:int}/{month:int}/{day:int}")]
    public DayInfo GetDay(int year, int month, int day)
    {
        return _service.GetDay(year, month, day);
    }
}