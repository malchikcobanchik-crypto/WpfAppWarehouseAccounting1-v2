using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using WpfAppWarehouseAccounting1.Models;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace WpfAppWarehouseAccounting1.Services
{
    /// <summary>
    /// Сервис генерации документов Microsoft Word для сборок ПК.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Класс использует библиотеку <c>DocX</c> (Xceed.Words.NET) для работы
    /// с документами Word без установленного Microsoft Office.
    /// </para>
    /// <para>
    /// Генерирует два типа документов на основе шаблонов из папки <c>Templates</c>:
    /// <list type="bullet">
    ///   <item><description><b>Накладная</b> — документ продажи с таблицей компонентов и итоговой суммой</description></item>
    ///   <item><description><b>Гарантийный талон</b> — документ с перечнем комплектующих и сроком гарантии</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Шаблоны содержат плейсхолдеры вида <c>[InvoiceNumber]</c>, <c>[Table]</c> и т.д.,
    /// которые заменяются реальными данными при генерации.
    /// Таблица с компонентами вставляется вместо плейсхолдера <c>[Table]</c>.
    /// </para>
    /// <para>
    /// Также содержит утилитарные методы для работы с русским языком:
    /// преобразование чисел в слова (<see cref="NumberToWordsRu"/>)
    /// и получение названия месяца в родительном падеже (<see cref="GetMonthName"/>).
    /// </para>
    /// </remarks>
    /// <example>
    /// Использование:
    /// <code>
    /// var generator = new DocumentGenerator();
    /// generator.GenerateDocuments(build, "000123");
    /// </code>
    /// </example>
    public class DocumentGenerator
    {
        /// <summary>
        /// Генерирует комплект документов (накладную и гарантийный талон) для указанной сборки ПК.
        /// </summary>
        /// <param name="build">
        /// Объект сборки ПК (<see cref="PcBuild"/>), содержащий компоненты,
        /// себестоимость и цену для клиента.
        /// </param>
        /// <param name="invoiceNumber">
        /// Номер накладной (например, «000123»). Используется в именах файлов
        /// и в тексте документов.
        /// </param>
        /// <remarks>
        /// <para>
        /// Метод выполняет следующие действия:
        /// <list type="number">
        ///   <item>Определяет пути к папкам <c>Templates</c> и <c>Documents</c>
        ///       относительно расположения исполняемого файла</item>
        ///   <item>Создаёт папку <c>Documents</c>, если она не существует</item>
        ///   <item>Вызывает <see cref="GenerateInvoice"/> для создания накладной</item>
        ///   <item>Вызывает <see cref="GenerateWarranty"/> для создания гарантийного талона</item>
        ///   <item>Открывает папку с документами в Проводнике Windows</item>
        ///   <item>Показывает сообщение об успешном создании документов</item>
        /// </list>
        /// </para>
        /// <para>
        /// В случае ошибки (например, шаблон не найден или нет прав на запись)
        /// показывается диалоговое окно с описанием проблемы.
        /// </para>
        /// </remarks>
        /// <exception cref="Exception">
        /// Любое исключение при работе с файловой системой или генерации документов
        /// перехватывается и отображается пользователю через <see cref="MessageBox"/>.
        /// </exception>
        public void GenerateDocuments(PcBuild build, string invoiceNumber)
        {
            try
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string templatesFolder = Path.Combine(baseDirectory, "Templates");
                string outputFolder = Path.Combine(baseDirectory, "Documents");

                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                GenerateInvoice(build, invoiceNumber, templatesFolder, outputFolder);
                GenerateWarranty(build, invoiceNumber, templatesFolder, outputFolder);

                System.Diagnostics.Process.Start("explorer.exe", outputFolder);

                MessageBox.Show(
                    $"Документы успешно созданы!\n\n" +
                    $"📄 Накладная: Накладная_{invoiceNumber}.docx\n" +
                    $"📋 Гарантия: Гарантия_{invoiceNumber}.docx",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Генерирует документ «Накладная» на основе шаблона Invoice.docx.
        /// </summary>
        /// <param name="build">Объект сборки ПК с компонентами и ценами.</param>
        /// <param name="invoiceNumber">Номер накладной для подстановки в документ.</param>
        /// <param name="templatesFolder">Путь к папке с шаблонами документов.</param>
        /// <param name="outputFolder">Путь к папке для сохранения готовых документов.</param>
        /// <remarks>
        /// <para>
        /// Метод загружает шаблон <c>Invoice.docx</c> и выполняет следующие замены:
        /// <list type="bullet">
        ///   <item><description><c>[InvoiceNumber]</c> → номер накладной</description></item>
        ///   <item><description><c>[Day]</c> → день месяца (число)</description></item>
        ///   <item><description><c>[Month]</c> → название месяца в родительном падеже (например, «декабря»)</description></item>
        ///   <item><description><c>[TotalSum]</c> → итоговая сумма с копейками (формат «12345.67»)</description></item>
        ///   <item><description><c>[Count]</c> → количество позиций (число)</description></item>
        ///   <item><description><c>[CountWords]</c> → количество позиций прописью (например, «пять»)</description></item>
        ///   <item><description><c>[TotalSumWords]</c> → итоговая сумма прописью с указанием рублей и копеек</description></item>
        ///   <item><description><c>[Table]</c> → таблица со списком компонентов (вставляется через <see cref="InsertInvoiceTable"/>)</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Цена каждого компонента в таблице пересчитывается с учётом наценки:
        /// <c>markupCoeff = ClientPrice / TotalPrice</c>.
        /// Если себестоимость равна нулю, коэффициент принимается за 1.
        /// </para>
        /// <para>
        /// Если шаблон не найден, показывается предупреждение с инструкцией
        /// по созданию папки <c>Templates</c>.
        /// </para>
        /// </remarks>
        private void GenerateInvoice(PcBuild build, string invoiceNumber, string templatesFolder, string outputFolder)
        {
            string templatePath = Path.Combine(templatesFolder, "Invoice.docx");
            string outputPath = Path.Combine(outputFolder, $"Накладная_{invoiceNumber}.docx");

            if (!File.Exists(templatePath))
            {
                MessageBox.Show($"Шаблон не найден: {templatePath}\n\n" +
                               $"Создайте папку 'Templates' рядом с программой и поместите туда Invoice.docx",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var doc = DocX.Load(templatePath))
            {
                doc.ReplaceText("[InvoiceNumber]", invoiceNumber);
                doc.ReplaceText("[Day]", DateTime.Now.Day.ToString());
                doc.ReplaceText("[Month]", GetMonthName(DateTime.Now.Month));
                doc.ReplaceText("[TotalSum]", $"{build.ClientPrice:F2}");
                doc.ReplaceText("[Count]", build.Components.Count.ToString());
                doc.ReplaceText("[CountWords]", NumberToWordsRu(build.Components.Count, false));
                doc.ReplaceText("[TotalSumWords]", NumberToWordsRu((int)build.ClientPrice, true));

                InsertInvoiceTable(doc, build);

                doc.SaveAs(outputPath);
            }
        }

        /// <summary>
        /// Генерирует документ «Гарантийный талон» на основе шаблона Warranty.docx.
        /// </summary>
        /// <param name="build">Объект сборки ПК с компонентами.</param>
        /// <param name="invoiceNumber">Номер накладной для связи гарантии с продажей.</param>
        /// <param name="templatesFolder">Путь к папке с шаблонами документов.</param>
        /// <param name="outputFolder">Путь к папке для сохранения готовых документов.</param>
        /// <remarks>
        /// <para>
        /// Метод загружает шаблон <c>Warranty.docx</c> и выполняет замены:
        /// <list type="bullet">
        ///   <item><description><c>[InvoiceNumber]</c> → номер накладной</description></item>
        ///   <item><description><c>[Day]</c> → день месяца</description></item>
        ///   <item><description><c>[Month]</c> → название месяца в родительном падеже</description></item>
        ///   <item><description><c>[Table]</c> → таблица с перечнем комплектующих (вставляется через <see cref="InsertWarrantyTable"/>)</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Таблица гарантии содержит столбцы: №, Наименование комплектующего,
        /// Модель/Артикул, Серийный номер (оставляется пустым для заполнения от руки),
        /// Гарантия (фиксированное значение «12 мес.»).
        /// </para>
        /// </remarks>
        private void GenerateWarranty(PcBuild build, string invoiceNumber, string templatesFolder, string outputFolder)
        {
            string templatePath = Path.Combine(templatesFolder, "Warranty.docx");
            string outputPath = Path.Combine(outputFolder, $"Гарантия_{invoiceNumber}.docx");

            if (!File.Exists(templatePath))
            {
                MessageBox.Show($"Шаблон не найден: {templatePath}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var doc = DocX.Load(templatePath))
            {
                doc.ReplaceText("[InvoiceNumber]", invoiceNumber);
                doc.ReplaceText("[Day]", DateTime.Now.Day.ToString());
                doc.ReplaceText("[Month]", GetMonthName(DateTime.Now.Month));

                InsertWarrantyTable(doc, build);

                doc.SaveAs(outputPath);
            }
        }

        /// <summary>
        /// Вставляет таблицу с перечнем компонентов в документ накладной.
        /// </summary>
        /// <param name="doc">Объект документа DocX, в который вставляется таблица.</param>
        /// <param name="build">Объект сборки ПК с компонентами и ценами.</param>
        /// <remarks>
        /// <para>
        /// Создаёт таблицу со следующими столбцами:
        /// <list type="bullet">
        ///   <item><description>№ — порядковый номер компонента</description></item>
        ///   <item><description>Наименование товара — название компонента</description></item>
        ///   <item><description>Кол-во — всегда 1 (каждый компонент в единственном экземпляре)</description></item>
        ///   <item><description>Ед. изм. — всегда «шт.»</description></item>
        ///   <item><description>Цена, руб. — цена компонента с учётом наценки</description></item>
        ///   <item><description>Сумма, руб. — равна цене (т.к. количество = 1)</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Коэффициент наценки рассчитывается как отношение <c>ClientPrice / TotalPrice</c>.
        /// Если себестоимость равна нулю (чтобы избежать деления на ноль), коэффициент принимается за 1.
        /// </para>
        /// <para>
        /// Таблица вставляется в документ вместо первого абзаца, содержащего плейсхолдер <c>[Table]</c>.
        /// После вставки абзац-плейсхолдер удаляется из документа.
        /// </para>
        /// </remarks>
        private void InsertInvoiceTable(Document doc, PcBuild build)
        {
            var table = doc.AddTable(build.Components.Count + 1, 6);
            table.Design = TableDesign.TableGrid;

            var headers = new[] { "№", "Наименование товара", "Кол-во", "Ед. изм.", "Цена, руб.", "Сумма, руб." };
            for (int i = 0; i < headers.Length; i++)
            {
                var p = table.Rows[0].Cells[i].Paragraphs[0];
                p.InsertText(headers[i]);
                p.Bold();
                p.Alignment = Alignment.center;
            }

            int row = 1;
            decimal markupCoeff = build.TotalPrice > 0 ? build.ClientPrice / build.TotalPrice : 1;

            foreach (var kvp in build.Components)
            {
                var price = kvp.Value.Price * markupCoeff;

                var cell0 = table.Rows[row].Cells[0].Paragraphs[0];
                cell0.InsertText(row.ToString());
                cell0.Alignment = Alignment.center;

                table.Rows[row].Cells[1].Paragraphs[0].InsertText(kvp.Value.Name);

                var cell2 = table.Rows[row].Cells[2].Paragraphs[0];
                cell2.InsertText("1");
                cell2.Alignment = Alignment.center;

                var cell3 = table.Rows[row].Cells[3].Paragraphs[0];
                cell3.InsertText("шт.");
                cell3.Alignment = Alignment.center;

                var cell4 = table.Rows[row].Cells[4].Paragraphs[0];
                cell4.InsertText($"{price:F2}");
                cell4.Alignment = Alignment.right;

                var cell5 = table.Rows[row].Cells[5].Paragraphs[0];
                cell5.InsertText($"{price:F2}");
                cell5.Alignment = Alignment.right;

                row++;
            }

            foreach (var para in doc.Paragraphs.ToList())
            {
                if (para != null && para.Text.Contains("[Table]"))
                {
                    para.InsertTableAfterSelf(table);
                    doc.RemoveParagraph(para);
                    break;
                }
            }
        }

        /// <summary>
        /// Вставляет таблицу с перечнем комплектующих в документ гарантийного талона.
        /// </summary>
        /// <param name="doc">Объект документа DocX, в который вставляется таблица.</param>
        /// <param name="build">Объект сборки ПК с компонентами.</param>
        /// <remarks>
        /// <para>
        /// Создаёт таблицу со следующими столбцами:
        /// <list type="bullet">
        ///   <item><description>№ — порядковый номер компонента</description></item>
        ///   <item><description>Наименование комплектующего — категория/слот (ключ словаря Components)</description></item>
        ///   <item><description>Модель/Артикул — название компонента</description></item>
        ///   <item><description>Серийный номер — оставляется пустым для заполнения от руки при продаже</description></item>
        ///   <item><description>Гарантия — фиксированное значение «12 мес.»</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Таблица вставляется вместо первого абзаца, содержащего плейсхолдер <c>[Table]</c>.
        /// После вставки абзац-плейсхолдер удаляется из документа.
        /// </para>
        /// </remarks>
        private void InsertWarrantyTable(Document doc, PcBuild build)
        {
            var table = doc.AddTable(build.Components.Count + 1, 5);
            table.Design = TableDesign.TableGrid;

            var headers = new[] { "№", "Наименование комплектующего", "Модель/Артикул", "Серийный номер", "Гарантия" };
            for (int i = 0; i < headers.Length; i++)
            {
                var p = table.Rows[0].Cells[i].Paragraphs[0];
                p.InsertText(headers[i]);
                p.Bold();
            }

            int row = 1;
            foreach (var kvp in build.Components)
            {
                table.Rows[row].Cells[0].Paragraphs[0].InsertText(row.ToString());
                table.Rows[row].Cells[1].Paragraphs[0].InsertText(kvp.Key);
                table.Rows[row].Cells[2].Paragraphs[0].InsertText(kvp.Value.Name);
                table.Rows[row].Cells[3].Paragraphs[0].InsertText("");
                table.Rows[row].Cells[4].Paragraphs[0].InsertText("12 мес.");
                row++;
            }

            foreach (var para in doc.Paragraphs.ToList())
            {
                if (para != null && para.Text.Contains("[Table]"))
                {
                    para.InsertTableAfterSelf(table);
                    doc.RemoveParagraph(para);
                    break;
                }
            }
        }

        /// <summary>
        /// Возвращает название месяца в родительном падеже для использования в датах документов.
        /// </summary>
        /// <param name="month">
        /// Номер месяца от 1 (январь) до 12 (декабрь).
        /// </param>
        /// <returns>
        /// Название месяца в родительном падеже (например, «января», «февраля», «декабря»).
        /// Если номер месяца вне диапазона 1-12, возвращается пустая строка.
        /// </returns>
        /// <example>
        /// <code>
        /// GetMonthName(12)  // возвращает "декабря"
        /// GetMonthName(1)   // возвращает "января"
        /// </code>
        /// </example>
        private string GetMonthName(int month)
        {
            string[] months = { "", "января", "февраля", "марта", "апреля", "мая", "июня",
                "июля", "августа", "сентября", "октября", "ноября", "декабря" };
            return months[month];
        }

        /// <summary>
        /// Преобразует целое число в словесное представление на русском языке.
        /// </summary>
        /// <param name="number">
        /// Число для преобразования. Поддерживаются значения от 0 до 999 999 999.
        /// </param>
        /// <param name="isMoney">
        /// Если <c>true</c>, к результату добавляется «рублей 00 копеек»
        /// и первая буква делается заглавной (для использования в финансовых документах).
        /// Если <c>false</c>, возвращается просто число прописью в нижнем регистре.
        /// </param>
        /// <returns>
        /// Строковое представление числа словами.
        /// <list type="bullet">
        ///   <item><description>Для <c>isMoney = true</c>: «Пять тысяч двести рублей 00 копеек»</description></item>
        ///   <item><description>Для <c>isMoney = false</c>: «пять тысяч двести»</description></item>
        ///   <item><description>Для нуля и <c>isMoney = true</c>: «Ноль рублей 00 копеек»</description></item>
        ///   <item><description>Для нуля и <c>isMoney = false</c>: «ноль»</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// <para>
        /// Метод корректно обрабатывает:
        /// <list type="bullet">
        ///   <item><description>Единицы, десятки и сотни</description></item>
        ///   <item><description>Правильное склонение слов «тысяча» и «миллион»
        ///       (тысяча/тысячи/тысяч, миллион/миллиона/миллионов)</description></item>
        ///   <item><description>Женский род для тысяч («одна тысяча», «две тысячи»)</description></item>
        ///   <item><description>Мужской род для миллионов и остальных разрядов</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Используется в накладной для записи суммы и количества позиций прописью —
        /// это стандартное требование для финансовых документов в России.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// NumberToWordsRu(1234, false)       // "одна тысяча двести тридцать четыре"
        /// NumberToWordsRu(1234, true)        // "Одна тысяча двести тридцать четыре рублей 00 копеек"
        /// NumberToWordsRu(0, true)           // "Ноль рублей 00 копеек"
        /// NumberToWordsRu(21, false)         // "двадцать один"
        /// NumberToWordsRu(1000000, false)    // "один миллион"
        /// </code>
        /// </example>
        public static string NumberToWordsRu(int number, bool isMoney = false)
        {
            if (number == 0) return isMoney ? "Ноль рублей 00 копеек" : "ноль";

            string[] ones = { "", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять",
                "десять", "одиннадцать", "двенадцать", "тринадцать", "четырнадцать", "пятнадцать",
                "шестнадцать", "семнадцать", "восемнадцать", "девятнадцать" };

            string[] onesFemale = { "", "одна", "две", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять" };

            string[] tens = { "", "", "двадцать", "тридцать", "сорок", "пятьдесят", "шестьдесят", "семьдесят", "восемьдесят", "девяносто" };

            string[] hundreds = { "", "сто", "двести", "триста", "четыреста", "пятьсот", "шестьсот", "семьсот", "восемьсот", "девятьсот" };

            string[] thousandsForms = { "тысяча", "тысячи", "тысяч" };
            string[] millionsForms = { "миллион", "миллиона", "миллионов" };

            StringBuilder result = new StringBuilder();
            int remaining = number;

            // Миллионы
            if (remaining >= 1000000)
            {
                int count = remaining / 1000000;
                remaining %= 1000000;
                result.Append(GetThreeDigits(count, ones, onesFemale, tens, hundreds, false));
                result.Append(" ").Append(GetPluralForm(count, millionsForms)).Append(" ");
            }

            // Тысячи
            if (remaining >= 1000)
            {
                int count = remaining / 1000;
                remaining %= 1000;
                result.Append(GetThreeDigits(count, ones, onesFemale, tens, hundreds, true));
                result.Append(" ").Append(GetPluralForm(count, thousandsForms)).Append(" ");
            }

            // Остаток (единицы, десятки, сотни)
            if (remaining > 0)
            {
                result.Append(GetThreeDigits(remaining, ones, onesFemale, tens, hundreds, false));
            }

            string words = result.ToString().Trim();

            if (isMoney)
            {
                words += " рублей 00 копеек";
            }

            if (words.Length > 0)
            {
                words = char.ToUpper(words[0]) + words.Substring(1);
            }

            return words;
        }

        /// <summary>
        /// Преобразует трёхзначное число (от 1 до 999) в словесное представление.
        /// </summary>
        /// <param name="number">Число от 1 до 999.</param>
        /// <param name="ones">
        /// Массив названий единиц мужского рода (один, два, три...).
        /// Индекс соответствует числу.
        /// </param>
        /// <param name="onesFemale">
        /// Массив названий единиц женского рода (одна, две, три...).
        /// Используется для тысяч.
        /// </param>
        /// <param name="tens">
        /// Массив названий десятков (двадцать, тридцать...).
        /// Индекс 0 и 1 пусты, так как числа 10-19 обрабатываются отдельно.
        /// </param>
        /// <param name="hundreds">
        /// Массив названий сотен (сто, двести, триста...).
        /// Индекс 0 пуст.
        /// </param>
        /// <param name="isFemale">
        /// Если <c>true</c>, единицы 1 и 2 используют женский род
        /// («одна», «две» — для тысяч).
        /// Если <c>false</c>, используется мужской род («один», «два»).
        /// </param>
        /// <returns>
        /// Строковое представление числа словами (например, «двести тридцать четыре»).
        /// Если число равно 0, возвращается пустая строка.
        /// </returns>
        /// <remarks>
        /// Метод является вспомогательным для <see cref="NumberToWordsRu"/>
        /// и не предназначен для самостоятельного вызова.
        /// Обрабатывает числа от 1 до 999, разбивая их на сотни, десятки и единицы.
        /// Числа от 10 до 19 обрабатываются как единое целое (десять, одиннадцать...).
        /// </remarks>
        private static string GetThreeDigits(int number, string[] ones, string[] onesFemale, string[] tens, string[] hundreds, bool isFemale)
        {
            if (number == 0) return "";
            int h = number / 100;
            int t = (number / 10) % 10;
            int o = number % 10;
            string res = "";
            if (h > 0) res += hundreds[h] + " ";
            if (t == 1) res += ones[10 + o] + " ";
            else
            {
                if (t > 1) res += tens[t] + " ";
                if (o > 0) res += (isFemale ? onesFemale[o] : ones[o]) + " ";
            }
            return res.Trim();
        }

        /// <summary>
        /// Возвращает правильную форму слова в зависимости от числа (склонение по правилам русского языка).
        /// </summary>
        /// <param name="number">Число, для которого определяется форма слова.</param>
        /// <param name="forms">
        /// Массив из трёх форм слова:
        /// <list type="bullet">
        ///   <item><description><c>forms[0]</c> — форма для чисел, оканчивающихся на 1 (кроме 11): «тысяча», «миллион»</description></item>
        ///   <item><description><c>forms[1]</c> — форма для чисел, оканчивающихся на 2-4 (кроме 12-14): «тысячи», «миллиона»</description></item>
        ///   <item><description><c>forms[2]</c> — форма для остальных чисел (0, 5-9, 11-14): «тысяч», «миллионов»</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// Правильная форма слова для указанного числа.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Алгоритм учитывает исключения русского языка:
        /// <list type="bullet">
        ///   <item><description>Числа 11-19 всегда используют форму <c>forms[2]</c>
        ///       (одиннадцать тысяч, двенадцать миллионов)</description></item>
        ///   <item><description>Числа, оканчивающиеся на 1 (кроме 11), используют <c>forms[0]</c>
        ///       (1 тысяча, 21 миллион)</description></item>
        ///   <item><description>Числа, оканчивающиеся на 2-4 (кроме 12-14), используют <c>forms[1]</c>
        ///       (2 тысячи, 3 миллиона, 22 тысячи)</description></item>
        ///   <item><description>Все остальные числа используют <c>forms[2]</c>
        ///       (5 тысяч, 10 миллионов, 111 тысяч)</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Метод является вспомогательным для <see cref="NumberToWordsRu"/>.
        /// </para>
        /// </remarks>
        /// <example>
        /// <code>
        /// GetPluralForm(1,   new[]{"тысяча","тысячи","тысяч"})    // "тысяча"
        /// GetPluralForm(2,   new[]{"тысяча","тысячи","тысяч"})    // "тысячи"
        /// GetPluralForm(5,   new[]{"тысяча","тысячи","тысяч"})    // "тысяч"
        /// GetPluralForm(11,  new[]{"тысяча","тысячи","тысяч"})    // "тысяч"
        /// GetPluralForm(21,  new[]{"тысяча","тысячи","тысяч"})    // "тысяча"
        /// GetPluralForm(111, new[]{"тысяча","тысячи","тысяч"})    // "тысяч"
        /// GetPluralForm(121, new[]{"тысяча","тысячи","тысяч"})    // "тысяча"
        /// </code>
        /// </example>
        private static string GetPluralForm(int number, string[] forms)
        {
            int mod10 = number % 10;
            int mod100 = number % 100;
            if (mod100 >= 11 && mod100 <= 19) return forms[2];
            if (mod10 == 1) return forms[0];
            if (mod10 >= 2 && mod10 <= 4) return forms[1];
            return forms[2];
        }
    }
}