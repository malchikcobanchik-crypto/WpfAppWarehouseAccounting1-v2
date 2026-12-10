📄 ТЕХНИЧЕСКАЯ ДОКУМЕНТАЦИЯ
Программа "Складской учёт ПК"
Версия: 2.0
Дата: Декабрь 2026
Разработчик: PalychChernyshev
Технологии: C#, WPF, .NET 8.0, PostgreSQL, Entity Framework Core

📑 Содержание
Общее описание
Назначение программы
Системные требования
Установка и настройка
Архитектура приложения
Структура базы данных
Описание функций
Горячие клавиши
Резервное копирование
Юнит-тесты
Устранение неполадок

1. Общее описание
"Складской учёт ПК" — это настольное приложение для автоматизации складского учёта компьютерных комплектующих и сборки персональных компьютеров. Программа разработана для магазинов компьютерной техники, сервисных центров и частных сборщиков ПК.
Основные возможности:
✅ Учёт товаров (добавление, редактирование, удаление)
✅ Категоризация комплектующих
✅ Регистрация операций прихода и расхода
✅ Конфигуратор сборки ПК
✅ Сохранение готовых конфигураций
✅ Генерация документов (накладные, гарантийные талоны)
✅ Фильтрация и поиск товаров
✅ Контроль минимальных остатков
✅ Резервное копирование данных
✅ Хранение данных в PostgreSQL

2. Назначение программы
Программа предназначена для:
Магазинов компьютерной техники — учёт товаров на складе
Сервисных центров — контроль расходных материалов
Сборщиков ПК — конфигурирование и учёт сборок
Частных лиц — ведение личного склада комплектующих

3. Системные требования
Минимальные:
Операционная система Windows 10/11 (x64)
Процессор Intel Core i3 / AMD Ryzen 3
Оперативная память 4 ГБ
Свободное место на диске 500 МБ
.NET Runtime 8.0
СУБД PostgreSQL 14.0 или выше

Рекомендуемые:
Операционная система Windows 11 (x64)
Процессор Intel Core i5 / AMD Ryzen 5
Оперативная память 8 ГБ
Свободное место на диске 1 ГБ
СУБД PostgreSQL 16.0

4. Установка и настройка
4.1 Установка PostgreSQL
Скачайте установщик с официального сайта: https://www.postgresql.org/download/windows/
Запустите установщик
Запомните пароль суперпользователя postgres
Порт оставьте по умолчанию: 5432
После установки запустите pgAdmin 4
4.2 Создание базы данных
Откройте pgAdmin 4
Правый клик на Databases → Create → Database
В поле Database введите: warehouse_pc
Владелец: postgres
Нажмите Save
4.3 Запуск программы
Запустите файл WpfAppWarehouseAccounting1.exe
При первом запуске программа автоматически создаст структуру БД
Если появится ошибка подключения — проверьте, что служба PostgreSQL запущена

5. Архитектура приложения
5.1 Структура проекта
WpfAppWarehouseAccounting1/
├── Models/                    # Модели данных
│   ├── Product.cs             # Товар
│   ├── Operation.cs           # Операция прихода/расхода
│   ├── Category.cs            # Категория товара
│   ├── PcBuild.cs             # Сборка ПК
│   └── IdSettings.cs          # Настройки ID
├── Data/                      # Работа с БД
│   └── WarehouseDbContext.cs  # Контекст Entity Framework Core
├── Services/                  # Бизнес-логика
│   ├── SqlDataService.cs      # Работа с PostgreSQL
│   ├── DataService.cs         # Работа с JSON (устаревший)
│   └── DocumentGenerator.cs   # Генерация Word-документов
├── ViewModels/                # MVVM ViewModel
│   ├── WarehouseViewModel.cs  # Основная ViewModel
│   └── RelayCommand.cs        # Реализация ICommand
├── Views/                     # Пользовательский интерфейс
│   ├── Windows/               # Основные окна
│   │   └── MainWindow.xaml
│   └── Dialogs/               # Диалоговые окна
├── Converters/                # XAML-конвертеры
│   ├── OperationTypeConverter.cs
│   └── UtcToLocalConverter.cs
├── Migrations/                # Миграции EF Core
└── Resources/                 # Ресурсы (логотип, стили)

