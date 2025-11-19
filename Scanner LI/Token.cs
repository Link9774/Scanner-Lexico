public class Token
{
    public TipoToken Tipo { get; } 
    public string Lexeme { get; }
    public int Line { get; }
    public int Column { get; }

    public Token(TipoToken tipo, string lexeme, int line, int column)
    {
        Tipo = tipo;
        Lexeme = lexeme;
        Line = line;
        Column = column;
    }

    public override string ToString()
    {
        return $"{Tipo} ('{Lexeme}') [Linha {Line}, Coluna {Column}]";
    }
}