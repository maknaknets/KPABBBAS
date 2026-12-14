using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms.Integration;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;

namespace WpfApp1.Pages
{
    public partial class ReportPage : Page
    {
        private Chart chart;

        public ReportPage()
        {
            InitializeComponent();

            chart = new Chart();
            chart.ChartAreas.Add(new ChartArea("Main"));
            chart.Legends.Add(new Legend());
            chart.Series.Add(new Series("Данные") { IsValueShownAsLabel = true });
            WindowsFormsHost host = new WindowsFormsHost();
            host.Child = chart;
            ChartGrid.Children.Add(host);

            ComboBoxChart.ItemsSource = new SeriesChartType[]
            {
                SeriesChartType.Column,
                SeriesChartType.Bar,
                SeriesChartType.Pie,
                SeriesChartType.Doughnut,
                SeriesChartType.Line
            };
            ComboBoxChart.SelectedIndex = 0;

            Visibility exportVisibility = Helper.IsAdmin() ? Visibility.Visible : Visibility.Collapsed;
            ButtonExcel.Visibility = exportVisibility;
            ButtonWord.Visibility = exportVisibility;

            DatePickerFrom.SelectedDate = new DateTime(DateTime.Today.Year, 1, 1);
            DatePickerTo.SelectedDate = DateTime.Today;
        }

        private void Report_Changed(object sender, SelectionChangedEventArgs e)
        {
            UpdateReport();
        }

        private void Date_Changed(object sender, SelectionChangedEventArgs e)
        {
            UpdateReport();
        }

        private bool PeriodIsValid()
        {
            return DatePickerFrom.SelectedDate != null && DatePickerTo.SelectedDate != null &&
                   DatePickerFrom.SelectedDate.Value <= DatePickerTo.SelectedDate.Value;
        }

        private DataTable BuildReport(int kind, DateTime from, DateTime to)
        {
            return kind == 0 ? Reports.Revenue(from, to) : Reports.Fleet(from, to);
        }

        private void UpdateReport()
        {
            if (!IsInitialized || chart == null || ComboBoxChart.SelectedItem == null)
                return;

            if (!PeriodIsValid())
            {
                DataGridReport.ItemsSource = null;
                chart.Series[0].Points.Clear();
                TextBlockTotal.Text = "Укажите корректный период: дата начала не должна быть позже даты конца.";
                return;
            }

            int kind = ComboBoxReport.SelectedIndex;
            DateTime from = DatePickerFrom.SelectedDate.Value;
            DateTime to = DatePickerTo.SelectedDate.Value;
            DataTable table = BuildReport(kind, from, to);
            DataGridReport.ItemsSource = table.DefaultView;

            string labelColumn = kind == 0 ? "Тип груза" : "Транспорт";
            string valueColumn = kind == 0 ? "Сумма" : "Вес";
            Dictionary<string, int> sums = new Dictionary<string, int>();
            int total = 0;
            foreach (DataRow row in table.Rows)
            {
                string label = row[labelColumn].ToString();
                int value = (int)row[valueColumn];
                total += value;
                if (sums.ContainsKey(label))
                    sums[label] += value;
                else
                    sums[label] = value;
            }

            Series series = chart.Series[0];
            series.ChartType = (SeriesChartType)ComboBoxChart.SelectedItem;
            series.Points.Clear();
            foreach (KeyValuePair<string, int> pair in sums.Where(p => p.Value > 0))
                series.Points.AddXY(pair.Key, pair.Value);

            if (kind == 0)
                TextBlockTotal.Text = "Платежей: " + table.Rows.Count + ". Выручка за период: " + total + " руб. Диаграмма: выручка по типам грузов.";
            else
                TextBlockTotal.Text = "Автомобилей: " + table.Rows.Count + ". Перевезено: " + total + " кг. Диаграмма: вес перевезённых грузов по транспорту.";
        }

        private string ReportTitle(int kind, DateTime from, DateTime to)
        {
            string name = kind == 0 ? "Выручка" : "Загрузка автопарка";
            return name + " за период с " + from.ToString("dd.MM.yyyy") + " по " + to.ToString("dd.MM.yyyy");
        }

        private static void Put(Excel.Worksheet sheet, int row, int column, object value)
        {
            ((Excel.Range)sheet.Cells[row, column]).Value2 = value;
        }

        private void FillSheet(Excel.Worksheet sheet, string sheetName, string title, DataTable data)
        {
            sheet.Name = sheetName;
            int columns = data.Columns.Count;
            Put(sheet, 1, 1, title);
            ((Excel.Range)sheet.Cells[1, 1]).Font.Bold = true;

            for (int c = 0; c < columns; c++)
                Put(sheet, 2, c + 1, data.Columns[c].ColumnName);
            Excel.Range header = sheet.Range[sheet.Cells[2, 1], sheet.Cells[2, columns]];
            header.Font.Bold = true;
            header.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

            for (int r = 0; r < data.Rows.Count; r++)
            {
                for (int c = 0; c < columns; c++)
                    Put(sheet, r + 3, c + 1, data.Rows[r][c]);
            }

            int lastRow = data.Rows.Count + 2;
            int totalRow = lastRow + 1;
            Put(sheet, totalRow, 1, "ИТОГО:");
            for (int c = 0; c < columns; c++)
            {
                if (data.Columns[c].DataType == typeof(int))
                {
                    string letter = ((char)('A' + c)).ToString();
                    ((Excel.Range)sheet.Cells[totalRow, c + 1]).Formula = "=SUM(" + letter + "3:" + letter + lastRow + ")";
                }
            }
            Excel.Range totalRange = sheet.Range[sheet.Cells[totalRow, 1], sheet.Cells[totalRow, columns]];
            totalRange.Font.Bold = true;
            Excel.Range allRange = sheet.Range[sheet.Cells[2, 1], sheet.Cells[totalRow, columns]];
            allRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
            sheet.Columns.AutoFit();
        }

