using Microsoft.AspNetCore.Components;
using System.Diagnostics;
using VesSEA_Lib;
using VesSEA_Lib.Managers;
using VesSEA_Lib.Models;
using MouseEventArgs = Microsoft.AspNetCore.Components.Web.MouseEventArgs;

namespace VesSEA_Client.Razor.MainComponents.Watcher
{
    public enum WatchType 
    { 
        dir, 
        file 
    }


    public partial class Watcher : ComponentBase
    {
        AdsDataManager adsDataManager = new AdsDataManager("members.vsea");
        List<string>? _items;

        WatchType currentWatchType = WatchType.dir;
        WatchType CurrentWatchType
        {
            get => currentWatchType;
            set { currentWatchType = value; LoadItems(); }
        }
        
        //  ADS Watch
        FileMeta? _selectedFile;
        DirMeta? _selectedDir;

        //  Vault watch
        List<VaultItem> _selectedVault = new List<VaultItem>();
        string _selectedVaultPath = "";
        string _vaultKey = "";


        //  Context menu
        FileMeta? _contextFile;
        DirMeta? _contextDir;
        VaultItem? _contextVaultItem;
        bool _showContextMenu = false;
        Point _contextMenuPosition;
        string ContextMenuStyle => $"top: {_contextMenuPosition.Y}px; left: {_contextMenuPosition.X}px;";
        //  -------------------------------------
        //  Context menu triggers
        //  -------------------------------------
        void ShowContextMenuForFile(FileMeta file, MouseEventArgs e)
        {
            _contextFile = file;
            _contextDir = null;
            _contextVaultItem = null;
            _showContextMenu = true;
            _contextMenuPosition = new Point((int)e.ClientX, (int)e.ClientY);
            StateHasChanged();
        }

        void ShowContextMenuForVault(VaultItem item, MouseEventArgs e)
        {
            _contextFile = null;
            _contextDir = null;
            _contextVaultItem = item;
            _showContextMenu = true;
            _contextMenuPosition = new Point((int)e.ClientX, (int)e.ClientY);
            StateHasChanged();
        }

        void HideContextMenu() => _showContextMenu = false;
        //  --------------------------------------------------------------------------
        //  Context menu logic
        //  --------------------------------------------------------------------------
        async Task DeleteFileFromADS()
        {
            if (_contextFile == null) return;
            try
            {
                adsDataManager.ExtractFile(_contextFile.VesSeaPath, ""); // фізичне видалення ADS
                LoadItems();
                _selectedFile = null;
                StateHasChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideContextMenu();
            }
        }

