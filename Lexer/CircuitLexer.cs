using Comp_Inter_Lab8.Models;

namespace Comp_Inter_Lab8.Lexer;

public class CircuitLexer
{
    private string _text = "";
    private int _position;

    public List<CircuitToken> Tokenize(string text)
    {
        _text = text ?? "";
        _position = 0;

        var tokens = new List<CircuitToken>();

        while (_position < _text.Length)
        {
            char c = _text[_position];

            if (char.IsWhiteSpace(c))
            {
                _position++;
                continue;
            }

            if (c == '{')
            {
                tokens.Add(MakeToken(CircuitTokenKind.LeftBrace, "{"));
                _position++;
                continue;
            }

            if (c == '}')
            {
                tokens.Add(MakeToken(CircuitTokenKind.RightBrace, "}"));
                _position++;
                continue;
            }

            if (c == ';')
            {
                tokens.Add(MakeToken(CircuitTokenKind.Semicolon, ";"));
                _position++;
                continue;
            }

            if (char.IsLetter(c))
            {
                tokens.Add(ReadWord());
                continue;
            }

            tokens.Add(MakeToken(CircuitTokenKind.Unknown, c.ToString()));
            _position++;
        }

        tokens.Add(new CircuitToken
        {
            Kind = CircuitTokenKind.EOF,
            Lexeme = "EOF",
            Position = _position
        });

        return tokens;
    }

    private CircuitToken ReadWord()
    {
        int start = _position;

        while (_position < _text.Length &&
               (char.IsLetterOrDigit(_text[_position]) || _text[_position] == '_'))
        {
            _position++;
        }

        string word = _text.Substring(start, _position - start);

        var kind = word switch
        {
            "circuit" => CircuitTokenKind.Circuit,
            "series" => CircuitTokenKind.Series,
            "parallel" => CircuitTokenKind.Parallel,
            "source" => CircuitTokenKind.Source,
            "resistor" => CircuitTokenKind.Resistor,
            "capacitor" => CircuitTokenKind.Capacitor,
            "inductor" => CircuitTokenKind.Inductor,
            _ => CircuitTokenKind.Identifier
        };

        return new CircuitToken
        {
            Kind = kind,
            Lexeme = word,
            Position = start
        };
    }

    private CircuitToken MakeToken(CircuitTokenKind kind, string lexeme)
    {
        return new CircuitToken
        {
            Kind = kind,
            Lexeme = lexeme,
            Position = _position
        };
    }
}