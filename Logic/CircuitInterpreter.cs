using System.Text;
using Comp_Inter_Lab8.Models;

namespace Comp_Inter_Lab8.Logic;

public class CircuitInterpreter
{
    public string Interpret(CircuitNode? root)
    {
        if (root == null)
            return "Схема не построена.";

        var sb = new StringBuilder();

        sb.AppendLine("Последовательность действий интерпретатора:");
        InterpretNode(root, sb, 0);

        return sb.ToString();
    }

    private void InterpretNode(CircuitNode node, StringBuilder sb, int level)
    {
        string indent = new string(' ', level * 4);

        switch (node.Type)
        {
            case "Circuit":
                sb.AppendLine($"{indent}Начало построения электрической схемы");
                break;

            case "Series":
                sb.AppendLine($"{indent}Создать последовательное соединение");
                break;

            case "Parallel":
                sb.AppendLine($"{indent}Создать параллельное соединение");
                break;

            case "Source":
                sb.AppendLine($"{indent}Добавить источник тока/напряжения: {node.Name}");
                break;

            case "Resistor":
                sb.AppendLine($"{indent}Добавить резистор: {node.Name}");
                break;

            case "Capacitor":
                sb.AppendLine($"{indent}Добавить конденсатор: {node.Name}");
                break;

            case "Inductor":
                sb.AppendLine($"{indent}Добавить индуктивность: {node.Name}");
                break;
        }

        foreach (var child in node.Children)
            InterpretNode(child, sb, level + 1);
    }
}
