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
WpfAppWarehouseAccounting/
|
+-- src/
|   +-- WpfAppWarehouseAccounting/
|   |   +-- Core/
|   |   |   +-- Commands/
|   |   |   |   +-- RelayCommand.cs          # Реализация ICommand для MVVM
|   |   |   +-- Converters/
|   |   |   |   +-- OperationTypeConverter.cs # 0→"Приход", 1→"Расход"
|   |   |   |   +-- UtcToLocalConverter.cs    # UTC ↔ локальное время
|   |   |   +-- Helpers/
|   |   |       +-- NumberHelper.cs           # Число прописью (NumberToWordsRu)
|   |   |
|   |   +-- Data/
|   |   |   +-- Context/
|   |   |   |   +-- WarehouseDbContext.cs     # Контекст EF Core (5 DbSet + Fluent API)
|   |   |   +-- Migrations/
|   |   |   |   +-- 20261210094016_InitialCreate.cs
|   |   |   |   +-- 20261210133829_ChangeQuantityToDecimal.cs
|   |   |   |   +-- WarehouseDbContextModelSnapshot.cs
|   |   |   +-- Services/
|   |   |       +-- SqlDataService.cs         # CRUD через PostgreSQL
|   |   |       +-- DataService.cs            # Работа с JSON (устаревший)
|   |   |
|   |   +-- Models/
|   |   |   +-- Entities/
|   |   |   |   +-- Product.cs                # Товар (Name, Category, Price, Stock)
|   |   |   |   +-- Operation.cs              # Операция прихода/расхода
|   |   |   |   +-- Category.cs               # Категория товара
|   |   |   |   +-- PcBuild.cs                # Сборка ПК + BuildComponent
|   |   |   +-- Settings/
|   |   |       +-- IdSettings.cs             # Счётчики NextProductId, NextOperationId
|   |   |
|   |   +-- Services/
|   |   |   +-- Business/
|   |   |   |   +-- DocumentGenerator.cs      # Генерация Word (накладная, гарантия)
|   |   |   +-- BackupService.cs              # Резервное копирование и восстановление
|   |   |
|   |   +-- ViewModels/
|   |   |   +-- WarehouseViewModel.cs         # Главная ViewModel (MVVM)
|   |   |
|   |   +-- Views/
|   |   |   +-- Windows/
|   |   |   |   +-- MainWindow.xaml           # Главное окно
|   |   |   |   +-- MainWindow.xaml.cs
|   |   |   |   +-- ConfiguratorWindow.xaml   # Окно конфигуратора ПК
|   |   |   |   +-- BuildViewerWindow.xaml    # Просмотр сохранённых сборок
|   |   |   +-- Dialogs/
|   |   |       +-- ProductDialog.xaml        # Диалог товара
|   |   |       +-- OperationDialog.xaml      # Диалог операции
|   |   |       +-- CategoryDialog.xaml       # Диалог категорий
|   |   |
|   |   +-- Resources/
|   |   |   +-- Images/
|   |   |   |   +-- logo.png
|   |   |   +-- Styles/
|   |   |       +-- AppStyles.xaml            # Глобальные XAML стили
|   |   |
|   |   +-- Templates/
|   |   |   +-- Invoice.docx                  # Шаблон накладной
|   |   |   +-- Warranty.docx                 # Шаблон гарантийного талона
|   |   |
|   |   +-- App.xaml                          # Точка входа
|   |   +-- App.xaml.cs                       # Конфигурация Npgsql timestamp
|   |   +-- WpfAppWarehouseAccounting.csproj  # .NET 8.0, WPF
|   |
|   +-- WpfAppWarehouseAccounting.Tests/
|       +-- Models/
|       |   +-- ProductTests.cs               # 6 тестов
|       |   +-- OperationTests.cs             # 4 теста
|       |   +-- CategoryTests.cs              # 2 теста
|       |   +-- PcBuildTests.cs               # 8 тестов
|       +-- Converters/
|       |   +-- ConverterTests.cs             # 7 тестов
|       +-- WpfAppWarehouseAccounting.Tests.csproj  # xUnit 2.6.2, Moq 4.20.70
|
+-- docs/
|   +-- Screenshots/
|   |   +-- 01_main_window.png
|   |   +-- 02_add_product.png
|   |   +-- 03_operation_incoming.png
|   |   +-- 03_operation_outgoing.png
|   |   +-- 04_configurator.png
|   |   +-- 05_saved_builds.png
|   |   +-- 06_add_to_warehouse.png
|   |   +-- 07_create_warranty_documents.png
|   |   +-- 08_create_delete_edit_category.png
|   |   +-- 09_create_backup.png
|   |   +-- 10_undo_changes.png
|   |   +-- 11_for_order.png
|   |   +-- 12_test_result.png
|   |   +-- 13_PG_Admin_tables.png
|   |   +-- 14_er_diagram_sql.png
|   +-- README.md                             # Полная техническая документация
|
+-- .github/
|   +-- workflows/                            # CI/CD (опционально)
|
+-- .gitignore                                # bin, obj, .vs
+-- .gitattributes                            # CRLF, diff
+-- .aiexclude                                # Исключения для AI-IDE Windsurf
+-- .windsurfrules                            # Правила для AI-агента Cascade
+-- Setup.iss                                 # Скрипт установщика Inno Setup
+-- Setup2.iss                                # Альтернативный скрипт установщика
+-- WpfAppWarehouseAccounting.sln             # Файл решения Visual Studio
+-- README.md                                 # Главная страница GitHub
---

