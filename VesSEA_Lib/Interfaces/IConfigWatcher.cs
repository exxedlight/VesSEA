namespace VesSEA_Lib.Interfaces
{
    public interface IConfigWatcher
    {
        void AddFile(string _origPath, string _targetPath, string _prefix);
        void RemoveFile(string _targetPath);
    }
}
