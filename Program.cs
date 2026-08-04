using FBrestore.Entities;
using FBrestore.Services;

namespace FBrestore
{
    class Program
    {
        static void Main()
        {
            Console.Clear();
            Console.Title = "FBRestore";

            EnvironmentServices env = new EnvironmentServices();
            env.EnsureCreated();

            Console.WriteLine("====================================");
            Console.WriteLine("            FBRestore");
            Console.WriteLine("====================================");
            Console.WriteLine();

            Console.Write("Versão do Firebird (25, 30 ou 50): ");
            string? versao = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(versao))
            {
                Console.WriteLine("Versão inválida.");
                return;
            }

            try
            {
                BancoPath banco = new BancoPath(versao);

                Console.WriteLine();
                Console.WriteLine(banco);
                Console.WriteLine();

                RestoreService service = new RestoreService(banco);

                Console.WriteLine("Escolha uma opção:");
                Console.WriteLine("[1] Manutenção rápida");
                Console.WriteLine("[2] Manutenção completa");
                Console.Write("Opção: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        service.QuickMaintenance();
                        break;

                    case "2":
                        service.FullMaintenance();
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erro: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
