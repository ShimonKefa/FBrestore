using System.Diagnostics;
using FBrestore.Entities;

namespace FBrestore.Services
{
    public class RestoreService
    {
        private readonly BancoPath _db;
        private readonly EnvironmentServices env;

        public RestoreService(BancoPath db)
        {
            _db = db;
            env = new EnvironmentServices();
        }

        private void ExecuteFirebirdCommand(string exe, params string[] arguments)
        {
            string exePath = Path.Combine(_db.FB_BIN, exe);
            ProcessStartInfo Info = new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = string.Join(" ", arguments),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };

            using Process process = new Process();
            process.StartInfo = Info;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            if(process.ExitCode != 0)
            {
                Console.WriteLine("Erro na execução.");
            }
            Console.WriteLine(output);

            if (!string.IsNullOrWhiteSpace(error))
                Console.WriteLine(error);
            File.AppendAllText(
                _db.Log,
                @$"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}]\n"
                    + output
                    + Environment.NewLine
                    + error
                    + Environment.NewLine
            );
        }

        //gfix
        public void Validate()
        {
            ExecuteFirebirdCommand(
                "gfix.exe",
                "-v",
                "-full",
                $"\"{_db.bancoPath}\"",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW
            );
        }

        public void Mend()
        {
            ExecuteFirebirdCommand(
                "gfix.exe",
                "-mend",
                "-ignore",
                $"\"{_db.bancoPath}\"",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW
            );
        }

        public void Sweep()
        {
            ExecuteFirebirdCommand(
                "gfix.exe",
                "-sweep",
                $"\"{_db.bancoPath}\"",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW
            );
        }

        //gbak
        public void Backup()
        {
            ExecuteFirebirdCommand(
                "gbak.exe",
                "-b",
                "-v",
                "-user", BancoPath.DB_USER,
                "-password", BancoPath.DB_PASSW,
                $"\"{_db.bancoPath}\"",
                $"\"{env.ApplicationFileBackup}\"");
        }

        public void Restore()
        {
            ExecuteFirebirdCommand(
                "gbak.exe",
                "-c",
                "-v",
                "-user", BancoPath.DB_USER,
                "-password", BancoPath.DB_PASSW,
                $"\"{env.ApplicationFileBackup}\"",
                $"\"{env.ApplicationFileRestored}\"");
        }

        //quick
        public void QuickBackup()
        {
            ExecuteFirebirdCommand(
            "gbak.exe",
            "-backup",
            "-v",
            "-ignore",
            "-garbage",
            "-limbo",
            "-user", BancoPath.DB_USER,
            "-password", BancoPath.DB_PASSW,
            $"\"{_db.bancoPath}\"",
            $"\"{env.ApplicationFileBackup}\"");
        }
        public void QuickRestore()
        {
            ExecuteFirebirdCommand( 
            "gbak.exe", "-create", "-v",
            "-user", BancoPath.DB_USER,
            "-password", BancoPath.DB_PASSW, 
            $"\"{env.ApplicationFileBackup}\"", 
            $"\"{env.ApplicationFileRestored}\""); 
            Console.WriteLine("4. Colocando banco online..."); 
        }


        public void QuickMaintenance()
        {
            Console.WriteLine("1. Validando banco..."); 
            Validate();

            Console.WriteLine("2. Criando backup...");
            QuickBackup();
            

            Console.WriteLine("3. Restaurando banco..."); 
            QuickRestore();
        
            Console.WriteLine(); 
            Console.WriteLine("Manutenção concluída com sucesso.");
        }

        public void FullMaintenance()
        {
            Console.WriteLine("Validando banco...");
            Validate();

            Console.WriteLine("Tentando reparar...");
            Mend();

            Console.WriteLine("Executando sweep...");
            Sweep();

            Console.WriteLine("Criando backup...");
            Backup();

            Console.WriteLine("Restaurando backup...");
            Restore();

            Console.WriteLine("Processo finalizado.");
        }
        
    }
}
