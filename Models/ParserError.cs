namespace Comp_Inter_Lab8.Models;

public class ParserError
{
    /// Текст ошибки.
    public string Message { get; set; } = "";
    /// Позиция токена во входной последовательности.
    public int Position { get; set; }
    /// Номер строки (если известно).
    public int Line { get; set; }
    /// Номер столбца (если известно).
    public int Column { get; set; }
    /// Какой токен встретили фактически.
    public string Found { get; set; } = "";
    /// Что ожидалось.
    public string Expected { get; set; } = "";

    public override string ToString()
    {
        string expectedPart = string.IsNullOrWhiteSpace(Expected) ? "" : $" Ожидалось: {Expected}.";
        string foundPart = string.IsNullOrWhiteSpace(Found) ? "" : $" Получено: {Found}.";
        return $"{Message} (строка {Line}, столбец {Column}).{expectedPart}{foundPart}";
    }
}