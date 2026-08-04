namespace FBrestore.Services
{
    public class EnvironmentServices
    {
        public DateTime TimeStamp { get; set; } = DateTime.Now;
        public string ApplicationFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FBrestore");

        public string ApplicationFolderRestore = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FBrestore\\restore");

        public string ApplicationFolderBackup = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FBrestore\\backup");
        public string ApplicationCorruptedDBFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FBrestore\\Corrupted");
        public string ApplicationCorruptedDBFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FBrestore\\Corrupted\\DBCOM.RED");


        public string ApplicationFileRestored => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"FBrestore\\restore\\restored{TimeStamp:yyyy-MM-dd_HH-mm-ss}.fbd");
        public string ApplicationFileBackup => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"FBrestore\\backup\\BackupDB_{TimeStamp:yyyy-MM-dd_HH-mm-ss}.fbk");



        public void EnsureCreated()
        {
            if (!Directory.Exists(ApplicationFolder))
            {
                Directory.CreateDirectory(ApplicationFolder);
            }
            if (!Directory.Exists(ApplicationFolderRestore))
            {
                Directory.CreateDirectory(ApplicationFolderRestore);
            }
            if (!Directory.Exists(ApplicationFolderBackup))
            {
                Directory.CreateDirectory(ApplicationFolderBackup);
            }
            if (!Directory.Exists(ApplicationCorruptedDBFolder))
            {
                Directory.CreateDirectory(ApplicationCorruptedDBFolder);
            }
        }

    }
}