5.2 Паттерны проектирования
MVVM (Model-View-ViewModel) — разделение логики и интерфейса
Repository Pattern — абстракция доступа к данным через SqlDataService
INotifyPropertyChanged — уведомление UI об изменениях
RelayCommand — реализация команд для кнопок
5.3 Используемые технологии
Назначение .NET 8.0
Платформа выполнения WPF
Графический интерфейс
Entity Framework Core 8.0.10
ORM для работы с БД Npgsql 8.0.5
Драйвер PostgreSQL PostgreSQL 14+
Реляционная база данных xUnit 2.6.2
Фреймворк для тестирования Moq 4.20.70
Мокирование в тестах

6. Структура базы данных
6.1 Таблица Products (Товары)
Поле	Тип	Описание
Id	integer (PK)	Уникальный идентификатор
Name	varchar(250)	Название товара
Category	varchar(100)	Категория
Price	numeric(18,2)	Закупочная цена
MinStock	numeric(18,2)	Минимальный остаток
CurrentStock	numeric(18,2)	Текущий остаток

6.2 Таблица Operations (Операции)
Поле	Тип	Описание
Id	integer (PK)	Уникальный идентификатор
ProductId	integer (FK)	Ссылка на товар
ProductName	varchar(250)	Название товара (история)
Type	integer	0 = Приход, 1 = Расход
Quantity	numeric(18,2)	Количество
Date	timestamp	Дата и время операции
Comment	varchar(500)	Комментарий

6.3 Таблица Categories (Категории)
Поле	Тип	Описание
Id	integer (PK)	Уникальный идентификатор
Name	varchar(100)	Название категории

6.4 Таблица Builds (Сборки ПК)
Поле	Тип	Описание
Id	integer (PK)	Уникальный идентификатор
Name	varchar(250)	Название сборки
CreatedDate	timestamp	Дата создания
TotalPrice	numeric(18,2)	Себестоимость
ClientPrice	numeric(18,2)	Цена для клиента
ComponentsJson	text	Компоненты в формате JSON

6.5 Таблица Settings (Настройки)
Поле	Тип	Описание
Id	integer (PK)	Уникальный идентификатор (всегда 1)
NextProductId	integer	Следующий ID товара
NextOperationId	integer	Следующий ID операции

7. Описание функций
7.1 Управление товарами
AddProduct() — Добавление товара
Назначение: Создание новой записи товара в базе данных.
Алгоритм работы:
Открывает диалоговое окно ProductDialog
Пользователь заполняет поля: Название, Категория, Цена, Мин. остаток, Текущий остаток
Выполняется валидация: название не пустое, цена ≥ 0
Генерируется новый Id из NextProductId
Товар добавляется в коллекцию Products
NextProductId инкрементируется
Вызывается SaveData() для сохранения в PostgreSQL
Обновляется TotalWarehouseValue
Входные данные: Name, Category, Price, MinStock, CurrentStock
Выходные данные: Новый объект Product в БД
Ошибки: MessageBox при невалидных данных или ошибке БД
EditProduct() — Редактирование товара
Назначение: Изменение существующей записи товара.
Алгоритм работы:
Проверяет, что SelectedProduct != null
Открывает ProductDialog с заполненными полями
При сохранении обновляет поля существующего объекта
Вызывает SaveData()
Пересчитывает TotalWarehouseValue
Предусловия: Товар должен быть выбран в таблице
Постусловия: Данные обновлены в БД и UI
DeleteProduct() — Удаление товара
Назначение: Удаление товара и всех связанных операций.
Алгоритм работы:
Проверяет SelectedProduct != null
Запрашивает подтверждение через MessageBox
Удаляет все операции с ProductId == SelectedProduct.Id
Удаляет товар из коллекции Products
Вызывает SaveProducts() и SaveOperations()
Обновляет TotalWarehouseValue
⚠️ Побочный эффект: Удаляются все исторические операции по товару

