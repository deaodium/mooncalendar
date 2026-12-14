using Luna.Models;
using Luna.Repositories;

namespace Luna.Services;


public interface IMoonService
{
    DayInfo GetDay(int year, int month, int day);
    MonthInfo GetMonth(int year, int month);
}

public class MoonService : IMoonService
{
    
    private static readonly TimeSpan Offset = TimeSpan.FromHours(3);

    private readonly IMoonRepository _repository;

   
    public MoonService(IMoonRepository repository)
    {
        _repository = repository;
    }

    public DayInfo GetDay(int year, int month, int day)
    {
        return BuildDay(year, month, day, FindMainPhaseDays(year, month));
    }

    public MonthInfo GetMonth(int year, int month)
    {
        var mainPhaseDays = FindMainPhaseDays(year, month);

        var days = new List<DayInfo>();
        for (var day = 1; day <= DateTime.DaysInMonth(year, month); day++)
        {
            days.Add(BuildDay(year, month, day, mainPhaseDays));
        }

        var eventNames = _repository.GetEventNames();
        var mainPhases = FindMainPhases(year, month)
            .Select(p => new MainPhase(eventNames[p.Index], p.TimeUtc))
            .ToList();

        return new MonthInfo(year, month, days, mainPhases);
    }

   
    private DayInfo BuildDay(int year, int month, int day, Dictionary<int, int> mainPhaseDays)
    {
        var noonUtc = new DateTime(year, month, day, 12, 0, 0, DateTimeKind.Utc) - Offset;
        var position = MoonCalculator.At(noonUtc);
        var sign = _repository.GetSigns()[position.SignIndex];

        string phaseName;
        int descriptionIndex;
        if (mainPhaseDays.TryGetValue(day, out var eventIndex))
        {
           
            phaseName = _repository.GetEventNames()[eventIndex];
            descriptionIndex = eventIndex * 2;
        }
        else
        {
            phaseName = _repository.GetPhaseNames()[position.Octant];
            descriptionIndex = position.Octant;
        }

        return new DayInfo(
            new DateOnly(year, month, day),
            phaseName,
            _repository.GetDescriptions()[descriptionIndex],
            (int)Math.Round(position.Illumination * 100, MidpointRounding.AwayFromZero),
            Math.Round(position.AgeDays, 1),
            sign.Name,
            sign.Symbol,
            position.SignDegree);
    }

   
    private static List<(DateTime TimeUtc, int Index)> FindMainPhases(int year, int month)
    {
        var first = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthStart = first - Offset;
        var monthEnd = first.AddMonths(1) - Offset;

        return MoonCalculator.FindMainPhases(monthStart.AddDays(-1), monthEnd.AddDays(1))
            .Where(p => p.TimeUtc >= monthStart && p.TimeUtc < monthEnd)
            .ToList();
    }

   
    private static Dictionary<int, int> FindMainPhaseDays(int year, int month)
    {
        var result = new Dictionary<int, int>();
        foreach (var phase in FindMainPhases(year, month))
        {
            result[(phase.TimeUtc + Offset).Day] = phase.Index;
        }
        return result;
    }
}