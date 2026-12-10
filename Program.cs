using FBrestore.Entities;
using FBrestore.Services;
using System.Threading;

namespace FBrestore
{
    class Program
    {
        static void Main()
        {
            while(true)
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
                Console.WriteLine("[0] Sair");
                Console.WriteLine("[1] Manutenção Simples");
                Console.WriteLine("[2] Manutenção Completa");
                Console.WriteLine("[3] Apenas Validar");
                Console.WriteLine("[4] Pegar versão do FB");
                Console.WriteLine("[5] Verificar ODS");
                Console.WriteLine("[6] Mudar dialeto do banco");
                Console.Write("Opção: ");

                    try
                    {
                         string aux1 = Console.ReadLine().Trim() ?? "0";
                    } 
                    catch(Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        System.Console.WriteLine($"Erro: {ex.Message}");
                         Console.ResetColor();
                    } 
               
                switch (aux1)
                {
                    case "0":
                        Console.WriteLine("Saindo");
                        Thread.Sleep(TimeSpan.FromSeconds(2));
                        return;
                    
                    case "1":
                        service.QuickMaintenance();
                        break;

                    case "2":
                        service.FullMaintenance();
                        break;
                    case "3":
                        service.OnlyValidate();
                        break;
                    case "4":
                        service.CheckFBVs();
                        break;
                    case "5":
                        service.CheckDBods();
                    break;

                    case "6":
                            try
                            {
                                Console.WriteLine("Coloque o dialeto");
                                string dialeto = Console.ReadLine();
                                service.ChangeDialects(dialeto);
                            }
                            catch(InputException ex)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                System.Console.WriteLine($"Erro: {ex.Message}");
                                Console.ResetColor();
                            }
                            catch(Exception ex)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                System.Console.WriteLine($"Erro: {ex.Message}");
                                Console.ResetColor();
                            }
                            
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
}