7.2 Операции склада
AddOperation(type) — Добавление операции
Назначение: Регистрация движения товара (приход или расход).
Алгоритм работы:
Проверяет SelectedProduct != null
Определяет тип: "Incoming" → OperationType.Incoming, иначе Outgoing
Открывает OperationDialog
При подтверждении:
Создаёт объект Operation с Id = NextOperationId++
Устанавливает Date = DateTime.UtcNow
Добавляет в коллекцию Operations
Вызывает RecalculateStock() для пересчёта остатков
Сохраняет данные в БД

RecalculateStock() — Пересчёт остатков
Назначение: Автоматический пересчёт CurrentStock на основе операций.
Алгоритм:
Для каждого товара:
  incoming = сумма Quantity всех операций Incoming
  outgoing = сумма Quantity всех операций Outgoing
  CurrentStock = incoming - outgoing
  
  Если CurrentStock < MinStock → NeedsOrder = true

UndoLastOperation() — Отмена операции
Назначение: Откат последней операции с восстановлением остатка.
Алгоритм:
Находит последнюю операцию по дате
Инвертирует её тип (Incoming → Outgoing и наоборот)
Пересчитывает остаток
Удаляет операцию из БД
Вызывает SaveData()

7.3 Фильтрация и поиск
UpdateFilteredProducts() — Применение фильтров
Назначение: Фильтрация списка товаров по заданным критериям.
Цепочка фильтров:
Поиск по названию — SearchText (регистронезависимый)
По категории — SelectedCategoryFilter.Name
По цене — диапазон [MinPriceFilter, MaxPriceFilter]
По остатку — ShowLowStockOnly (CurrentStock < MinStock)

7.4 Конфигуратор ПК
OpenConfigurator() — Открытие конфигуратора
Назначение: Сборка ПК из доступных комплектующих.
Алгоритм:
Открывает окно ConfiguratorWindow
Для каждого слота (Процессор, Видеокарта и т.д.):
Фильтрует товары по категории
Пользователь выбирает компонент
Цена компонента добавляется к TotalPrice
Расчёт цены для клиента: ClientPrice = TotalPrice * (1 + Markup/100)
Сохранение сборки через SaveBuild()

SaveBuild(build) — Сохранение сборки
Назначение: Сохранение конфигурации ПК в БД.
Алгоритм:
Сериализует Dictionary<string, BuildComponent> в JSON
Сохраняет в поле ComponentsJson таблицы Builds
При обновлении существующей сборки — обновляет запись
При новой сборке — генерирует Id = Max(Id) + 1

7.5 Генерация документов
GenerateInvoice(build) — Создание накладной
Назначение: Генерация Word-документа с перечнем компонентов.
Алгоритм:
Загружает шаблон из Templates/InvoiceTemplate.docx
Заменяет плейсхолдеры: {BuildName}, {Date}, {Components}, {TotalPrice}
Сохраняет файл в %APPDATA%\PalychPC\Documents\
Открывает документ в Microsoft Word

GenerateWarranty(build) — Создание гарантийного талона
Назначение: Генерация гарантийного документа для клиента.
Алгоритм:
Загружает шаблон WarrantyTemplate.docx
Заполняет: данные клиента, список компонентов, срок гарантии
Сохраняет и открывает документ

7.6 Резервное копирование
Backup() — Создание бэкапа
Назначение: Экспорт всех данных в JSON-архив.
Алгоритм:
Открывает SaveFileDialog
Сериализует все коллекции в JSON
Сохраняет в выбранный файл
Показывает сообщение об успехе

