using FBrestore.Services;
using System.IO;
namespace FBrestore.Entities
{
    public class BancoPath
    {
        public string BancoVersao {get; set;}
        public string? bancoPath { get; set; }
        public string FB_BIN {get; set;}
        public const string DB_USER = "SYSDBA";
        public const string DB_PASSW = "masterkey";
        public string Log {get; set;}




        public EnvironmentServices env = new EnvironmentServices();

        public BancoPath(string bancoVersao)
        {
            BancoVersao = bancoVersao;
            bancoPath = env.ApplicationCorruptedDBFile;

            switch (bancoVersao)
            {
                case "25":
                FB_BIN = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Firebird\\Firebird_2_5\\bin");
                ChegueiAteAqui();
                break;

                case "30":
                FB_BIN = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Firebird\\Firebird_3_0");
                ChegueiAteAqui();
                break;

                case "50":
                FB_BIN = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Firebird\\Firebird_5_0");
                ChegueiAteAqui();
                break;

                default:
                throw new ArgumentException("Versão do Firebird não suportada.");

            }
            
            Log = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "FBrestore",
            "log_manutencao.txt");
        }

        public void ChegueiAteAqui()
        {
            string gbak = Path.Combine(FB_BIN, "gbak.exe");
            if (File.Exists(gbak))
            {
                System.Console.WriteLine("ok");
                System.Console.WriteLine();
            }
            else
            {
                System.Console.WriteLine("Caminho não encontrado");
                System.Console.WriteLine();
            }
        }

        public override string ToString()
        {
            return $@"
|| Versão: {BancoVersao} 
|| Path: {bancoPath} 
|| FB_BIN: {FB_BIN} 
|| DB_USER: {DB_USER} 
|| DB_PASSW: {DB_PASSW}";
        }
    }
} 