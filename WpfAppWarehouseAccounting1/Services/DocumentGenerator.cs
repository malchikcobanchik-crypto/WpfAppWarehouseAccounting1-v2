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
    public class DocumentGenerator
    {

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

        private string GetMonthName(int month)
        {
            string[] months = { "", "января", "февраля", "марта", "апреля", "мая", "июня",
                "июля", "августа", "сентября", "октября", "ноября", "декабря" };
            return months[month];
        }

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

      
            if (remaining >= 1000000)
            {
                int count = remaining / 1000000;
                remaining %= 1000000;
                result.Append(GetThreeDigits(count, ones, onesFemale, tens, hundreds, false));
                result.Append(" ").Append(GetPluralForm(count, millionsForms)).Append(" ");
            }

            if (remaining >= 1000)
            {
                int count = remaining / 1000;
                remaining %= 1000;
                result.Append(GetThreeDigits(count, ones, onesFemale, tens, hundreds, true));
                result.Append(" ").Append(GetPluralForm(count, thousandsForms)).Append(" ");
            }

       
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