namespace exercicio15;

internal class Program
{
    static void Main(string[] args)
    {
        double preco = 45.00;
        double promocao = 50.00;


        Console.WriteLine($"Verificando produto 1 (R$45.00 com maximo  R$50.00 ");
        Console.WriteLine(verificarPrecoPromocional(preco, promocao) ? "Esta na promoção" : "Não esta na promoção");

        preco = 55.00;
        Console.WriteLine($"Verificando produto 1 (R$55.00 com maximo  R$50.00 ");
        Console.WriteLine(verificarPrecoPromocional(preco, promocao) ? "Esta na promoção" : "Não esta na promoção");
    }

    public static bool verificarPrecoPromocional(double preco, double promo)
    {
        if (preco <= promo)
        {
            return true;
        }
        else
            return false;
    }
}
