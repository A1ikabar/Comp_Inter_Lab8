namespace Comp_Inter_Lab8.Models;

// Описание узла дерева разбора
public class ParseTreeNode
{
    public string Symbol { get; set; } = "";
    public bool IsTerminal { get; set; }
    public bool IsEpsilon { get; set; }
    public List<ParseTreeNode> Children { get; set; } = new();

    public ParseTreeNode() { }

    public ParseTreeNode(string symbol, bool isTerminal = false, bool isEpsilon = false)
    {
        Symbol = symbol;
        IsTerminal = isTerminal;
        IsEpsilon = isEpsilon;
    }

    public override string ToString() => Symbol;
}