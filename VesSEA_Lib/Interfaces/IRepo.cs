namespace VesSEA_Lib.Interfaces
{
    public interface IRepo
    {
        void AddFile(string _origPath, string _targetPath, string _prefix);
        void RemoveFile(string _targetPath);
    }
}
