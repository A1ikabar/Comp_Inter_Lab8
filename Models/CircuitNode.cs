namespace Comp_Inter_Lab8.Models;

public class CircuitNode
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public List<CircuitNode> Children { get; set; } = new();

    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(Name)
            ? Type
            : $"{Type} {Name}";
    }
}