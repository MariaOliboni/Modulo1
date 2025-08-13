namespace exercicio7;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Verificador de Senha Simples --- ");

        string senhaCorreta = "aulaCsharp";
        string senhaDigitada = "errada";

        Console.WriteLine($"Senha digitada: {senhaDigitada}");

        if (senhaCorreta == senhaDigitada)
        {
            Console.WriteLine("Senha correta! Acesso liberado");
        }
        else
        {
            Console.WriteLine("Senha incorreta! Acesso negado");
        }
    }
}