Restore() — Восстановление из бэкапа
Назначение: Импорт данных из JSON-архива в PostgreSQL.
Алгоритм:
Открывает OpenFileDialog
Десериализует JSON
Очищает текущие таблицы БД
Загружает данные из файла
Перезапускает приложение

7.7 Категории
OpenCategories() — Управление категориями
Назначение: Добавление, редактирование, удаление категорий.
Алгоритм:
Открывает диалог CategoriesDialog
Показывает список всех категорий
Позволяет добавлять/редактировать/удалять
При удалении проверяет, нет ли товаров в категории
Сохраняет изменения через SaveCategories()

7.8 Перенос данных
MigrateData_Click() — Перенос JSON → PostgreSQL
Назначение: Миграция данных из старой версии (JSON) в PostgreSQL.
Алгоритм:
Проверяет наличие данных в БД
Если БД не пуста — показывает предупреждение
Загружает данные из JSON через DataService
Сохраняет в PostgreSQL через SqlDataService
Показывает отчёт о переносе

8. Горячие клавиши
Клавиша	Действие
**Ctrl+N**	Добавить товар
**Ctrl+E**	Редактировать товар
**Ctrl+D**	Удалить товар
**Ctrl+I**	Приход товара
**Ctrl+O**	Расход товара
**Ctrl+Z**	Отменить операцию
**Ctrl+F**	Фокус на поиск
**Escape**	Сбросить поиск
**F5**	    Обновить данные

9. Резервное копирование
9.1 Встроенное резервное копирование
В главном окне нажмите "💾 Бэкап"
Выберите папку для сохранения
Программа создаст архив со всеми данными в формате JSON

9.2 Восстановление из бэкапа
Нажмите "📂 Восстановить"
Выберите файл бэкапа
Подтвердите восстановление

9.3 Резервное копирование через pgAdmin
Откройте pgAdmin 4
Правый клик на базе warehouse_pc → Backup...
Выберите формат: Custom или Plain
Укажите путь для сохранения файла

10. Юнит-тесты
10.1 Обзор тестового проекта
Проект: WpfAppWarehouseAccounting1.Tests
Фреймворк: xUnit 2.6.2
Всего тестов: 27
Покрытие: Модели данных и конвертеры

10.2 Структура тестов
WpfAppWarehouseAccounting1.Tests/
├── Models/
│   ├── ProductTests.cs        (6 тестов)
│   ├── OperationTests.cs      (4 теста)
│   ├── CategoryTests.cs       (2 теста)
│   └── PcBuildTests.cs        (8 тестов)
└── Converters/
    └── ConverterTests.cs      (7 тестов)

10.3 Описание тестов
ProductTests.cs (6 тестов)
Тест	Что проверяет
`TotalValue_СчитаетПравильно`	Корректность расчёта TotalValue = Price × CurrentStock
`TotalValue_ПриНулевомОстатке_ВозвращаетНоль`	TotalValue = 0 при CurrentStock = 0
`NeedsOrder_КогдаОстатокМеньшеМинимума_ВозвращаетTrue`	NeedsOrder = true при CurrentStock < MinStock
`NeedsOrder_КогдаОстатокБольшеМинимума_ВозвращаетFalse`	NeedsOrder = false при CurrentStock ≥ MinStock
`PropertyChanged_СрабатываетПриИзмененииЦены`	Событие PropertyChanged при изменении Price
`PropertyChanged_СрабатываетПриИзмененииОстатка`	Событие PropertyChanged при изменении CurrentStock

OperationTests.cs (4 теста)
Тест	Что проверяет
`Operation_ИмеетЗначениеПоУмолчанию`	Date инициализирован по умолчанию
`OperationType_Incoming_РавенНулю`	OperationType.Incoming = 0
`OperationType_Outgoing_РавенОдному`	OperationType.Outgoing = 1
`Operation_СохраняетВсеСвойства`	Все свойства Operation сохраняются корректно

