using System.Text;
using Comp_Inter_Lab8.Models;

namespace Comp_Inter_Lab8.Logic;

public class CircuitTreeTextBuilder
{
    public string Build(CircuitNode? root)
    {
        if (root == null)
            return "(схема отсутствует)";

        var sb = new StringBuilder();
        Append(root, sb, 0);
        return sb.ToString();
    }

    private void Append(CircuitNode node, StringBuilder sb, int level)
    {
        sb.AppendLine($"{new string(' ', level * 4)}{node}");

        foreach (var child in node.Children)
            Append(child, sb, level + 1);
    }
}