        private void ButtonExcel_Click(object sender, RoutedEventArgs e)
        {
            if (!PeriodIsValid())
            {
                Helper.Error("Укажите корректный период!");
                return;
            }
            try
            {
                DateTime from = DatePickerFrom.SelectedDate.Value;
                DateTime to = DatePickerTo.SelectedDate.Value;

                Excel.Application application = new Excel.Application();
                application.SheetsInNewWorkbook = 2;
                Excel.Workbook workbook = application.Workbooks.Add(Type.Missing);
                FillSheet((Excel.Worksheet)workbook.Worksheets[1], "Выручка", ReportTitle(0, from, to), BuildReport(0, from, to));
                FillSheet((Excel.Worksheet)workbook.Worksheets[2], "Загрузка автопарка", ReportTitle(1, from, to), BuildReport(1, from, to));

                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx");
                workbook.SaveAs(path);
                application.Visible = true;
                Helper.Info("Отчёт сохранён на рабочем столе:\n" + path);
            }
            catch (Exception ex)
            {
                Helper.Error("Не удалось выполнить экспорт в Excel. Проверьте, что Microsoft Excel установлен.\n" + ex.Message);
            }
        }

        private void WriteWord(Word.Document document, Word.Selection selection, string title, DataTable data)
        {
            selection.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
            selection.Font.Size = 16;
            selection.Font.Bold = 1;
            selection.TypeText(title);
            selection.TypeParagraph();

            selection.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
            selection.Font.Size = 11;
            selection.Font.Bold = 0;

            int columns = data.Columns.Count;
            Word.Table table = document.Tables.Add(selection.Range, data.Rows.Count + 2, columns);
            table.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
            table.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;

            for (int c = 0; c < columns; c++)
                table.Cell(1, c + 1).Range.Text = data.Columns[c].ColumnName;
            table.Rows[1].Range.Font.Bold = 1;

            for (int r = 0; r < data.Rows.Count; r++)
            {
                for (int c = 0; c < columns; c++)
                    table.Cell(r + 2, c + 1).Range.Text = data.Rows[r][c].ToString();
            }

            int lastRow = data.Rows.Count + 2;
            table.Cell(lastRow, 1).Range.Text = "ИТОГО:";
            for (int c = 0; c < columns; c++)
            {
                if (data.Columns[c].DataType == typeof(int))
                {
                    int sum = 0;
                    foreach (DataRow row in data.Rows)
                        sum += (int)row[c];
                    table.Cell(lastRow, c + 1).Range.Text = sum.ToString();
                }
            }
            table.Rows[lastRow].Range.Font.Bold = 1;

            selection.EndKey(Word.WdUnits.wdStory);
            selection.TypeParagraph();
        }

        private void ButtonWord_Click(object sender, RoutedEventArgs e)
        {
            if (!PeriodIsValid())
            {
                Helper.Error("Укажите корректный период!");
                return;
            }
            try
            {
                DateTime from = DatePickerFrom.SelectedDate.Value;
                DateTime to = DatePickerTo.SelectedDate.Value;

                Word.Application application = new Word.Application();
                Word.Document document = application.Documents.Add();
                Word.Selection selection = application.Selection;
                selection.Font.Name = "Times New Roman";

                WriteWord(document, selection, ReportTitle(0, from, to), BuildReport(0, from, to));
                selection.InsertBreak(Word.WdBreakType.wdPageBreak);
                WriteWord(document, selection, ReportTitle(1, from, to), BuildReport(1, from, to));

                foreach (Word.Section section in document.Sections)
                {
                    section.Footers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].PageNumbers.Add(Word.WdPageNumberAlignment.wdAlignPageNumberCenter);
                    section.Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary].Range.Text = DateTime.Now.ToString("dd.MM.yyyy");
                }

                string folder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string name = "Report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string docxPath = Path.Combine(folder, name + ".docx");
                string pdfPath = Path.Combine(folder, name + ".pdf");
                document.SaveAs2(docxPath);
                document.ExportAsFixedFormat(pdfPath, Word.WdExportFormat.wdExportFormatPDF);
                application.Visible = true;
                Helper.Info("Отчёты сохранены на рабочем столе:\n" + docxPath + "\n" + pdfPath);
            }
            catch (Exception ex)
            {
                Helper.Error("Не удалось выполнить экспорт в Word. Проверьте, что Microsoft Word установлен.\n" + ex.Message);
            }
        }
    }
}