CategoryTests.cs (2 теста)
Тест	Что проверяет
`Category_СохраняетИмя`	Свойство Name сохраняется
`Category_PropertyChanged_Срабатывает`	Событие PropertyChanged при изменении Name

PcBuildTests.cs (8 тестов)
Тест	Что проверяет
`PcBuild_ИмеетИмяПоУмолчанию`	Name = "Новая сборка"
`PcBuild_ИмеетДатуСоздания`	CreatedDate инициализирован
`PcBuild_ComponentsJson_ПоУмолчаниюПустойМассив`	ComponentsJson = "[]"
`PcBuild_ComponentsJson_МожноЗаписатьВручную`	Сериализация компонентов в JSON
`PcBuild_ComponentsJson_МожноПрочитатьВручную`	Десериализация JSON в компоненты
`PcBuild_Components_СловарьРаботает`	Словарь Components работает корректно
`PcBuild_TotalPrice_МожноУстановить`	Установка TotalPrice
`PcBuild_ClientPrice_МожноУстановить`	Установка ClientPrice

ConverterTests.cs (7 тестов)
Тест	Что проверяет
`Convert_Incoming_ВозвращаетПриход`	OperationType.Incoming → "Приход"
`Convert_Outgoing_ВозвращаетРасход`	OperationType.Outgoing → "Расход"
`Convert_НеверноеЗначение_ВозвращаетНеизвестно`	Неверное значение → "Неизвестно"
`ConvertBack_ВыбрасываетNotImplemented`	ConvertBack выбрасывает исключение
`Convert_UtcDateTime_КонвертируетВЛокальное`	UTC → Local time
`Convert_НеDateTime_ВозвращаетКакЕсть`	Не-DateTime возвращается без изменений
`ConvertBack_LocalDateTime_КонвертируетВUtc`	Local → UTC time

10.4 Запуск тестов
Через Visual Studio:
Тест → Обозреватель тестов → Запустить все

Через терминал:
cd WpfAppWarehouseAccounting1.Tests
dotnet test

Результат:
Всего тестов: 27
Пройдено: 27
Сбоев: 0
Длительность: ~1,7 с

11. Устранение неполадок
11.1 Программа не запускается
Проблема: Ошибка "Не удаётся найти сборку Npgsql"
Решение:
Убедитесь, что PostgreSQL установлен и запущен
Проверьте службу Windows: PostgreSQL Server — должна быть в состоянии "Выполняется"

11.2 Ошибка подключения к базе данных
Проблема: "An error occurred while connecting to the database"
Решение:
Проверьте, что PostgreSQL запущен
Откройте Службы Windows → найдите postgresql-x64-16 → запустите

11.3 Ошибка сохранения операций (timestamp)
Проблема: "Cannot write DateTime with Kind=Local to PostgreSQL type 'timestamp with time zone'"
Решение:
В App.xaml.cs должна быть строка:
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

11.4 Дубликаты данных после переноса
Проблема: После переноса JSON данные удвоились
Решение:
В pgAdmin выполните:
TRUNCATE TABLE "Products", "Operations", "Categories", "Builds", "Settings" 
RESTART IDENTITY CASCADE;

11.5 Программа работает медленно
Проблема: Долгая загрузка при большом количестве товаров
Решение:
Создайте индексы в PostgreSQL:
CREATE INDEX idx_products_category ON "Products"("Category");
CREATE INDEX idx_operations_product ON "Operations"("ProductId");
CREATE INDEX idx_operations_date ON "Operations"("Date");

VACUUM ANALYZE "Products";
VACUUM ANALYZE "Operations";

📞 Поддержка
При возникновении вопросов:
Сделайте бэкап данных
Обратитесь к разработчику

© 2026 PalychChernyshev. Все права защищены.
