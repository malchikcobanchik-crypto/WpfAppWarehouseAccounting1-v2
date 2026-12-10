using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Services
{
    public class DataService
    {
        private readonly string _dataPath;
        private readonly string _oldDataPath; 
        private readonly JsonSerializerOptions _options;

        public DataService()
        {
            _dataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PalychPC",
                "WarehouseData"
            );


            _oldDataPath = AppDomain.CurrentDomain.BaseDirectory;


            if (!Directory.Exists(_dataPath))
                Directory.CreateDirectory(_dataPath);


            MigrateOldData();

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        private void MigrateOldData()
        {
            try
            {
                string[] filesToMigrate = {
                    "products.json",
                    "operations.json",
                    "categories.json",
                    "builds.json",
                    "settings.json"
                };

                foreach (var fileName in filesToMigrate)
                {
                    string oldFile = Path.Combine(_oldDataPath, fileName);
                    string newFile = Path.Combine(_dataPath, fileName);
                    if (File.Exists(oldFile) && !File.Exists(newFile))
                    {
                        File.Copy(oldFile, newFile);
                        try { File.Delete(oldFile); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка миграции: {ex.Message}");
            }
        }


        public string GetDataPath() => _dataPath;

        public (int NextProductId, int NextOperationId) LoadIds()
        {
            var path = Path.Combine(_dataPath, "settings.json");
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var s = JsonSerializer.Deserialize<IdSettings>(json, _options);
                return (s.NextProductId, s.NextOperationId);
            }
            return (1, 1);
        }

        public void SaveIds(int nextProductId, int nextOperationId)
        {
            Save("settings.json", new IdSettings
            {
                NextProductId = nextProductId,
                NextOperationId = nextOperationId
            });
        }

        public ObservableCollection<Product> LoadProducts()
            => Load<ObservableCollection<Product>>("products.json") ?? new();

        public void SaveProducts(ObservableCollection<Product> products)
            => Save("products.json", products);

        public ObservableCollection<Operation> LoadOperations()
            => Load<ObservableCollection<Operation>>("operations.json") ?? new();

        public void SaveOperations(ObservableCollection<Operation> operations)
            => Save("operations.json", operations);

        public ObservableCollection<Category> LoadCategories()
            => Load<ObservableCollection<Category>>("categories.json") ?? new();

        public void SaveCategories(ObservableCollection<Category> categories)
            => Save("categories.json", categories);

        public ObservableCollection<PcBuild> LoadBuilds()
            => Load<ObservableCollection<PcBuild>>("builds.json") ?? new();

        public void SaveBuilds(ObservableCollection<PcBuild> builds)
            => Save("builds.json", builds);

        private T Load<T>(string fileName)
        {
            var path = Path.Combine(_dataPath, fileName);
            if (!File.Exists(path)) return default;
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, _options);
        }

        private void Save<T>(string fileName, T data)
        {
            try
            {
                var path = Path.Combine(_dataPath, fileName);
                var json = JsonSerializer.Serialize(data, _options);
                File.WriteAllText(path, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения {fileName}: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void SaveBuild(PcBuild newBuild)
        {
            var builds = LoadBuilds();
            if (newBuild.Id == 0)
            {
                newBuild.Id = builds.Count > 0 ? builds.Max(b => b.Id) + 1 : 1;
            }

            var existingBuild = builds.FirstOrDefault(b => b.Id == newBuild.Id);
            if (existingBuild != null)
            {
                var index = builds.IndexOf(existingBuild);
                builds[index] = newBuild;
            }
            else
            {
                builds.Add(newBuild);
            }

            Save("builds.json", builds);
        }

        public void DeleteBuild(int buildId)
        {
            var builds = LoadBuilds();
            var build = builds.FirstOrDefault(b => b.Id == buildId);
            if (build != null)
            {
                builds.Remove(build);
                Save("builds.json", builds);
            }
        }

        public void DeleteBuild(string buildName)
        {
            var builds = LoadBuilds();
            var build = builds.FirstOrDefault(b => b.Name == buildName);
            if (build != null)
            {
                builds.Remove(build);
                Save("builds.json", builds);
            }
        }
        public string CreateBackup()
        {
            string backupFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"Backup_Warehouse_{DateTime.Now:yyyyMMdd_HHmmss}"
            );

            Directory.CreateDirectory(backupFolder);

            foreach (var file in Directory.GetFiles(_dataPath, "*.json"))
            {
                File.Copy(file, Path.Combine(backupFolder, Path.GetFileName(file)));
            }

            return backupFolder;
        }


        public void RestoreFromBackup(string backupFolder)
        {
            foreach (var file in Directory.GetFiles(backupFolder, "*.json"))
            {
                File.Copy(file, Path.Combine(_dataPath, Path.GetFileName(file)), true);
            }
        }
    }
}