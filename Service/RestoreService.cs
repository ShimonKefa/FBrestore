using System.Diagnostics;
using System.Threading;
using FBrestore.Entities;

namespace FBrestore.Services
{
    public class RestoreService
    {
        private readonly object LogLock = new object();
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
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            foreach (string argument in arguments)
            {
                Info.ArgumentList.Add(argument);
            }

            using Process process = new Process();
            process.StartInfo = Info;

            process.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    ;
                Console.WriteLine($"[FB] {e.Data}");

                lock (LogLock)
                {
                    File.AppendAllText(
                        _db.Log,
                        $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] [OUT] {e.Data}" + Environment.NewLine
                    );
                }
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    ;

                Console.WriteLine($"[FB] {e.Data}");

                lock (LogLock)
                {
                    File.AppendAllText(
                        _db.Log,
                        $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] [OUT] {e.Data}" + Environment.NewLine
                    );
                }
            };

            Console.WriteLine();
            Console.WriteLine($"Executando: {exe}");
            Console.WriteLine($"Caminho: {exePath}");
            Console.WriteLine($"Argumentos: {string.Join(" ", arguments)}");
            Console.WriteLine();

            try
            {
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();
                Console.WriteLine();
                Console.WriteLine($"Código de saída: {process.ExitCode}");

                if (process.ExitCode == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Comando executado com sucesso.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Comando terminou com erro.");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Erro ao executar {exe}:");
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }

            /*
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
            */
        }

        //gfix
        public void CheckODS()
        {
            ExecuteFirebirdCommand("gstat.exe", "-h", _db.bancoPath);
        }

        public void CheckFirebirdVersion()
        {
            ExecuteFirebirdCommand("gfix.exe", "-z");
        }

        public void Online()
        {
            ExecuteFirebirdCommand(
                "gfix.exe",
                "-online",
                $"localhost:{_db.bancoPath}",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW
            );
        }

        public void Validate()
        {
            ExecuteFirebirdCommand(
                "gfix.exe",
                "-v",
                "-full",
                $"localhost:{_db.bancoPath}",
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
                $"localhost:{_db.bancoPath}",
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
                $"localhost:{_db.bancoPath}",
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
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW,
                $"localhost:{_db.bancoPath}",
                env.ApplicationFileBackup
            );
        }

        public void Restore()
        {
            ExecuteFirebirdCommand(
                "gbak.exe",
                "-c",
                "-v",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW,
                env.ApplicationFileBackup,
                $"localhost:{env.ApplicationFileRestored}"
            );
        }

        public void QuickBackup_2_5()
        {
            ExecuteFirebirdCommand(
                "gbak.exe",
                "-b",
                "-v",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW,
                $"localhost:{_db.bancoPath}",
                env.ApplicationFileBackup
            );
        }

        //quick
        public void QuickBackup()
        {
            ExecuteFirebirdCommand(
                "gbak.exe",
                "-b",
                "-v",
                "-ignore",
                "-garbage",
                "-limbo",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW,
                $"localhost:{_db.bancoPath}",
                env.ApplicationFileBackup
            );
        }

        public void QuickRestore()
        {
            ExecuteFirebirdCommand(
                "gbak.exe",
                "-create",
                "-v",
                "-user",
                BancoPath.DB_USER,
                "-password",
                BancoPath.DB_PASSW,
                env.ApplicationFileBackup,
                $"localhost:{env.ApplicationFileRestored}"
            );
            Console.WriteLine("4. Colocando banco online...");
        }

        public void DialectChange(string aux1)
        {
            ExecuteFirebirdCommand(
                "gfix.exe",
                "-sql_dialect",
                aux1,
                "-user",
                BancoPath.DB_USER,
                 "-password",
                BancoPath.DB_PASSW,
                $"localhost:{env.ApplicationCorruptedDBFile}" 
            );
            CheckODS();
        }

        public void QuickMaintenance()
        {
            Console.WriteLine("Validação da versão do banco de dados");
            CheckODS();

            Console.WriteLine("Validando banco...");
            Validate();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            if(_db.BancoVersao == "25")
            {
                Console.WriteLine("Criando backup...");
                QuickBackup_2_5();
            }
            else
            {
                QuickBackup();
            }
            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Restaurando banco");
            QuickRestore();

            Console.WriteLine("Tornando o Banco Online");
            Online();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Manutenção concluída com sucesso.");
            Thread.Sleep(TimeSpan.FromSeconds(10));
        }

        public void FullMaintenance()
        {
            Console.WriteLine("Validação da versão do banco de dados");
            CheckODS();

            Console.WriteLine("Validando banco...");
            Validate();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Tentando reparar...");
            Mend();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Executando sweep...");
            Sweep();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Criando backup...");
            Backup();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Restaurando backup...");
            Restore();

            Console.WriteLine("Tornando o Banco Online");
            Online();

            Thread.Sleep(TimeSpan.FromSeconds(2));
            Console.WriteLine("Processo finalizado.");
            Thread.Sleep(TimeSpan.FromSeconds(10));
        }

        public void OnlyValidate()
        {
            Console.WriteLine("Validando banco...");
            Validate();
            Thread.Sleep(TimeSpan.FromSeconds(2));
        }

        public void CheckFBVs()
        {
            Console.WriteLine("Verficando versão do Firebird");
            CheckFirebirdVersion();
        }

        public void CheckDBods()
        {
            Console.WriteLine("Verificando versão do Banco de Dados");
            CheckODS();
        }

        public void ChangeDialects(string aux1)
        {
            DialectChange(aux1);
        }


    }
}
