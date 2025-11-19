public class Lexer
{
    private string _text;
    private int _pos;
    private int _line = 1;
    private int _col = 1;

    private Dictionary<string, TipoToken> keywords = new()
    {
        {"main", TipoToken.Main},
        {"int", TipoToken.Int},
        {"float", TipoToken.Float},
        {"char", TipoToken.Char},
        {"if", TipoToken.If},
        {"else", TipoToken.Else},
        {"while", TipoToken.While},
        {"do", TipoToken.Do},
        {"for", TipoToken.For},
    };

    public Lexer(string text)
    {
        _text = text;
    }

    private char Current => _pos >= _text.Length ? '\0' : _text[_pos];

    private char Peek(int offset = 1)
    {
        return (_pos + offset < _text.Length) ? _text[_pos + offset] : '\0';
    }

    private void Advance()
    {
        if (Current == '\n')
        {
            _line++;
            _col = 1;
        }
        else
        {
            _col++;
        }
        _pos++;
    }

    private Token Error(string msg)
    {
        return new Token(TipoToken.Error, msg, _line, _col);
    }

    public Token NextToken()
    {
        while (char.IsWhiteSpace(Current))
            Advance();

        int startCol = _col;

        if (Current == '\0')
            return new Token(TipoToken.EOF, "", _line, startCol);

        if (char.IsLetter(Current) || Current == '_')
        {
            string lex = "";
            while (char.IsLetterOrDigit(Current) || Current == '_')
            {
                lex += Current;
                Advance();
            }

            if (keywords.ContainsKey(lex))
                return new Token(keywords[lex], lex, _line, startCol);

            return new Token(TipoToken.Identifier, lex, _line, startCol);
        }

        if (char.IsDigit(Current) && char.IsLetter(Peek()))
        {
            string lex = "";
            while (char.IsLetterOrDigit(Current))
            {
                lex += Current;
                Advance();
            }
            return Error($"Identificador não pode começar com número: {lex}");
        }

        if (char.IsDigit(Current))
        {
            string num = "";
            bool hasDot = false;
            int dotCount = 0;

            while (char.IsDigit(Current) || Current == '.')
            {
                if (Current == '.')
                {
                    dotCount++;
                    if (dotCount > 1)
                    {
                        num += Current;
                        Advance();
                        return Error($"Número malformado: {num}");
                    }
                    hasDot = true;
                }

                num += Current;
                Advance();
            }

            if (hasDot && num.EndsWith("."))
                return Error($"Float inválido: {num}");

            return hasDot
                ? new Token(TipoToken.FloatConst, num, _line, startCol)
                : new Token(TipoToken.IntegerConst, num, _line, startCol);
        }

        if (Current == '\'')
        {
            Advance();

            if (Current == '\'')
            {
                Advance();
                return Error("Constante de char vazia ('')");
            }

            if (Current == '\0' || Current == '\n')
                return Error("Constante de char não terminada");

            char inside = Current;
            Advance();

            if (Current != '\'')
                return Error("Constante de char com mais de um caractere");

            Advance();
            return new Token(TipoToken.CharConst, inside.ToString(), _line, startCol);
        }

        if (Current == '/')
        {
            Advance();

            if (Current == '/')
            {
                while (Current != '\n' && Current != '\0')
                    Advance();
                return new Token(TipoToken.LineComment, "//", _line, startCol);
            }

            if (Current == '*')
            {
                Advance();
                int level = 1;

                while (Current != '\0')
                {
                    if (Current == '/' && Peek() == '*')
                    {
                        return Error("Comentários aninhados não são permitidos");
                    }

                    if (Current == '*' && Peek() == '/')
                    {
                        Advance();
                        Advance();
                        level--;
                        break;
                    }

                    Advance();
                }

                if (level != 0)
                    return Error("Comentário de bloco não terminado");

                return new Token(TipoToken.BlockComment, "/*...*/", _line, startCol);
            }

            return new Token(TipoToken.Divide, "/", _line, startCol);
        }

        string two = $"{Current}{Peek()}";
        if (two == "<=" || two == ">=" || two == "==" || two == "!=")
        {
            Advance();
            Advance();
            return two switch
            {
                "<=" => new Token(TipoToken.MenorIgual, two, _line, startCol),
                ">=" => new Token(TipoToken.MaiorIgual, two, _line, startCol),
                "==" => new Token(TipoToken.Igual, two, _line, startCol),
                "!=" => new Token(TipoToken.NaoIgual, two, _line, startCol),
                _ => Error($"Operador inválido: {two}")
            };
        }

        char c = Current;
        Advance();

        return c switch
        {
            '+' => new Token(TipoToken.Mais, "+", _line, startCol),
            '-' => new Token(TipoToken.Menos, "-", _line, startCol),
            '*' => new Token(TipoToken.Mutiplica, "*", _line, startCol),
            '<' => new Token(TipoToken.Menor, "<", _line, startCol),
            '>' => new Token(TipoToken.Maior, ">", _line, startCol),
            '(' => new Token(TipoToken.LParen, "(", _line, startCol),
            ')' => new Token(TipoToken.RParen, ")", _line, startCol),
            '{' => new Token(TipoToken.LBrace, "{", _line, startCol),
            '}' => new Token(TipoToken.RBrace, "}", _line, startCol),
            ';' => new Token(TipoToken.Semicolon, ";", _line, startCol),
            ',' => new Token(TipoToken.Comma, ",", _line, startCol),

            _ => Error($"Caractere inválido: '{c}'")
        };
    }
}