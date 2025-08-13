
namespace exercicio5;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- O Desafio da Idade ---");

        int idadeParticipante = 17;
        bool temAutorizacaoPais = true;
        bool jaJogouAntes = false;

        Console.WriteLine($"Idade: {idadeParticipante}");
        Console.WriteLine($"Tem Autorização dos Pais: {temAutorizacaoPais}");
        Console.WriteLine($"Já Jogou Antes? {jaJogouAntes}");

        Console.WriteLine();
        Console.WriteLine($"Maior ou Igual a 16 Anos? {idadeParticipante >= 16} ");
        Console.WriteLine($"Exatamente 17 Anos? {idadeParticipante == 17} ");

        Console.WriteLine();
        Console.WriteLine($"Pode Jogar 1 (idade >= 16 E autorização)? {idadeParticipante >= 16 && temAutorizacaoPais}");
        Console.WriteLine($"Pode jogar 2: O participante é maior ou igual a 16 OU já jogou antes? {idadeParticipante >= 16 || temAutorizacaoPais}");
        Console.WriteLine($"Não pode jogar: O participante NÃO tem autorização dos pais? {!temAutorizacaoPais}");
    }
}
