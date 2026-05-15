using System.Linq;
using Comp_Inter_Lab8.Models;

namespace Comp_Inter_Lab8.Logic;

public class CircuitSutParser
{
    private readonly List<SutStep> _steps = new();

    private List<CircuitToken> _tokens = new();
    private int _position;
    private int _stepNumber;

    public List<SutStep> Steps => _steps;

    public CircuitNode? CircuitRoot { get; private set; }

    public bool HasErrors { get; private set; }

    public bool Parse(List<CircuitToken> tokens)
    {
        _steps.Clear();
        CircuitRoot = null;
        HasErrors = false;

        _tokens = tokens ?? new List<CircuitToken>();
        _position = 0;
        _stepNumber = 1;

        if (_tokens.Count == 0)
        {
            HasErrors = true;
            AddError("Входная цепочка пуста.", "circuit");
            return false;
        }

        AddStep("q0", SutActionType.Start, "Начало работы схемы СУТ", "Circuit");

        CircuitRoot = ParseCircuit();

        if (CircuitRoot == null)
            return false;

        if (Current.Kind == CircuitTokenKind.EOF)
        {
            AddStep("qf", SutActionType.Accept, "Описание схемы успешно разобрано", "$");
            return !HasErrors;
        }

        AddError("После завершения разбора обнаружены лишние символы.", "EOF");
        return false;
    }

    private CircuitNode? ParseCircuit()
    {
        AddStep("qCircuit", SutActionType.EnterNonTerminal, "Вход в нетерминал Circuit", "Circuit");

        if (!Match(CircuitTokenKind.Circuit, "circuit"))
            return null;

        if (!Match(CircuitTokenKind.LeftBrace, "{"))
            return null;

        var root = new CircuitNode
        {
            Type = "Circuit"
        };

        AddStep("qCircuit", SutActionType.BuildNode, "Создан корневой узел электрической схемы", "Circuit");

        while (Current.Kind != CircuitTokenKind.RightBrace &&
               Current.Kind != CircuitTokenKind.EOF)
        {
            var connection = ParseConnection();

            if (connection == null)
                return null;

            root.Children.Add(connection);
        }

        if (!Match(CircuitTokenKind.RightBrace, "}"))
            return null;

        AddStep("qCircuit", SutActionType.ExitNonTerminal, "Выход из нетерминала Circuit", "Circuit");

        return root;
    }

    private CircuitNode? ParseConnection()
    {
        AddStep("qConnection", SutActionType.EnterNonTerminal, "Вход в нетерминал Connection", "Connection");

        CircuitNode? node;

        if (Current.Kind == CircuitTokenKind.Series)
        {
            node = ParseSeries();
        }
        else if (Current.Kind == CircuitTokenKind.Parallel)
        {
            node = ParseParallel();
        }
        else
        {
            node = ParseElement();
        }

        if (node != null)
            AddStep("qConnection", SutActionType.ExitNonTerminal, "Выход из нетерминала Connection", "Connection");

        return node;
    }

    private CircuitNode? ParseSeries()
    {
        AddStep("qSeries", SutActionType.EnterNonTerminal, "Разбор последовательного соединения", "Series");

        if (!Match(CircuitTokenKind.Series, "series"))
            return null;

        if (!Match(CircuitTokenKind.LeftBrace, "{"))
            return null;

        var node = new CircuitNode
        {
            Type = "Series"
        };

        AddStep("qSeries", SutActionType.BuildNode, "Создан узел последовательного соединения", "Series");

        while (Current.Kind != CircuitTokenKind.RightBrace &&
               Current.Kind != CircuitTokenKind.EOF)
        {
            var child = ParseConnection();

            if (child == null)
                return null;

            node.Children.Add(child);
        }

        if (!Match(CircuitTokenKind.RightBrace, "}"))
            return null;

        AddStep("qSeries", SutActionType.ExitNonTerminal, "Выход из последовательного соединения", "Series");

        return node;
    }

    private CircuitNode? ParseParallel()
    {
        AddStep("qParallel", SutActionType.EnterNonTerminal, "Разбор параллельного соединения", "Parallel");

        if (!Match(CircuitTokenKind.Parallel, "parallel"))
            return null;

        if (!Match(CircuitTokenKind.LeftBrace, "{"))
            return null;

        var node = new CircuitNode
        {
            Type = "Parallel"
        };

        AddStep("qParallel", SutActionType.BuildNode, "Создан узел параллельного соединения", "Parallel");

        while (Current.Kind != CircuitTokenKind.RightBrace &&
               Current.Kind != CircuitTokenKind.EOF)
        {
            var child = ParseConnection();

            if (child == null)
                return null;

            node.Children.Add(child);
        }

        if (!Match(CircuitTokenKind.RightBrace, "}"))
            return null;

        AddStep("qParallel", SutActionType.ExitNonTerminal, "Выход из параллельного соединения", "Parallel");

        return node;
    }

