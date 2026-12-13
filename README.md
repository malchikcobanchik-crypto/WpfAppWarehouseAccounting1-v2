# 🖥️ Складской учёт ПК

**WPF-приложение для управления складом компьютерных комплектующих и сборки персональных компьютеров.**

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)
![WPF](https://img.shields.io/badge/WPF-C%23-orange)
![Tests](https://img.shields.io/badge/Tests-27%20passing-green)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0-informational)

---

## 📑 Содержание

- [📸 Фотоотчёт](#-фотоотчёт)
- [🎯 О проекте](#-о-проекте)
- [✨ Возможности](#-возможности)
- [💻 Системные требования](#-системные-требования)
- [🚀 Установка](#-установка)
- [📁 Структура проекта](#-структура-проекта)
- [🗄️ База данных](#-база-данных)
- [⚙️ Функции программы](#-функции-программы)
- [⌨️ Горячие клавиши](#-горячие-клавиши)
- [🧪 Юнит-тесты](#-юнит-тесты)
- [🤖 AI-инструмент Windsurf](#-ai-инструмент-windsurf)
- [📝 XML-документация кода](#-xml-документация-кода)
- [💾 Резервное копирование](#-резервное-копирование)
- [🔧 Устранение неполадок](#-устранение-неполадок)
- [🛠️ Технологии](#-технологии)
- [📄 Лицензия](#-лицензия)

---

## 📸 Фотоотчёт

### 🖥️ Интерфейс программы

| № | Скриншот | Описание |
|---|----------|----------|
| 1 | ![Главное окно](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/01_main_window.png) | Главное окно со списком товаров и статистикой |
| 2 | ![Добавление товара](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/02_add_product.png) | Диалог добавления нового товара |
| 3 | ![Приход](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/03_operation_incoming.png) | Регистрация операции прихода |
| 4 | ![Расход](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/03_operation_outgoing.png) | Регистрация операции расхода |
| 5 | ![Конфигуратор](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/04_configurator.png) | Конфигуратор сборки ПК |
| 6 | ![Мои сборки](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/05_saved_builds.png) | Список сохранённых сборок |
| 7 | ![Сборка на склад](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/06_add_to_warehouse.png) | Добавление готовой сборки на склад |
| 8 | ![Документы](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/07_create_warranty_documents.png) | Генерация накладной и гарантии |
| 9 | ![Категории](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/08_create_delete_edit_category.png) | Управление категориями товаров |
| 10 | ![Резервная копия](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/09_create_backup.png) | Создание бэкапа данных |
| 11 | ![Отмена операции](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/10_undo_changes.png) | Отмена последней операции (Ctrl+Z) |
| 12 | ![Товары к заказу](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/11_for_order.png) | Список товаров с критическим остатком |

### 🧪 Тестирование и база данных

| № | Скриншот | Описание |
|---|----------|----------|
| 13 | ![Результаты тестов](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/12_test_result.png) | 27 юнит-тестов — все зелёные ✅ |
| 14 | ![Таблицы pgAdmin](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/13_PG_Admin_tables.png) | Данные в PostgreSQL через pgAdmin |
| 15 | ![ER-диаграмма](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/14_er_diagram_sql.png) | Схема базы данных warehouse_pc |

---

## 🎯 О проекте

**«Складской учёт ПК»** — настольное приложение для автоматизации складского учёта компьютерных комплектующих и сборки персональных компьютеров.

Программа предназначена для:

- 🏪 **Магазинов компьютерной техники** — учёт товаров на складе
- 🔧 **Сервисных центров** — контроль расходных материалов
- 🖥️ **Сборщиков ПК** — конфигурирование и учёт сборок
- 👤 **Частных лиц** — ведение личного склада комплектующих

---

## ✨ Возможности

- ✅ **Управление товарами** — добавление, редактирование, удаление комплектующих
- ✅ **Категоризация** — гибкая система категорий (процессоры, видеокарты и т.д.)
- ✅ **Операции прихода и расхода** — полный учёт движения товаров
- ✅ **Конфигуратор ПК** — сборка компьютера из доступных компонентов
- ✅ **Сохранение сборок** — база готовых конфигураций с ценами
- ✅ **Генерация документов** — накладные и гарантийные талоны в формате Word
- ✅ **Фильтрация и поиск** — по названию, категории, цене, остатку
- ✅ **Контроль остатков** — автоматическое оповещение о необходимости заказа
- ✅ **Резервное копирование** — сохранение и восстановление данных
- ✅ **PostgreSQL** — надёжное хранение данных в профессиональной СУБД
- ✅ **Горячие клавиши** — быстрая работа без мыши
- ✅ **Юнит-тесты** — 27 тестов для контроля качества кода
- ✅ **XML-документация** — комментарии над каждой функцией

---

## 💻 Системные требования

### Минимальные

| Компонент | Требование |
|-----------|------------|
| Операционная система | Windows 10/11 (x64) |
| Процессор | Intel Core i3 / AMD Ryzen 3 |
| Оперативная память | 4 ГБ |
| Свободное место | 500 МБ |
| .NET Runtime | 8.0 |
| СУБД | PostgreSQL 14.0 или выше |

### Рекомендуемые

| Компонент | Требование |
|-----------|------------|
| Операционная система | Windows 11 (x64) |
| Процессор | Intel Core i5 / AMD Ryzen 5 |
| Оперативная память | 8 ГБ |
| Свободное место | 1 ГБ |
| СУБД | PostgreSQL 16.0 |

---

## 🚀 Установка

### 1. Установка PostgreSQL

1. Скачайте установщик: https://www.postgresql.org/download/windows/
2. Запустите установщик, запомните пароль суперпользователя `postgres`
3. Порт оставьте по умолчанию: **5432**
4. После установки запустите **pgAdmin 4**

### 2. Создание базы данных

1. Откройте **pgAdmin 4**
2. Правый клик на **Databases** → **Create** → **Database**
3. В поле **Database** введите: `warehouse_pc`
4. Владелец: `postgres`
5. Нажмите **Save**

### 3. Запуск программы

1. Запустите файл `WpfAppWarehouseAccounting1.exe`
2. При первом запуске программа автоматически создаст структуру БД через миграции EF Core
3. Если появится ошибка подключения — проверьте, что служба PostgreSQL запущена

### 4. Перенос данных из старой версии (JSON)

Если у вас есть данные в формате JSON от старой версии программы:

1. Поместите JSON-файлы в папку:
 %APPDATA%\PalychPC\WarehouseData\
2. В программе нажмите кнопку **«📤 Перенести JSON»**
3. Подтвердите перенос — данные автоматически загрузятся в PostgreSQL

---

## 📁 Структура проекта
- 📁 **src/WpfAppWarehouseAccounting/**
  - 📁 **Core/**
    - 📁 `Commands/` — `RelayCommand.cs`
    - 📁 `Converters/` — `OperationTypeConverter.cs`, `UtcToLocalConverter.cs`
    - 📁 `Helpers/` — `NumberHelper.cs`
  - 📁 **Data/**
    - 📁 `Context/` — `WarehouseDbContext.cs`
    - 📁 `Migrations/`
    - 📁 `Services/` — `SqlDataService.cs`, `DataService.cs`
  - 📁 **Models/**
    - 📁 `Entities/` — `Product.cs`, `Operation.cs`, `Category.cs`, `PcBuild.cs`
    - 📁 `Settings/` — `IdSettings.cs`
  - 📁 **Services/** — `DocumentGenerator.cs`, `BackupService.cs`
  - 📁 **ViewModels/** — `WarehouseViewModel.cs`
  - 📁 **Views/**
    - 📁 `Windows/` — `MainWindow`, `ConfiguratorWindow`, `BuildViewerWindow`
    - 📁 `Dialogs/` — `ProductDialog`, `OperationDialog`, `CategoryDialog`
  - 📁 **Resources/** — `Images/`, `Styles/`
  - 📁 **Templates/** — `Invoice.docx`, `Warranty.docx`
  - `App.xaml`, `App.xaml.cs`, `*.csproj`
- 📁 **src/WpfAppWarehouseAccounting.Tests/** — xUnit + Moq (27 тестов)
- 📁 **docs/Screenshots/** — 14 скриншотов
- 📄 `Setup.iss`, `Setup2.iss` — установщик Inno Setup
- 📄 `.windsurfrules`, `.aiexclude` — правила для AI-IDE

## 🗄️ Структура базы данных

База данных PostgreSQL содержит 4 таблицы:

| № | Таблица | Поле | Тип | Описание |
|---|---------|------|-----|----------|
| 1 | **Categories** | Id | integer (PK) | Уникальный идентификатор |
| 2 | **Categories** | Name | varchar(100) | Название категории |
| 3 | **Products** | Id | integer (PK) | Уникальный идентификатор |
| 4 | **Products** | Name | varchar(250) | Название товара |
| 5 | **Products** | Category | varchar(100) | Категория |
| 6 | **Products** | Price | numeric(18,2) | Закупочная цена |
| 7 | **Products** | MinStock | numeric(18,2) | Минимальный остаток |
| 8 | **Products** | CurrentStock | numeric(18,2) | Текущий остаток |
| 9 | **Operations** | Id | integer (PK) | Уникальный идентификатор |
| 10 | **Operations** | ProductId | integer (FK) | Ссылка на товар |
| 11 | **Operations** | ProductName | varchar(250) | Название товара (история) |
| 12 | **Operations** | Type | integer | 0 = Приход, 1 = Расход |
| 13 | **Operations** | Quantity | numeric(18,2) | Количество |
| 14 | **Operations** | Date | timestamp | Дата и время (UTC) |
| 15 | **Operations** | Comment | varchar(500) | Комментарий |
| 16 | **Builds** | Id | integer (PK) | Уникальный идентификатор |
| 17 | **Builds** | Name | varchar(250) | Название сборки |
| 18 | **Builds** | CreatedDate | timestamp | Дата создания |
| 19 | **Builds** | TotalPrice | numeric(18,2) | Себестоимость |
| 20 | **Builds** | ClientPrice | numeric(18,2) | Цена для клиента |
| 21 | **Builds** | ComponentsJson | text | Компоненты в формате JSON |
| 22 | **Settings** | Id | integer (PK) | Всегда равен 1 |
| 23 | **Settings** | NextProductId | integer | Следующий ID товара |
| 24 | **Settings** | NextOperationId | integer | Следующий ID операции |

### 📊 Данные в PostgreSQL (pgAdmin)

![Данные в pgAdmin](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/13_PG_Admin_tables.png)

---

## ⚙️ Функции программы

### Управление товарами

| Функция | Описание |
|---------|----------|
| **Добавление товара** | Создание новой записи с названием, категорией, ценой и остатками |
| **Редактирование товара** | Изменение существующей записи |
| **Удаление товара** | Удаление товара и всех связанных операций |

### Операции склада

| Функция | Описание |
|---------|----------|
| **Приход** | Регистрация поступления товара, увеличение остатка |
| **Расход** | Регистрация выдачи товара, уменьшение остатка |
| **Отмена операции** | Откат последней операции с восстановлением остатка |
| **Пересчёт остатков** | Автоматический пересчёт CurrentStock на основе истории операций |

### Фильтрация и поиск

| Фильтр | Описание |
|--------|----------|
| **Поиск по названию** | Регистронезависимый поиск в реальном времени |
| **По категории** | Фильтрация по выбранной категории |
| **По цене** | Диапазон «от» и «до» |
| **Критический остаток** | Только товары, где CurrentStock < MinStock |

### Конфигуратор ПК

| Функция | Описание |
|---------|----------|
| **Сборка ПК** | Выбор компонентов по категориям с расчётом стоимости |
| **Наценка** | Установка процента наценки для цены клиента |
| **Сохранение сборки** | Сохранение конфигурации в БД |
| **Генерация документов** | Создание накладной и гарантийного талона в Word |

### Категории

| Функция | Описание |
|---------|----------|
| **Добавление категории** | Создание новой категории |
| **Редактирование** | Изменение названия категории |
| **Удаление** | Удаление категории (с проверкой наличия товаров) |

---

## ⌨️ Горячие клавиши

| Клавиша | Действие |
|---------|----------|
| **Ctrl + N** | ➕ Добавить товар |
| **Ctrl + E** | ✏️ Редактировать товар |
| **Ctrl + D** | 🗑️ Удалить товар |
| **Ctrl + I** | 📥 Приход товара |
| **Ctrl + O** | 📤 Расход товара |
| **Ctrl + Z** | ↩️ Отменить операцию |
| **Ctrl + F** | 🔍 Фокус на поиск |
| **Escape** | ❌ Сбросить поиск |
| **F5** | 🔄 Обновить данные |

---

## 🧪 Юнит-тесты

Проект содержит **27 юнит-тестов**, покрывающих модели данных и конвертеры.

### Структура тестов

| № | Файл | Класс | Папка | Тестов | Что проверяет |
|---|------|-------|-------|--------|---------------|
| 1 | `ProductTests.cs` | `ProductTests` | Models | 6 | TotalValue, NeedsOrder, PropertyChanged |
| 2 | `OperationTests.cs` | `OperationTests` | Models | 4 | Значения enum, сохранение свойств |
| 3 | `CategoryTests.cs` | `CategoryTests` | Models | 2 | Сохранение имени, PropertyChanged |
| 4 | `PcBuildTests.cs` | `PcBuildTests` | Models | 8 | Имя по умолчанию, JSON сериализация, компоненты |
| 5 | `ConverterTests.cs` | `OperationTypeConverterTests`, `UtcToLocalConverterTests` | Converters | 7 | Конвертация OperationType, UTC↔Local |
| | **Итого** | | | **27** | Модели данных + конвертеры |

### Распределение по категориям

| Категория | Файлов | Тестов | Покрытие |
|-----------|--------|--------|----------|
| Модели данных (Models) | 4 | 20 | Product, Operation, Category, PcBuild |
| Конвертеры (Converters) | 1 | 7 | OperationType, UtcToLocal |
| **Всего** | **5** | **27** | **100% проходят** ✅ |

### Результаты запуска
✅ Всего тестов: 27
✅ Пройдено: 27
❌ Сбоев: 0
⏱️ Длительность: ~1,7 с


### 📸 Скриншот результатов

![Результаты тестов](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/12_test_result.png)

### Запуск тестов

| Способ | Команда |
|--------|---------|
| **Visual Studio** | Тест → Обозреватель тестов → Запустить все |
| **Терминал** | `cd WpfAppWarehouseAccounting1.Tests && dotnet test` |

---

## 🤖 AI-инструмент Windsurf

При разработке программы использовалась AI-IDE **Windsurf** (агент Cascade) для ускорения написания кода, генерации юнит-тестов и документации.

### Что делалось с помощью Windsurf

| Задача | Как использовался AI |
|--------|----------------------|
| Миграция JSON → PostgreSQL | Генерация моделей EF Core и контекста БД |
| Написание SqlDataService | Создание CRUD-методов с обработкой ошибок |
| Юнит-тесты | Генерация 27 тестов для моделей и конвертеров |
| Исправление ошибок | Анализ ошибок Npgsql (timestamp, конфликт ключей) |
| Документация | Составление описаний функций и структуры БД |

### Примеры промптов к Windsurf

1. «Создай модель Product для PostgreSQL с полями Name, Category, Price, MinStock, CurrentStock и вычисляемым TotalValue»
2. «Напиши метод SaveProducts, который обновляет существующие записи, а не удаляет и добавляет заново»
3. «Исправь ошибку Cannot write DateTime with Kind=Local to PostgreSQL timestamp with time zone»
4. «Сгенерируй xUnit-тесты для класса Product»

### Конфигурация

Проект содержит файлы:

- **`.windsurfrules`** — правила кодирования для AI-агента (стек, стандарты, запреты)
- **`.aiexclude`** — список файлов, исключённых из контекста AI (bin, obj, картинки)

### Роль разработчика

AI использовался как ассистент. Вся архитектура, выбор технологий, тестирование и исправление ошибок проводились вручную. Каждая строка кода, сгенерированная AI, проверялась и запускалась в Visual Studio.

---

## 📝 XML-документация кода

Весь код проекта покрыт XML-комментариями (`/// <summary>`), которые:

- Отображаются в **IntelliSense** при наведении курсора
- Автоматически экспортируются в файл `WpfAppWarehouseAccounting1.xml` при сборке
- Документируют каждый класс, метод, свойство и параметр

### Пример документации над функцией

```csharp
/// <summary>
/// Пересчитывает текущие остатки всех товаров на основе истории операций.
/// </summary>
/// <remarks>
/// Для каждого товара:
///   incoming = сумма Quantity всех операций Incoming
///   outgoing = сумма Quantity всех операций Outgoing
///   CurrentStock = incoming - outgoing
/// </remarks>
private void RecalculateStock()
{
    // ... код ...
}

### Задокументированные файлы

| № | Файл | Статус |
|---|------|--------|
| 1 | `Models/Product.cs` | ✅ |
| 2 | `Models/Operation.cs` | ✅ |
| 3 | `Models/Category.cs` | ✅ |
| 4 | `Models/PcBuild.cs` | ✅ |
| 5 | `Models/IdSettings.cs` | ✅ |
| 6 | `Converters/OperationTypeConverter.cs` | ✅ |
| 7 | `Converters/UtcToLocalConverter.cs` | ✅ |
| 8 | `Data/WarehouseDbContext.cs` | ✅ |
| 9 | `Services/DataService.cs` | ✅ |
| 10 | `Services/DocumentGenerator.cs` | ✅ |
| 11 | `Services/SqlDataService.cs` | ✅ |
| 12 | `ViewModels/RelayCommand.cs` | ✅ |
| 13 | `ViewModels/WarehouseViewModel.cs` | ✅ |

---

## 💾 Резервное копирование

### Встроенное резервное копирование

1. В главном окне нажмите **«💾 Бэкап»**
2. Выберите папку для сохранения
3. Программа создаст архив со всеми данными в формате JSON

### Восстановление из бэкапа

1. Нажмите **«📂 Восстановить»**
2. Выберите файл бэкапа
3. Подтвердите восстановление

### Резервное копирование через pgAdmin

1. Откройте **pgAdmin 4**
2. Правый клик на базе **warehouse_pc** → **Backup...**
3. Выберите формат: **Custom** или **Plain**
4. Укажите путь для сохранения файла

---

## 🔧 Устранение неполадок

| Проблема | Решение |
|----------|---------|
| **Ошибка Npgsql** — «Не удаётся найти сборку Npgsql» | Убедитесь, что PostgreSQL установлен и запущен. Проверьте службу Windows: **PostgreSQL Server** — должна быть в состоянии «Выполняется» |
| **Ошибка подключения к БД** — «An error occurred while connecting» | Проверьте, что PostgreSQL запущен. Откройте **Службы Windows** → найдите **postgresql-x64-16** → запустите |
| **Ошибка timestamp** — «Cannot write DateTime with Kind=Local» | В `App.xaml.cs` должна быть строка: `AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);` |
| **Дубликаты данных после переноса** | В pgAdmin выполните: `TRUNCATE TABLE "Products", "Operations", "Categories", "Builds", "Settings" RESTART IDENTITY CASCADE;` |
| **Медленная работа при большом количестве товаров** | Создайте индексы в PostgreSQL: `CREATE INDEX idx_products_category ON "Products"("Category");` |

---

## 🛠️ Технологии

| Технология | Версия | Назначение |
|------------|--------|------------|
| .NET | 8.0 | Платформа выполнения |
| WPF | — | Графический интерфейс |
| Entity Framework Core | 8.0.10 | ORM для PostgreSQL |
| Npgsql | 8.0.5 | Драйвер PostgreSQL |
| PostgreSQL | 14+ | Реляционная база данных |
| DocX (Xceed.Words.NET) | — | Генерация Word-документов |
| xUnit | 2.6.2 | Фреймворк для тестирования |
| Moq | 4.20.70 | Мокирование в тестах |
| Windsurf (Codeium) | — | AI-IDE для разработки |
| Inno Setup | 6.x | Создание установщика |

---

### Паттерны проектирования

- **MVVM** (Model-View-ViewModel) — разделение логики и интерфейса
- **Repository Pattern** — абстракция доступа к данным
- **INotifyPropertyChanged** — уведомление UI об изменениях
- **RelayCommand** — реализация ICommand для команд

---

## 📄 Лицензия

Программа распространяется **только для некоммерческого использования**.

© 2026 PalychChernyshev. Все права защищены.
