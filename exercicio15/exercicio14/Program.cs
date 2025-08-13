namespace exercio14;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"A media é: {CalcularMedia(7.5, 8.0, 6.0):F2}");

    }
    public static double CalcularMedia(double n1, double n2, double n3)
    {
        double resultado = (n1 + n2 + n3) / 3;
        return resultado;
    }

}
