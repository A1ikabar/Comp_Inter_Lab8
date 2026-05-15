namespace Comp_Inter_Lab8.Models;

public class SutState
{
    public string Name { get; set; } = "";

    public string Description { get; set; } = "";

    public override string ToString() => $"{Name}: {Description}";
}