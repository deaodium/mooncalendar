using Luna.Models;
using Luna.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luna.Controllers;


[ApiController]
[Route("api/moon")]
public class MoonController : ControllerBase
{
    private readonly IMoonService _service;

    // Сервис приходит через конструктор (DI)
    public MoonController(IMoonService service)
    {
        _service = service;
    }

    // GET /api/moon/month/2026/12
    [HttpGet("month/{year:int}/{month:int}")]
    public MonthInfo GetMonth(int year, int month)
    {
        return _service.GetMonth(year, month);
    }

    // GET /api/moon/day/2026/12/24
    [HttpGet("day/{year:int}/{month:int}/{day:int}")]
    public DayInfo GetDay(int year, int month, int day)
    {
        return _service.GetDay(year, month, day);
    }
}