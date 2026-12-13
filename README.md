## 📸 Фотоотчёт

Полный фотоотчёт о работе программы находится в папке [`Docs/Screenshots/`](./Docs/Screenshots/).

### 🖥️ Интерфейс программы

| № | Скриншот | Описание |
|---|----------|----------|
| 1 | ![Главное окно]((https://raw.githubusercontent.com/malchikcobanchik-crypto/WpfAppWarehouseAccounting1-v2/master/Docs/Screenshots/01_main_window.png)) | Главное окно со списком товаров и статистикой |
| 2 | ![Добавление товара](./Docs/Screenshots/02_add_product.png) | Диалог добавления нового товара |
| 3 | ![Приход](./Docs/Screenshots/03_operation_incoming.png) | Регистрация операции прихода |
| 4 | ![Расход](./Docs/Screenshots/03_operation_outgoing.png) | Регистрация операции расхода |
| 5 | ![Конфигуратор](./Docs/Screenshots/04_configurator.png) | Конфигуратор сборки ПК |
| 6 | ![Мои сборки](./Docs/Screenshots/05_saved_builds.png) | Список сохранённых сборок |
| 7 | ![Сборка на склад](./Docs/Screenshots/06_add_to_warehouse.png) | Добавление готовой сборки на склад |
| 8 | ![Документы](./Docs/Screenshots/07_create_warranty_documents.png) | Генерация накладной и гарантии |
| 9 | ![Категории](./Docs/Screenshots/08_create_delete_edit_category.png) | Управление категориями товаров |
| 10 | ![Резервная копия](./Docs/Screenshots/09_create_backup.png) | Создание бэкапа данных |
| 11 | ![Отмена операции](./Docs/Screenshots/10_undo_changes.png) | Отмена последней операции (Ctrl+Z) |
| 12 | ![Товары к заказу](./Docs/Screenshots/11_for_order.png) | Список товаров с критическим остатком |

### 🧪 Тестирование и база данных

| № | Скриншот | Описание |
|---|----------|----------|
| 13 | ![Результаты тестов](./Docs/Screenshots/12_test_result.png) | 27 юнит-тестов — все зелёные ✅ |
| 14 | ![Таблицы pgAdmin](./Docs/Screenshots/13_PG_Admin_tables.png) | Данные в PostgreSQL через pgAdmin |
| 15 | ![ER-диаграмма](./Docs/Screenshots/14_er_diagram_sql.png) | Схема базы данных warehouse_pc |

### 🗄️ Схема базы данных

![ER-диаграмма](./Docs/Screenshots/14_er_diagram_sql.png)

*ER-диаграмма построена в pgAdmin 4. Видны 6 таблиц (Products, Operations, Categories, Builds, Settings, \_\_EFMigrationsHistory) и связь Products → Operations через внешний ключ ProductId.*
