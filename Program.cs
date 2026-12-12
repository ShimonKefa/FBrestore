using FBrestore.Entities;
using FBrestore.Services;
using FBrestore.Menu;
using System.Threading;

namespace FBrestore
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            MenuFb menu = new MenuFb();

            while (true)
            {
                try
                {
                    Console.Clear();
                    string[] painelVersoes =
                    {
                        "====================================",
                        "            FBRestore",
                        "====================================",
                        "",
                        "Versões do Firebird",
                        "[25] Firebird 2.5",
                        "[30] Firebird 3.0",
                        "[50] Firebird 5.0"
                    };

                    int linhaInicial = Console.CursorTop;
                    int colunaPainel = menu.PrintFirebird(painelVersoes);
                    int linhaAbaixoDaFenix = Console.CursorTop;

                    Console.SetCursorPosition(colunaPainel, linhaInicial + painelVersoes.Length);
                    Console.Write("Versão do Firebird (25, 30 ou 50): ");
                    string? versao = Console.ReadLine()?.Trim();

                    Console.SetCursorPosition(0, linhaAbaixoDaFenix);

                    if (versao is null)
                    {
                        return;
                    }

                    if (versao is not ("25" or "30" or "50"))
                    {
                        Console.WriteLine("Versão digitada não confere com os tipos listados");
                        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
                        Console.ReadKey(intercept: true);
                        continue;
                    }

                    Console.Title = "FBRestore";
                    EnvironmentServices env = new EnvironmentServices();
                    env.EnsureCreated();

                    while (true)
                    {
                        try
                        {
                            Console.Clear();

                            BancoPath banco = new BancoPath(versao);
                            RestoreService service = new RestoreService(banco);

                            menu.PrintFirebird(
                                "====================================",
                                "            FBRestore",
                                "====================================",
                                "",
                                $"{banco}",
                                "",
                                "Escolha uma opção:",
                                "[0] voltar",
                                "[1] Manutenção Simples",
                                "[2] Manutenção Completa",
                                "[3] Apenas Validar",
                                "[4] Pegar versão do FB",
                                "[5] Verificar ODS",
                                "[6] Mudar dialeto do banco",
                                "[9] SAIR"
                            );

                            Console.Write("Opção: ");
                            string? aux1 = Console.ReadLine()?.Trim();

                            if (aux1 is null)
                            {
                                return;
                            }

                            if (!int.TryParse(aux1, out int op) || op < 0 || op > 9)
                            {
                                Console.WriteLine("Operação incorreta");
                                Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
                                Console.ReadKey(intercept: true);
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
                                        string? dialeto = Console.ReadLine()?.Trim();

                                        if (!int.TryParse(dialeto, out int dial) || dial is not (1 or 3))
                                        {
                                            Console.WriteLine("Digite o dialeto correto: [1] ou [3]");
                                            dial = 1;
                                        }

                                        service.ChangeDialects(dial);
                                    }
                                    catch (IOException ex)
                                    {
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine($"Erro: {ex.Message}");
                                        Console.ResetColor();
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine($"Erro: {ex.Message}");
                                        Console.ResetColor();
                                    }

                                    break;

                                case 9:
                                    Console.WriteLine("Saindo");
                                    Thread.Sleep(TimeSpan.FromSeconds(2));
                                    return;

                                default:
                                    Console.WriteLine("Opção inválida.");
                                    break;
                            }

                            if (voltarTela)
                            {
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
                        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                        Console.ReadKey(intercept: true);
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Erro: {ex.Message}");
                    Console.ResetColor();

                    Console.WriteLine("Pressione qualquer tecla para voltar à seleção da versão...");
                    Console.ReadKey(intercept: true);
                }
            }
        }
    }
}