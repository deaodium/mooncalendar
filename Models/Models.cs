namespace Luna.Models;


public record ZodiacSign(string Name, string Locative, string Symbol);


public record DayInfo(
    DateOnly Date,
    string PhaseName,
    string Description,
    int IlluminationPercent,
    double AgeDays,
    string Sign,
    string SignSymbol,
    int SignDegree);


public record MainPhase(string Name, DateTime TimeUtc);


public record MonthInfo(int Year, int Month, List<DayInfo> Days, List<MainPhase> MainPhases);