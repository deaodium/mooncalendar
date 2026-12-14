using Luna.Models;

namespace Luna.Repositories;


public interface IMoonRepository
{
    IReadOnlyList<ZodiacSign> GetSigns();
    IReadOnlyList<string> GetPhaseNames();    
    IReadOnlyList<string> GetEventNames();    
    IReadOnlyList<string> GetDescriptions();  
}


public class InMemoryMoonRepository : IMoonRepository
{
    private readonly List<ZodiacSign> _signs = new()
    {
        new ZodiacSign("Овен", "Овне", "♈"),
        new ZodiacSign("Телец", "Тельце", "♉"),
        new ZodiacSign("Близнецы", "Близнецах", "♊"),
        new ZodiacSign("Рак", "Раке", "♋"),
        new ZodiacSign("Лев", "Льве", "♌"),
        new ZodiacSign("Дева", "Деве", "♍"),
        new ZodiacSign("Весы", "Весах", "♎"),
        new ZodiacSign("Скорпион", "Скорпионе", "♏"),
        new ZodiacSign("Стрелец", "Стрельце", "♐"),
        new ZodiacSign("Козерог", "Козероге", "♑"),
        new ZodiacSign("Водолей", "Водолее", "♒"),
        new ZodiacSign("Рыбы", "Рыбах", "♓")
    };

    private readonly string[] _phaseNames =
    {
        "Новолуние",
        "Растущий серп",
        "Первая четверть",
        "Растущая Луна",
        "Полнолуние",
        "Убывающая Луна",
        "Последняя четверть",
        "Убывающий серп"
    };

    private readonly string[] _eventNames =
    {
        "Новолуние",
        "Первая четверть",
        "Полнолуние",
        "Последняя четверть"
    };

    private readonly string[] _descriptions =
    {
        "Традиционно время начинать новое и ставить намерения.",
        "Время набирать силы и делать первые шаги.",
        "Момент решений и активных действий.",
        "Время доводить начатое до результата.",
        "Пик Луны: время итогов и ярких эмоций.",
        "Время делиться сделанным и благодарить.",
        "Время отпускать лишнее и пересматривать планы.",
        "Время отдыха и тихих итогов."
    };

    public IReadOnlyList<ZodiacSign> GetSigns() => _signs;
    public IReadOnlyList<string> GetPhaseNames() => _phaseNames;
    public IReadOnlyList<string> GetEventNames() => _eventNames;
    public IReadOnlyList<string> GetDescriptions() => _descriptions;
}