namespace exercicio6;
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Média de Aprovação ---");

        double nota1 = 7.5;
        double nota2 = 8.0;
        double nota3 = 6.5;
        double media = (nota1 + nota2 + nota3) / 3;
        int frequencia = 75;

        Console.WriteLine();
        Console.WriteLine($"Nota 1: {nota1}");
        Console.WriteLine($"Nota 2: {nota2:F1}");
        Console.WriteLine($"Nota 3: {nota3}");
        Console.WriteLine($"Frequência: {frequencia}%");

        Console.WriteLine();
        Console.WriteLine($"Média do Aluno: {media:F1}");
        Console.WriteLine($"Aluno Aprovado? {media >= 7 && frequencia >= 75}");
    }
}
