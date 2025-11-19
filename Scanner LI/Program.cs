class Program
{
    
static void Main(string[] args)
{
    if (args.Length == 0)
    {
        Console.WriteLine("Uso: dotnet run <arquivo>");
        return;
    }

    string caminho = args[0];
    string codigo = File.ReadAllText(caminho);

    Lexer lexer = new Lexer(codigo);

    Token t;

    do
    {
        t = lexer.NextToken();
        Console.WriteLine(t);

    } while (t.Tipo != TipoToken.EOF);
}
}