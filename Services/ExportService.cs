using System;
using System.Data;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace SportEventsApp.Services
{
    public class ExportService
    {
        public ExportService()
        {
            // Лицензия для EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public void ExportToExcel(DataTable data, string fileName)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add(fileName);

                    // Заголовки
                    for (int i = 0; i < data.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = data.Columns[i].ColumnName;
                        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(52, 73, 94));
                        worksheet.Cells[1, i + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    }

                    // Данные
                    for (int i = 0; i < data.Rows.Count; i++)
                    {
                        for (int j = 0; j < data.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1].Value = data.Rows[i][j]?.ToString();
                        }
                    }

                    // Автоширина
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    var saveDialog = new SaveFileDialog
                    {
                        Filter = "Excel Files|*.xlsx",
                        FileName = $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    };

                    if (saveDialog.ShowDialog() == true)
                    {
                        File.WriteAllBytes(saveDialog.FileName, package.GetAsByteArray());
                        MessageBox.Show($"Файл успешно сохранен:\n{saveDialog.FileName}", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта в Excel: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void ExportToWord(DataTable data, string title)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Word Documents|*.docx",
                    FileName = $"{title}_{DateTime.Now:yyyyMMdd_HHmmss}.docx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    using (var document = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(saveDialog.FileName, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
                    {
                        var mainPart = document.AddMainDocumentPart();
                        mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
                        var body = mainPart.Document.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Body());

                        // Заголовок
                        var heading = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                        var headingRun = new DocumentFormat.OpenXml.Wordprocessing.Run();
                        headingRun.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text(title));
                        headingRun.RunProperties = new DocumentFormat.OpenXml.Wordprocessing.RunProperties();
                        headingRun.RunProperties.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Bold());
                        headingRun.RunProperties.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.FontSize { Val = "32" });
                        heading.AppendChild(headingRun);
                        body.AppendChild(heading);

                        body.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Paragraph());

                        // Дата
                        var datePara = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                        var dateRun = new DocumentFormat.OpenXml.Wordprocessing.Run();
                        dateRun.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                        datePara.AppendChild(dateRun);
                        body.AppendChild(datePara);

                        body.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Paragraph());

                        // Таблица
                        var table = new DocumentFormat.OpenXml.Wordprocessing.Table();

                        var tableProperties = new DocumentFormat.OpenXml.Wordprocessing.TableProperties(
                            new DocumentFormat.OpenXml.Wordprocessing.TableBorders(
                                new DocumentFormat.OpenXml.Wordprocessing.TopBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 1 },
                                new DocumentFormat.OpenXml.Wordprocessing.BottomBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 1 },
                                new DocumentFormat.OpenXml.Wordprocessing.LeftBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 1 },
                                new DocumentFormat.OpenXml.Wordprocessing.RightBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 1 },
                                new DocumentFormat.OpenXml.Wordprocessing.InsideHorizontalBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 1 },
                                new DocumentFormat.OpenXml.Wordprocessing.InsideVerticalBorder { Val = DocumentFormat.OpenXml.Wordprocessing.BorderValues.Single, Size = 1 }
                            )
                        );
                        table.AppendChild(tableProperties);

                        // Заголовки
                        var headerRow = new DocumentFormat.OpenXml.Wordprocessing.TableRow();
                        foreach (DataColumn column in data.Columns)
                        {
                            var cell = new DocumentFormat.OpenXml.Wordprocessing.TableCell();
                            var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                            var run = new DocumentFormat.OpenXml.Wordprocessing.Run();
                            run.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text(column.ColumnName));
                            run.RunProperties = new DocumentFormat.OpenXml.Wordprocessing.RunProperties();
                            run.RunProperties.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Bold());
                            paragraph.AppendChild(run);
                            cell.AppendChild(paragraph);
                            cell.TableCellProperties = new DocumentFormat.OpenXml.Wordprocessing.TableCellProperties();
                            headerRow.AppendChild(cell);
                        }
                        table.AppendChild(headerRow);

                        // Данные
                        foreach (DataRow row in data.Rows)
                        {
                            var dataRow = new DocumentFormat.OpenXml.Wordprocessing.TableRow();
                            for (int i = 0; i < data.Columns.Count; i++)
                            {
                                var cell = new DocumentFormat.OpenXml.Wordprocessing.TableCell();
                                var paragraph = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                                var run = new DocumentFormat.OpenXml.Wordprocessing.Run();
                                run.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text(row[i]?.ToString() ?? ""));
                                paragraph.AppendChild(run);
                                cell.AppendChild(paragraph);
                                dataRow.AppendChild(cell);
                            }
                            table.AppendChild(dataRow);
                        }

                        body.AppendChild(table);

                        // Подвал
                        var footerPara = new DocumentFormat.OpenXml.Wordprocessing.Paragraph();
                        var footerRun = new DocumentFormat.OpenXml.Wordprocessing.Run();
                        footerRun.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Text($"\nВсего записей: {data.Rows.Count}"));
                        footerPara.AppendChild(footerRun);
                        body.AppendChild(footerPara);
                    }

                    MessageBox.Show($"Файл успешно сохранен:\n{saveDialog.FileName}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта в Word: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void ExportMultipleToExcel(DataTable[] tables, string[] sheetNames, string fileName)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    for (int i = 0; i < tables.Length; i++)
                    {
                        if (tables[i] != null && tables[i].Rows.Count > 0)
                        {
                            var worksheet = package.Workbook.Worksheets.Add(sheetNames[i]);

                            // Заголовки
                            for (int j = 0; j < tables[i].Columns.Count; j++)
                            {
                                worksheet.Cells[1, j + 1].Value = tables[i].Columns[j].ColumnName;
                                worksheet.Cells[1, j + 1].Style.Font.Bold = true;
                                worksheet.Cells[1, j + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                worksheet.Cells[1, j + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(52, 73, 94));
                                worksheet.Cells[1, j + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                            }

                            // Данные
                            for (int j = 0; j < tables[i].Rows.Count; j++)
                            {
                                for (int k = 0; k < tables[i].Columns.Count; k++)
                                {
                                    worksheet.Cells[j + 2, k + 1].Value = tables[i].Rows[j][k]?.ToString();
                                }
                            }

                            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
                        }
                    }

                    var saveDialog = new SaveFileDialog
                    {
                        Filter = "Excel Files|*.xlsx",
                        FileName = $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                    };

                    if (saveDialog.ShowDialog() == true)
                    {
                        File.WriteAllBytes(saveDialog.FileName, package.GetAsByteArray());
                        MessageBox.Show($"Файл успешно сохранен:\n{saveDialog.FileName}", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}