        async Task ExtractFileFromADS()
        {
            if (_contextFile == null) return;
            string? targetPath = DialogService.ShowSaveFileDialog(Path.GetFileName(_contextFile.OriginalPath));
            if (string.IsNullOrEmpty(targetPath)) { HideContextMenu(); return; }

            try
            {
                adsDataManager.ExtractFile(_contextFile.VesSeaPath, targetPath);
                MessageBox.Show("File extracted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Extract failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideContextMenu();
            }
        }

        async Task ExtractVaultItem()
        {
            if (_contextVaultItem == null || string.IsNullOrEmpty(_selectedVaultPath)) return;
            string? targetPath = DialogService.ShowSaveFileDialog(_contextVaultItem.Name);
            if (string.IsNullOrEmpty(targetPath)) { HideContextMenu(); return; }

            try
            {
                VaultItem fullItem = VaultManager.ReadFileContent(_selectedVaultPath, _contextVaultItem, _vaultKey);
                File.WriteAllBytes(targetPath, fullItem._content!);
                MessageBox.Show("File extracted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Extract failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideContextMenu();
            }
        }

        async Task ExtractAllVaultItems()
        {
            if (_selectedVault == null || string.IsNullOrEmpty(_selectedVaultPath)) return;
            string? targetDir = DialogService.ShowSaveFolderDialog();
            if (string.IsNullOrEmpty(targetDir)) { HideContextMenu(); return; }

            try
            {
                int success = 0;
                foreach (var item in _selectedVault)
                {
                    VaultItem fullItem = VaultManager.ReadFileContent(_selectedVaultPath, item, _vaultKey);
                    if (fullItem._content != null)
                    {
                        string fullPath = Path.Combine(targetDir, item.Name);
                        File.WriteAllBytes(fullPath, fullItem._content);
                        success++;
                    }
                }
                MessageBox.Show($"{success} files extracted to:\n{targetDir}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Extract all failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideContextMenu();
            }
        }
        //  ------------------------------------------------------------------------------------------------------------------------------------


        string _tempDir => AppPaths.TempDirectoryPath;

        protected override void OnInitialized()
        {
            base.OnInitialized();
            LoadItems();
        }


        private void LoadItems()
        {
            _items = CurrentWatchType switch
            {
                WatchType.file => adsDataManager.GetAllFiles().Select(f => f.VesSeaPath).ToList(),
                WatchType.dir => adsDataManager.GetAllDirs().Select(d => d.VesSeaPath).ToList(),
                _ => new List<string>()
            };
        }

        void OnPathClick(string vesSeaPath)
        {
            // Сначала ищем как файл
            _selectedFile = adsDataManager.GetAllFiles().FirstOrDefault(f => f.VesSeaPath == vesSeaPath);
            if (_selectedFile != null)
            {
                _selectedDir = null;
                _selectedVault.Clear();
                return;
            }

            // Потом как папку
            _selectedDir = adsDataManager.GetAllDirs().FirstOrDefault(d => d.VesSeaPath == vesSeaPath);
            if (_selectedDir != null)
            {
                _selectedFile = null;
                _selectedVault.Clear();
            }
        }

        string? GetPreviewDataUrl(FileMeta meta)
        {
            if (string.IsNullOrEmpty(meta.PreviewPath))
                return null;

            // Полный путь к превьюшке
            var fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Previews", meta.PreviewPath);

            if (!File.Exists(fullPath))
                return "/icons/file-types/unknown.png";

            var bytes = File.ReadAllBytes(fullPath);
            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }





        void OpenVaultClick()
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "VesSEA Vaults (*.vsea)|*.vsea";
            openFileDialog.ValidateNames = true;
            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (openFileDialog.ShowDialog() != DialogResult.OK) return;

            _selectedFile = null;
            _selectedDir = null;

            _selectedVaultPath = openFileDialog.FileName;

            _selectedVault.Clear();



            (List<VaultItem>?, string?) _readResult = VaultManager.ReadVaultBase(_selectedVaultPath, _vaultKey);

            if (_readResult.Item1 == null)
            {
                MessageBox.Show(
                    "Failed to open the vault.\n\n" +
                    $"-- {_readResult.Item2}",
                    "Cannot Open Vault",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            _selectedVault = _readResult.Item1;
            _selectedFile = null;
            _selectedDir = null;
            StateHasChanged();
        }

        string? GetPreviewDataUrlFromVault(VaultItem item)
        {
            if (item._preview == null || item._preview.Length == 0)
                return "/icons/file-types/unknown.png";

            return $"data:image/png;base64,{Convert.ToBase64String(item._preview)}";
        }













        async Task OpenFileFromADS(FileMeta file)
        {
            if (string.IsNullOrEmpty(file?.OriginalPath) || string.IsNullOrEmpty(file.VesSeaPath))
                return;

            Directory.CreateDirectory(_tempDir);
            string tempPath = Path.Combine(_tempDir, Path.GetFileName(file.OriginalPath));

            try
            {
                // Вилучаємо з ADS у тимчасовий файл
                adsDataManager.CopyToTemp(file.VesSeaPath, tempPath);

                // Відкриваємо його системно
                Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open file:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        async Task OpenFileFromVault(VaultItem item)
        {
            if (item == null || string.IsNullOrEmpty(item.Name))
                return;

            // Завантажуємо вміст у пам’ять
            VaultItem fullItem = VaultManager.ReadFileContent(_selectedVaultPath, item, _vaultKey);
            if (fullItem._content == null || fullItem._content.Length == 0)
            {
                MessageBox.Show("File content is empty or decryption failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Directory.CreateDirectory(_tempDir);
            string tempPath = Path.Combine(_tempDir, item.Name);

            try
            {
                File.WriteAllBytes(tempPath, fullItem._content);
                Process.Start(new ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open vault item:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
