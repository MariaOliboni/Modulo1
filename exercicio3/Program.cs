namespace exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nomeProfissional = "João Progamador";
            string emailContato = "joao.prog@gmail.com";
            int anoDeNascimento = 2007;
            int idade = DateTime.Now.Year - anoDeNascimento;
            bool estaDisponivel = true;

            Console.WriteLine("--- Cartão de Visitas Digital ---");
            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Status: {(estaDisponivel ? "está disponível" : "não está disponível")}");
            Console.WriteLine();


            estaDisponivel = false;

            Console.WriteLine("--- Status Atualizado ---");
            Console.WriteLine($"Nome: {nomeProfissional}");
            Console.WriteLine($"Email: {emailContato}");
            Console.WriteLine($"Idade: {idade}");
            Console.WriteLine($"Status: {(estaDisponivel ? "está disponível" : "não está disponível")}");
        }
    }
}
