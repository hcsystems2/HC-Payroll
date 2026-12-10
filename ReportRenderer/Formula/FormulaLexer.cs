using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ReportRenderer.Formula;

public enum TokenType
{
    Number, String, Field, SharedVar, Identifier, Keyword,
    Plus, Minus, Star, Slash, Amp,
    Eq, Ne, Lt, Le, Gt, Ge,
    Assign, LParen, RParen, Comma, Semicolon,
    Eof
}

public class Token
{
    public TokenType Type;
    public string Text;
    public double NumberValue;

    public Token(TokenType type, string text, double numberValue = 0)
    {
        Type = type;
        Text = text;
        NumberValue = numberValue;
    }
}

public class FormulaLexer
{
    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "if", "then", "else", "and", "or", "not", "numbervar", "stringvar", "currencyvar",
        "shared", "whileprintingrecords", "true", "false"
    };

    private readonly string _src;
    private int _pos;

    public FormulaLexer(string src)
    {
        _src = src ?? "";
        _pos = 0;
    }

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();
        while (true)
        {
            SkipWhitespaceAndComments();
            if (_pos >= _src.Length)
            {
                tokens.Add(new Token(TokenType.Eof, ""));
                break;
            }

            char c = _src[_pos];

            if (c == '{')
            {
                tokens.Add(ReadBraced());
                continue;
            }
            if (c == '\'')
            {
                tokens.Add(ReadString());
                continue;
            }
            if (char.IsDigit(c))
            {
                tokens.Add(ReadNumber());
                continue;
            }
            if (char.IsLetter(c) || c == '_')
            {
                tokens.Add(ReadWord());
                continue;
            }

            switch (c)
            {
                case '+': _pos++; tokens.Add(new Token(TokenType.Plus, "+")); continue;
                case '-': _pos++; tokens.Add(new Token(TokenType.Minus, "-")); continue;
                case '*': _pos++; tokens.Add(new Token(TokenType.Star, "*")); continue;
                case '/': _pos++; tokens.Add(new Token(TokenType.Slash, "/")); continue;
                case '&': _pos++; tokens.Add(new Token(TokenType.Amp, "&")); continue;
                case '(': _pos++; tokens.Add(new Token(TokenType.LParen, "(")); continue;
                case ')': _pos++; tokens.Add(new Token(TokenType.RParen, ")")); continue;
                case ',': _pos++; tokens.Add(new Token(TokenType.Comma, ",")); continue;
                case ';': _pos++; tokens.Add(new Token(TokenType.Semicolon, ";")); continue;
                case '=': _pos++; tokens.Add(new Token(TokenType.Eq, "=")); continue;
                case '<':
                    _pos++;
                    if (Peek() == '=') { _pos++; tokens.Add(new Token(TokenType.Le, "<=")); }
                    else if (Peek() == '>') { _pos++; tokens.Add(new Token(TokenType.Ne, "<>")); }
                    else tokens.Add(new Token(TokenType.Lt, "<"));
                    continue;
                case '>':
                    _pos++;
                    if (Peek() == '=') { _pos++; tokens.Add(new Token(TokenType.Ge, ">=")); }
                    else tokens.Add(new Token(TokenType.Gt, ">"));
                    continue;
                case ':':
                    _pos++;
                    if (Peek() == '=') { _pos++; tokens.Add(new Token(TokenType.Assign, ":=")); }
                    continue;
                default:
                    _pos++;
                    continue;
            }
        }
        return tokens;
    }

    private char Peek() => _pos < _src.Length ? _src[_pos] : '\0';

    private void SkipWhitespaceAndComments()
    {
        while (_pos < _src.Length)
        {
            char c = _src[_pos];
            if (char.IsWhiteSpace(c)) { _pos++; continue; }
            if (c == '/' && _pos + 1 < _src.Length && _src[_pos + 1] == '/')
            {
                while (_pos < _src.Length && _src[_pos] != '\n') _pos++;
                continue;
            }
            break;
        }
    }

    private Token ReadBraced()
    {
        int start = _pos;
        _pos++; // skip {
        while (_pos < _src.Length && _src[_pos] != '}') _pos++;
        if (_pos < _src.Length) _pos++; // skip }
        string text = _src.Substring(start, _pos - start);
        return new Token(text.StartsWith("{@") || text.StartsWith("{#") ? TokenType.SharedVar : TokenType.Field, text);
    }

    private Token ReadString()
    {
        _pos++; // skip opening '
        var sb = new StringBuilder();
        while (_pos < _src.Length && _src[_pos] != '\'')
        {
            sb.Append(_src[_pos]);
            _pos++;
        }
        if (_pos < _src.Length) _pos++; // skip closing '
        return new Token(TokenType.String, sb.ToString());
    }

    private Token ReadNumber()
    {
        int start = _pos;
        while (_pos < _src.Length && (char.IsDigit(_src[_pos]) || _src[_pos] == '.')) _pos++;
        string text = _src.Substring(start, _pos - start);
        return new Token(TokenType.Number, text, double.Parse(text, CultureInfo.InvariantCulture));
    }

    private Token ReadWord()
    {
        int start = _pos;
        while (_pos < _src.Length && (char.IsLetterOrDigit(_src[_pos]) || _src[_pos] == '_')) _pos++;
        string text = _src.Substring(start, _pos - start);
        return new Token(Keywords.Contains(text) ? TokenType.Keyword : TokenType.Identifier, text);
    }
}
