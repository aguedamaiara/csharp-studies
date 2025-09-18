namespace MiniCaixaEletronico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            decimal saldo = 1500.78m;
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("Bem vindo ao Mini Caixa Eletrônico");
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("Saldo inicial: R$ " + saldo.ToString("C"));//moeda local
                Console.WriteLine("1 - Ver Saldo Detalhado");
                Console.WriteLine("2 - Fazer um Depósito");
                Console.WriteLine("3 - Realizar um Saque");
                Console.WriteLine("4 - Sair");
                Console.Write("Opção: ");
                string opcao = Console.ReadLine();
                if (opcao == "4")
                {
                    continuar = false;
                }
                Console.Clear();
            }
            Console.WriteLine("Encerrando programa. Até mais ...");
        }
    }
}
