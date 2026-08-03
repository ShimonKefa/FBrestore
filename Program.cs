using FBrestore.Entities;
using FBrestore.Services;
namespace FBrestore
{
    class Program
    {
        static void Main()
        {
            EnvironmentServices env = new EnvironmentServices();
            env.EnsureCreated();
            System.Console.WriteLine("Coloque a versão do banco (25, 30, 50)");
            float aux1 = float.Parse(Console.ReadLine() ?? "2.5");
            BancoPath db = new BancoPath(aux1);

            System.Console.WriteLine(db);

        }
    }
}