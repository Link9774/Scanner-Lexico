public enum TipoToken
{
    Main, Int, Float, Char, If, Else, While, Do, For,
    
    Identifier,

    IntegerConst, FloatConst, CharConst,

    Mais, Menos, Mutiplica, Divide,

    Menor, MenorIgual, Maior, MaiorIgual, Igual, NaoIgual,

    LParen, RParen, LBrace, RBrace, Semicolon, Comma,

    LineComment, BlockComment,

    EOF,

    Error
}