## 🗄️ База данных

### Схема базы данных (ER-диаграмма)

```mermaid
erDiagram
    CATEGORIES {
        int id PK
        varchar name
    }
    PRODUCTS {
        int id PK
        varchar name
        varchar category
        decimal price
        decimal min_stock
        decimal current_stock
    }
    OPERATIONS {
        int id PK
        int product_id FK
        varchar product_name
        int type
        decimal quantity
        timestamp date
        varchar comment
    }
    BUILDS {
        int id PK
        varchar name
        timestamp created_date
        decimal total_price
        decimal client_price
        text components_json
    }
    SETTINGS {
        int id PK
        int next_product_id
        int next_operation_id
    }
    PRODUCTS ||--o{ OPERATIONS : "ProductId"
### Скриншот диаграммы из pgAdmin 4:

![ER-диаграмма](https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/14_er_diagram_sql.png)

### Таблица «Categories» (Категории)

| № | Поле | Тип | Описание |
|---|------|-----|----------|
| 1 | Id | integer (PK) | Уникальный идентификатор |
| 2 | Name | varchar(100) | Название категории |

### Таблица «Products» (Товары)

| № | Поле | Тип | Описание |
|---|------|-----|----------|
| 1 | Id | integer (PK) | Уникальный идентификатор |
| 2 | Name | varchar(250) | Название товара |
| 3 | Category | varchar(100) | Категория |
| 4 | Price | numeric(18,2) | Закупочная цена |
| 5 | MinStock | numeric(18,2) | Минимальный остаток |
| 6 | CurrentStock | numeric(18,2) | Текущий остаток |

### Таблица «Operations» (Операции)

| № | Поле | Тип | Описание |
|---|------|-----|----------|
| 1 | Id | integer (PK) | Уникальный идентификатор |
| 2 | ProductId | integer (FK) | Ссылка на товар |
| 3 | ProductName | varchar(250) | Название товара (история) |
| 4 | Type | integer | 0 = Приход, 1 = Расход |
| 5 | Quantity | numeric(18,2) | Количество |
| 6 | Date | timestamp | Дата и время (UTC) |
| 7 | Comment | varchar(500) | Комментарий |

### Таблица «Builds» (Сборки ПК)

| № | Поле | Тип | Описание |
|---|------|-----|----------|
| 1 | Id | integer (PK) | Уникальный идентификатор |
| 2 | Name | varchar(250) | Название сборки |
| 3 | CreatedDate | timestamp | Дата создания |
| 4 | TotalPrice | numeric(18,2) | Себестоимость |
| 5 | ClientPrice | numeric(18,2) | Цена для клиента |
| 6 | ComponentsJson | text | Компоненты в формате JSON |

### Таблица «Settings» (Настройки)

| № | Поле | Тип | Описание |
|---|------|-----|----------|
| 1 | Id | integer (PK) | Всегда равен 1 |
| 2 | NextProductId | integer | Следующий ID товара |
| 3 | NextOperationId | integer | Следующий ID операции |

### Данные в PostgreSQL (pgAdmin)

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
