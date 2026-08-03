using FBrestore.Services;

namespace FBrestore.Entities
{
    public class BancoPath
    {
        public float BancoVersao {get; set;}
        public string? bancoPath { get; set; }
        public string FB_BIN {get; set;}
        public const string DB_USER = "SYSDBA";
        public const string DB_PASSW = "masterkey";
        public string Log {get; set;}
        public EnvironmentServices env = new EnvironmentServices();

        public BancoPath(float bancoVersao)
        {
            BancoVersao = bancoVersao;
            bancoPath = env.ApplicationCorruptedDBFolder;
        
            if(BancoVersao == 25 || BancoVersao == 2.5)
            {
                FB_BIN = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Firebird\\Firebird_2_5\\bin");
                //ChegueiAteAqui();
                
            }
            if(BancoVersao == 30 || BancoVersao == 3.0)
            {
                FB_BIN = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Firebird\\Firebird_3_0");
                //ChegueiAteAqui();
            }
            if(BancoVersao == 50 || BancoVersao == 5.0)
            {
                FB_BIN = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Firebird\\Firebird_5_0");
                //ChegueiAteAqui();
            }
        }

        public void ChegueiAteAqui()
        {
            string gbak = Path.Combine(FB_BIN, "gbak.exe");
            if (File.Exists(gbak))
            {
                System.Console.WriteLine("Cheguei aqui");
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
            return $"|| Versão: {BancoVersao} || Path: {bancoPath} || FB_BIN: {FB_BIN} || DB_USER: {DB_USER} || DB_PASSW: {DB_PASSW}||";
        }
    }
}