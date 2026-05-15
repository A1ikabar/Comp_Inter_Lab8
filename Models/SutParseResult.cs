namespace Comp_Inter_Lab8.Models;

public class SutParseResult
{
    public bool Success { get; set; }

    public ParseTreeNode? ParseTreeRoot { get; set; }

    public SyntaxNode? SyntaxTreeRoot { get; set; }

    public List<SutStep> Steps { get; set; } = new();

    public List<ParserError> Errors { get; set; } = new();

    public List<string> AppliedRules { get; set; } = new();
}