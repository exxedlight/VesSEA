namespace VesSEA_Lib.Interfaces
{
    public interface IRepo
    {
        void AddFile(string _origPath, string _targetPath);
        void RemoveFile(string _targetPath);
    }
}
