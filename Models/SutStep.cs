namespace Comp_Inter_Lab8.Models;

public class SutStep
{
    public int StepNumber { get; set; }

    /// Состояние/этап схемы СУТ
    public string State { get; set; } = "";

    /// Тип действия
    public SutActionType ActionType { get; set; }

    /// Что выполнялось
    public string Action { get; set; } = "";

    /// Текущий нетерминал или терминал
    public string Symbol { get; set; } = "";

    /// Текущий входной токен
    public string CurrentToken { get; set; } = "";

    /// Остаток входной цепочки
    public string RemainingInput { get; set; } = "";

    /// Комментарий
    public string Comment { get; set; } = "";
}