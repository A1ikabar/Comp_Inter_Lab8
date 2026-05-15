namespace Comp_Inter_Lab8.Models;

public class SyntaxNode
{
    /// Тип синтаксического узла.
    /// Например:
    /// Program, Block, Assign, If, While, BinaryOp, Identifier, Number
    public string NodeType { get; set; } = "";
    /// Значение узла, если есть.
    /// Например:
    /// для Identifier -> имя переменной
    /// для Number -> число
    /// для BinaryOp -> знак операции
    public string Value { get; set; } = "";
    /// Дочерние узлы.
    public List<SyntaxNode> Children { get; set; } = new();

    public SyntaxNode() { }

    public SyntaxNode(string nodeType, string value = "")
    {
        NodeType = nodeType;
        Value = value;
    }

    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(Value)
            ? NodeType
            : $"{NodeType}: {Value}";
    }
}