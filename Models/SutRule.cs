namespace Comp_Inter_Lab8.Models;

public class SutRule
{
    public int Number { get; set; }

    /// Левая часть правила
    public string Left { get; set; } = "";

    /// Правая часть правила
    public List<string> Right { get; set; } = new();

    public override string ToString()
    {
        string right = Right.Count == 0 ? "ε" : string.Join(" ", Right);
        return $"{Left} -> {right}";
    }
}