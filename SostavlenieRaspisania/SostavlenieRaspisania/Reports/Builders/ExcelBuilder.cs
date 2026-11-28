using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;

namespace ProjectSchedule.Reports.Builders;

public class ExcelBuilder
{
    private readonly List<Row> _rows = new();

    public void AddTitle(string text)
    {
        var row = new Row();
        var cell = new Cell { DataType = CellValues.String, CellValue = new CellValue(text) };
        cell.StyleIndex = 1;
        row.Append(cell);
        _rows.Add(row);
        _rows.Add(new Row());
    }

    public void AddText(string text)
    {
        var row = new Row();
        var cell = new Cell { DataType = CellValues.String, CellValue = new CellValue(text) };
        row.Append(cell);
        _rows.Add(row);
    }

    public void AddTable<T>(IEnumerable<T> data, string[] headers, string[] propertyNames, string totalLabel = "Итого")
    {
        AddTable(data, headers, propertyNames, totalLabel, null);
    }

    public void AddTable<T>(IEnumerable<T> data, string[] headers, string[] propertyNames, string totalLabel, object[] totalValues)
    {
        if (headers.Length != propertyNames.Length)
            throw new ArgumentException("Количество заголовков не совпадает с количеством свойств.");

        // Заголовки (с использованием .Select())
        var headerRow = new Row();
        var headerCells = headers.Select(h =>
        {
            var cell = new Cell { DataType = CellValues.String, CellValue = new CellValue(h) };
            cell.StyleIndex = 2;
            return cell;
        });
        headerRow.Append(headerCells);
        _rows.Add(headerRow);

        // Данные
        foreach (var item in data)
        {
            var row = new Row();
            var dataCells = propertyNames.Select(propName =>
            {
                var propValue = item.GetType().GetProperty(propName)?.GetValue(item, null);
                var cell = new Cell();
                if (propValue is int || propValue is double || propValue is decimal)
                {
                    cell.DataType = CellValues.Number;
                    cell.CellValue = new CellValue(propValue.ToString());
                }
                else
                {
                    cell.DataType = CellValues.String;
                    cell.CellValue = new CellValue(propValue?.ToString() ?? "");
                }
                cell.StyleIndex = 3;
                return cell;
            });
            row.Append(dataCells);
            _rows.Add(row);
        }

        // Строка "Итого" (с использованием .Skip())
        if (data.Any())
        {
            var totalRow = new Row();
            var labelCell = new Cell { DataType = CellValues.String, CellValue = new CellValue(totalLabel) };
            labelCell.StyleIndex = 2;
            totalRow.Append(labelCell);

            // Используем .Skip(1), чтобы пропустить первую колонку
            var emptyCells = headers.Skip(1).Select((h, index) =>
            {
                var cell = new Cell();

                // Если передан массив итоговых значений, заполняем ячейки
                if (totalValues != null && index < totalValues.Length && totalValues[index] != null)
                {
                    var val = totalValues[index];
                    if (val is int || val is double || val is decimal)
                    {
                        cell.DataType = CellValues.Number;
                        cell.CellValue = new CellValue(val.ToString());
                    }
                    else
                    {
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(val.ToString());
                    }
                }

                cell.StyleIndex = 2; // Жирный стиль
                return cell;
            });
            totalRow.Append(emptyCells);
            _rows.Add(totalRow);
        }
    }

    public void Save(string filePath)
    {
        using (SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
        {
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet(); // <--- ВЫЗОВ МЕТОДА
            stylesPart.Stylesheet.Save();

            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet(new SheetData());

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
            sheets.Append(sheet);

            SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
            foreach (var row in _rows) sheetData.AppendChild(row);

            var columns = new Columns();
            for (int i = 0; i < 10; i++)
            {
                columns.Append(new Column { Min = (uint)(i + 1), Max = (uint)(i + 1), Width = 20, CustomWidth = true });
            }
            worksheetPart.Worksheet.InsertAt(columns, 0);

            workbookPart.Workbook.Save();
        }
    }

    // ИСПРАВЛЕННЫЙ МЕТОД (теперь он возвращает значение)
    private Stylesheet CreateStylesheet()
    {
        return new Stylesheet(
            new Fonts(
                new Font(new FontSize { Val = 12 }), // 0 - Обычный
                new Font(new FontSize { Val = 14 }, new Bold()), // 1 - Заголовок отчета
                new Font(new FontSize { Val = 12 }, new Bold()) // 2 - Жирный
            ),
            new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }), // 0
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }), // 1
                new Fill(new PatternFill(new ForegroundColor { Rgb = "D9E2F3" }) { PatternType = PatternValues.Solid }) // 2
            ),
            new Borders(
                new Border(), // 0 - Без границ
                new Border( // 1 - С границами
                    new LeftBorder(new Color { Rgb = "BFBFBF" }),
                    new RightBorder(new Color { Rgb = "BFBFBF" }),
                    new TopBorder(new Color { Rgb = "BFBFBF" }),
                    new BottomBorder(new Color { Rgb = "BFBFBF" }),
                    new DiagonalBorder())
            ),
            new CellFormats(
                new CellFormat { FontId = 0, FillId = 0, BorderId = 0 }, // 0
                new CellFormat { FontId = 1, FillId = 0, BorderId = 0 }, // 1
                new CellFormat { FontId = 2, FillId = 2, BorderId = 1, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center } }, // 2
                new CellFormat { FontId = 0, FillId = 0, BorderId = 1 } // 3
            )
        );
    }
}