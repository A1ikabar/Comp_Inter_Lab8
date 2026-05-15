namespace Comp_Inter_Lab8.Models;

public class CircuitToken
{
    public CircuitTokenKind Kind { get; set; }
    public string Lexeme { get; set; } = "";
    public int Position { get; set; }

    public override string ToString()
    {
        return $"{Kind}: {Lexeme}";
    }
}