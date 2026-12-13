using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Services
{
    /// <summary>
    /// Сервис для работы с данными в формате JSON (файловое хранилище).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Этот сервис использовался в первой версии программы для хранения данных
    /// в JSON-файлах в папке <c>%APPDATA%\PalychPC\WarehouseData\</c>.
    /// </para>
    /// <para>
    /// После миграции на PostgreSQL (<see cref="SqlDataService"/>) этот класс
    /// используется только для:
    /// <list type="bullet">
    ///   <item><description>Миграции старых данных из JSON в базу данных (кнопка «Перенести JSON»)</description></item>
    ///   <item><description>Резервного копирования и восстановления данных</description></item>
    ///   <item><description>Обратной совместимости со старыми версиями программы</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// При первом запуске автоматически выполняет миграцию данных из папки
    /// приложения (<c>AppDomain.CurrentDomain.BaseDirectory</c>) в папку
    /// пользовательских данных (<c>%APPDATA%\PalychPC\WarehouseData\</c>).
    /// </para>
    /// </remarks>
    /// <example>
    /// Использование для миграции данных:
    /// <code>
    /// var jsonService = new DataService();
    /// var products = jsonService.LoadProducts();
    /// var sqlService = new SqlDataService();
    /// sqlService.SaveProducts(products);
    /// </code>
    /// </example>
    public class DataService
    {
        /// <summary>
        /// Путь к папке хранения JSON-файлов в пользовательских данных.
        /// Значение: <c>%APPDATA%\PalychPC\WarehouseData\</c>
        /// </summary>
        private readonly string _dataPath;

        /// <summary>
        /// Путь к старой папке хранения данных (папка приложения).
        /// Используется для миграции данных из предыдущих версий программы.
        /// </summary>
        private readonly string _oldDataPath;

        /// <summary>
        /// Настройки сериализации JSON.
        /// <list type="bullet">
        ///   <item><description><c>WriteIndented = true</c> — форматирование с отступами для читаемости</description></item>
        ///   <item><description><c>PropertyNameCaseInsensitive = true</c> — нечувствительность к регистру имён свойств</description></item>
        /// </list>
        /// </summary>
        private readonly JsonSerializerOptions _options;

        /// <summary>
        /// Инициализирует сервис работы с JSON-файлами.
        /// Создаёт папку хранения данных, если она не существует,
        /// и выполняет миграцию старых данных из папки приложения.
        /// </summary>
        /// <remarks>
        /// Конструктор выполняет следующие действия:
        /// <list type="number">
        ///   <item>Определяет путь к папке пользовательских данных (<c>%APPDATA%\PalychPC\WarehouseData\</c>)</item>
        ///   <item>Определяет путь к старой папке данных (папка приложения)</item>
        ///   <item>Создаёт папку пользовательских данных, если она не существует</item>
        ///   <item>Вызывает <see cref="MigrateOldData"/> для переноса старых файлов</item>
        ///   <item>Инициализирует настройки сериализации JSON</item>
        /// </list>
        /// </remarks>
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

        /// <summary>
        /// Мигрирует JSON-файлы из старой папки приложения в папку пользовательских данных.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Метод проверяет наличие следующих файлов в старой папке:
        /// <list type="bullet">
        ///   <item><description>products.json</description></item>
        ///   <item><description>operations.json</description></item>
        ///   <item><description>categories.json</description></item>
        ///   <item><description>builds.json</description></item>
        ///   <item><description>settings.json</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Если файл существует в старой папке и отсутствует в новой —
        /// он копируется, а оригинал удаляется. Если файл уже есть в новой папке —
        /// миграция пропускается (чтобы не перезаписать более свежие данные).
        /// </para>
        /// <para>
        /// Ошибки миграции не прерывают работу программы — они записываются
        /// в отладочный вывод через <see cref="System.Diagnostics.Debug.WriteLine"/>.
        /// </para>
        /// </remarks>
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

        /// <summary>
        /// Возвращает путь к папке хранения JSON-файлов.
        /// </summary>
        /// <returns>
        /// Полный путь к папке <c>%APPDATA%\PalychPC\WarehouseData\</c>.
        /// </returns>
        /// <example>
        /// <code>
        /// var service = new DataService();
        /// string path = service.GetDataPath();
        /// // path = "C:\Users\Admin\AppData\Roaming\PalychPC\WarehouseData"
        /// </code>
        /// </example>
        public string GetDataPath() => _dataPath;

        /// <summary>
        /// Загружает счётчики идентификаторов из файла settings.json.
        /// </summary>
        /// <returns>
        /// Кортеж со следующими свободными идентификаторами:
        /// <list type="bullet">
        ///   <item><description><c>NextProductId</c> — следующий ID для нового товара</description></item>
        ///   <item><description><c>NextOperationId</c> — следующий ID для новой операции</description></item>
        /// </list>
        /// Если файл не найден, возвращает значения по умолчанию (1, 1).
        /// </returns>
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

        /// <summary>
        /// Сохраняет счётчики идентификаторов в файл settings.json.
        /// </summary>
        /// <param name="nextProductId">Следующий свободный ID для нового товара.</param>
        /// <param name="nextOperationId">Следующий свободный ID для новой операции.</param>
        public void SaveIds(int nextProductId, int nextOperationId)
        {
            Save("settings.json", new IdSettings
            {
                NextProductId = nextProductId,
                NextOperationId = nextOperationId
            });
        }

        /// <summary>
        /// Загружает список товаров из файла products.json.
        /// </summary>
        /// <returns>
        /// Коллекция товаров. Если файл не найден или пуст — возвращается пустая коллекция.
        /// </returns>
        public ObservableCollection<Product> LoadProducts()
            => Load<ObservableCollection<Product>>("products.json") ?? new();

        /// <summary>
        /// Сохраняет список товаров в файл products.json.
        /// </summary>
        /// <param name="products">Коллекция товаров для сохранения.</param>
        public void SaveProducts(ObservableCollection<Product> products)
            => Save("products.json", products);

        /// <summary>
        /// Загружает список операций из файла operations.json.
        /// </summary>
        /// <returns>
        /// Коллекция операций. Если файл не найден или пуст — возвращается пустая коллекция.
        /// </returns>
        public ObservableCollection<Operation> LoadOperations()
            => Load<ObservableCollection<Operation>>("operations.json") ?? new();

        /// <summary>
        /// Сохраняет список операций в файл operations.json.
        /// </summary>
        /// <param name="operations">Коллекция операций для сохранения.</param>
        public void SaveOperations(ObservableCollection<Operation> operations)
            => Save("operations.json", operations);

        /// <summary>
        /// Загружает список категорий из файла categories.json.
        /// </summary>
        /// <returns>
        /// Коллекция категорий. Если файл не найден или пуст — возвращается пустая коллекция.
        /// </returns>
        public ObservableCollection<Category> LoadCategories()
            => Load<ObservableCollection<Category>>("categories.json") ?? new();

        /// <summary>
        /// Сохраняет список категорий в файл categories.json.
        /// </summary>
        /// <param name="categories">Коллекция категорий для сохранения.</param>
        public void SaveCategories(ObservableCollection<Category> categories)
            => Save("categories.json", categories);

        /// <summary>
        /// Загружает список сборок ПК из файла builds.json.
        /// </summary>
        /// <returns>
        /// Коллекция сборок. Если файл не найден или пуст — возвращается пустая коллекция.
        /// </returns>
        public ObservableCollection<PcBuild> LoadBuilds()
            => Load<ObservableCollection<PcBuild>>("builds.json") ?? new();

        /// <summary>
        /// Сохраняет список сборок ПК в файл builds.json.
        /// </summary>
        /// <param name="builds">Коллекция сборок для сохранения.</param>
        public void SaveBuilds(ObservableCollection<PcBuild> builds)
            => Save("builds.json", builds);

        /// <summary>
        /// Универсальный метод загрузки данных из JSON-файла.
        /// </summary>
        /// <typeparam name="T">Тип десериализуемого объекта.</typeparam>
        /// <param name="fileName">Имя файла в папке хранения данных.</param>
        /// <returns>
        /// Десериализованный объект типа <typeparamref name="T"/>.
        /// Если файл не найден — возвращается значение по умолчанию (<c>default</c>).
        /// </returns>
        /// <exception cref="JsonException">
        /// Если файл содержит невалидный JSON.
        /// </exception>
        private T Load<T>(string fileName)
        {
            var path = Path.Combine(_dataPath, fileName);
            if (!File.Exists(path)) return default;
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json, _options);
        }

        /// <summary>
        /// Универсальный метод сохранения данных в JSON-файл.
        /// </summary>
        /// <typeparam name="T">Тип сериализуемого объекта.</typeparam>
        /// <param name="fileName">Имя файла в папке хранения данных.</param>
        /// <param name="data">Объект для сериализации и сохранения.</param>
        /// <remarks>
        /// При ошибке записи файла показывается диалоговое окно с сообщением об ошибке.
        /// Данные форматируются с отступами для удобства чтения (настройка <c>WriteIndented</c>).
        /// </remarks>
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

        /// <summary>
        /// Сохраняет или обновляет сборку ПК в файле builds.json.
        /// </summary>
        /// <param name="newBuild">
        /// Объект сборки для сохранения. Если <c>Id = 0</c> — создаётся новая сборка
        /// с автоматически назначенным идентификатором. Если <c>Id > 0</c> —
        /// обновляется существующая сборка с таким же Id.
        /// </param>
        /// <remarks>
        /// Алгоритм работы:
        /// <list type="number">
        ///   <item>Загружает текущий список сборок из файла</item>
        ///   <item>Если Id = 0, назначает новый Id = Max(Id) + 1</item>
        ///   <item>Ищет существующую сборку с таким же Id</item>
        ///   <item>Если найдена — заменяет её на новую</item>
        ///   <item>Если не найдена — добавляет в конец списка</item>
        ///   <item>Сохраняет обновлённый список в файл</item>
        /// </list>
        /// </remarks>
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

        /// <summary>
        /// Удаляет сборку ПК по идентификатору.
        /// </summary>
        /// <param name="buildId">Идентификатор сборки для удаления.</param>
        /// <remarks>
        /// Если сборка с указанным Id не найдена — метод завершается без ошибок.
        /// После удаления обновлённый список сохраняется в файл.
        /// </remarks>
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

        /// <summary>
        /// Удаляет сборку ПК по названию.
        /// </summary>
        /// <param name="buildName">Название сборки для удаления.</param>
        /// <remarks>
        /// Если сборка с указанным названием не найдена — метод завершается без ошибок.
        /// Удаляется только первая найденная сборка с таким названием.
        /// После удаления обновлённый список сохраняется в файл.
        /// </remarks>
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

        /// <summary>
        /// Создаёт резервную копию всех JSON-файлов на рабочем столе.
        /// </summary>
        /// <returns>
        /// Путь к созданной папке с резервной копией.
        /// Формат имени папки: <c>Backup_Warehouse_ГГГГММДД_ЧЧММСС</c>
        /// </returns>
        /// <remarks>
        /// <para>
        /// Метод создаёт новую папку на рабочем столе пользователя и копирует
        /// туда все JSON-файлы из папки хранения данных:
        /// <list type="bullet">
        ///   <item><description>products.json</description></item>
        ///   <item><description>operations.json</description></item>
        ///   <item><description>categories.json</description></item>
        ///   <item><description>builds.json</description></item>
        ///   <item><description>settings.json</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Используется для быстрого создания резервной копии перед
        /// важными операциями (миграция, массовое редактирование и т.д.).
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// var service = new DataService();
        /// string backupPath = service.CreateBackup();
        /// MessageBox.Show($"Бэкап создан: {backupPath}");
        /// </code>
        /// </example>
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

        /// <summary>
        /// Восстанавливает данные из резервной копии.
        /// </summary>
        /// <param name="backupFolder">
        /// Путь к папке с резервной копией (созданной методом <see cref="CreateBackup"/>).
        /// </param>
        /// <remarks>
        /// <para>
        /// Метод копирует все JSON-файлы из папки резервной копии
        /// в папку хранения данных с перезаписью существующих файлов.
        /// </para>
        /// <para>
        /// ⚠️ <b>Внимание:</b> текущие данные в папке хранения будут перезаписаны!
        /// Рекомендуется создать резервную копию перед восстановлением.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// var service = new DataService();
        /// service.RestoreFromBackup(@"C:\Users\Admin\Desktop\Backup_Warehouse_20261213_143022");
        /// </code>
        /// </example>
        public void RestoreFromBackup(string backupFolder)
        {
            foreach (var file in Directory.GetFiles(backupFolder, "*.json"))
            {
                File.Copy(file, Path.Combine(_dataPath, Path.GetFileName(file)), true);
            }
        }
    }
}