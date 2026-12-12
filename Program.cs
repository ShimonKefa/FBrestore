using FBrestore.Entities;
using FBrestore.Services;
using System.Threading;

namespace FBrestore
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                try
            {
            Console.Write("Versão do Firebird (25, 30 ou 50): ");
            string? versao = Console.ReadLine().Trim();
            if(versao is not ("25" or "30" or "50")){
                Console.WriteLine("Versão digitada não confere com os tipos listados");
                continue;
            }
            Console.Clear();
            Console.Title = "FBRestore";
            EnvironmentServices env = new EnvironmentServices();
            env.EnsureCreated();
            Console.WriteLine("====================================");
            Console.WriteLine("            FBRestore");
            Console.WriteLine("====================================");
            Console.WriteLine();
            if (string.IsNullOrWhiteSpace(versao))
            {
                Console.WriteLine("Versão inválida.");
                return;
            }

            while(true)
            {
            try
            {
                BancoPath banco = new BancoPath(versao);

                Console.WriteLine();
                Console.WriteLine(banco);
                Console.WriteLine();

                RestoreService service = new RestoreService(banco);

                Console.WriteLine("Escolha uma opção:");
                Console.WriteLine("[0] voltar");
                Console.WriteLine("[1] Manutenção Simples");
                Console.WriteLine("[2] Manutenção Completa");
                Console.WriteLine("[3] Apenas Validar");
                Console.WriteLine("[4] Pegar versão do FB");
                Console.WriteLine("[5] Verificar ODS");
                Console.WriteLine("[6] Mudar dialeto do banco");
                Console.WriteLine("[9] SAIR") ;
                Console.Write("Opção: ");

                    
                string aux1 = Console.ReadLine().Trim() ?? "0";
                if(!int.TryParse(aux1, out int op) ||op < 0 || op > 9){
                    Console.WriteLine("Operação incorreta");
                    continue;
                }
                bool voltarTela = false;
               
                switch (op)
                {
                    case 0:
                         voltarTela = true;
                         break;                                
                    case 1:
                        service.QuickMaintenance();
                        break;

                    case 2:
                        service.FullMaintenance();
                        break;
                    case 3:
                        service.OnlyValidate();
                        break;
                    case 4:
                        service.CheckFBVs();
                        break;
                    case 5:
                        service.CheckDBods();
                    break;

                    case 6:
                            try
                            {
                                Console.WriteLine("Coloque o dialeto, [1] [3]");
                                string dialeto = Console.ReadLine().Trim();
                                if(!int.TryParse(dialeto, out int dial) || dial is not (1 or 3))
                                {
                                    System.Console.WriteLine("Digite o dialeto correto: [1] ou [3]");
                                    dial = 1;
                                }
                                service.ChangeDialects(dial);
                            }
                            catch(IOException ex)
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
                    case 9:
                        Console.WriteLine("Saindo");
                        Thread.Sleep(TimeSpan.FromSeconds(2));
                        return;
                    break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
                if(voltarTela)
                Console.Clear();
                break;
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
            catch(Exception ex){
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erro: {ex.Message}");
                Console.ResetColor();
            }   
            }
        }
    }
}