    private CircuitNode? ParseElement()
    {
        AddStep("qElement", SutActionType.EnterNonTerminal, "Разбор элемента электрической схемы", "Element");

        string type;

        switch (Current.Kind)
        {
            case CircuitTokenKind.Source:
                type = "Source";
                break;

            case CircuitTokenKind.Resistor:
                type = "Resistor";
                break;

            case CircuitTokenKind.Capacitor:
                type = "Capacitor";
                break;

            case CircuitTokenKind.Inductor:
                type = "Inductor";
                break;

            default:
                AddError("Ожидался элемент схемы: source, resistor, capacitor или inductor.", "Element");
                return null;
        }

        AddStep("qElement", SutActionType.MatchTerminal, $"Найден элемент схемы {Current.Lexeme}", Current.Lexeme);
        Advance();

        if (Current.Kind != CircuitTokenKind.Identifier)
        {
            AddError("Ожидался идентификатор элемента.", "Identifier");
            return null;
        }

        string name = Current.Lexeme;

        AddStep("qElement", SutActionType.MatchTerminal, $"Найден идентификатор элемента {name}", "Identifier");
        Advance();

        if (!Match(CircuitTokenKind.Semicolon, ";"))
            return null;

        var node = new CircuitNode
        {
            Type = type,
            Name = name
        };

        AddStep("qElement", SutActionType.BuildNode, $"Создан узел элемента {type} {name}", "Element");
        AddStep("qElement", SutActionType.ExitNonTerminal, "Выход из нетерминала Element", "Element");

        return node;
    }

    private bool Match(CircuitTokenKind expectedKind, string expectedSymbol)
    {
        if (Current.Kind == expectedKind)
        {
            AddStep(
                GetStateByToken(expectedKind),
                SutActionType.MatchTerminal,
                $"Совпадение с терминалом {expectedSymbol}",
                expectedSymbol);

            Advance();
            return true;
        }

        AddError($"Ожидался символ {expectedSymbol}, но найдено {Current.Lexeme}.", expectedSymbol);
        return false;
    }

    private void AddStep(string state, SutActionType actionType, string action, string symbol)
    {
        _steps.Add(new SutStep
        {
            StepNumber = _stepNumber++,
            State = state,
            ActionType = actionType,
            Action = action,
            Symbol = symbol,
            CurrentToken = CurrentLexeme(),
            RemainingInput = RemainingInput(),
            Comment = ""
        });
    }

    private void AddError(string message, string expected)
    {
        HasErrors = true;

        _steps.Add(new SutStep
        {
            StepNumber = _stepNumber++,
            State = "qe",
            ActionType = SutActionType.Error,
            Action = "Ошибка",
            Symbol = expected,
            CurrentToken = CurrentLexeme(),
            RemainingInput = RemainingInput(),
            Comment = message
        });
    }

    private CircuitToken Current
    {
        get
        {
            if (_tokens.Count == 0)
            {
                return new CircuitToken
                {
                    Kind = CircuitTokenKind.EOF,
                    Lexeme = "EOF",
                    Position = 0
                };
            }

            if (_position >= 0 && _position < _tokens.Count)
                return _tokens[_position];

            return _tokens.Last();
        }
    }

    private string CurrentLexeme()
    {
        if (_tokens.Count == 0)
            return "EOF";

        if (_position >= 0 && _position < _tokens.Count)
            return _tokens[_position].Lexeme;

        return "EOF";
    }

    private string RemainingInput()
    {
        if (_tokens.Count == 0 || _position >= _tokens.Count)
            return "";

        return string.Join(" ", _tokens
            .Skip(_position)
            .Select(t => t.Lexeme));
    }

    private void Advance()
    {
        if (_position < _tokens.Count - 1)
            _position++;
    }

    private static string GetStateByToken(CircuitTokenKind kind)
    {
        return kind switch
        {
            CircuitTokenKind.Circuit => "qCircuit",
            CircuitTokenKind.Series => "qSeries",
            CircuitTokenKind.Parallel => "qParallel",
            CircuitTokenKind.Source => "qElement",
            CircuitTokenKind.Resistor => "qElement",
            CircuitTokenKind.Capacitor => "qElement",
            CircuitTokenKind.Inductor => "qElement",
            CircuitTokenKind.Identifier => "qElement",
            CircuitTokenKind.LeftBrace => "qBlock",
            CircuitTokenKind.RightBrace => "qBlock",
            CircuitTokenKind.Semicolon => "qElement",
            CircuitTokenKind.EOF => "qf",
            _ => "qe"
        };
    }
}