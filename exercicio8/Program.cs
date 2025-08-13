namespace exercicio8;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Classificador de Notas ---");

        double nota = 8.5;
        Console.WriteLine($"Nota do aluno: {nota}");

        if (nota >= 9)
        {
            Console.WriteLine("Conceito: A");
        }
        else if (nota >= 8)
        {
            Console.WriteLine("Conceito: B");
        }
        else if (nota >= 7)
        {
            Console.WriteLine("Conceito: C");
        }
        else if (nota >= 6)
        {
            Console.WriteLine("Conceito: D");
        }
        else if (nota < 6)
        {
            Console.WriteLine("Conceito: F");
        }
        else
        {
            Console.WriteLine("conceito invalido");
        }

    }
}
