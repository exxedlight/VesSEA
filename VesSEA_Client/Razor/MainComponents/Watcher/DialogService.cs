namespace VesSEA_Client.Razor.MainComponents.Watcher
{
    public static class DialogService
    {
        public static string? ShowSaveFileDialog(string defaultFileName)
        {
            using var dialog = new SaveFileDialog
            {
                FileName = defaultFileName,
                Filter = "All files (*.*)|*.*",
                Title = "Save file as...",
                CheckPathExists = true,
                RestoreDirectory = true
            };

            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? ShowSaveFolderDialog()
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder to extract all files"
            };

            return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : null;
        }
    }
}
