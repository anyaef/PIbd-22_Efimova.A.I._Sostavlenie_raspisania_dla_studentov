using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Collections.Generic;
using System.Linq;
using Color = DocumentFormat.OpenXml.Wordprocessing.Color;

namespace ProjectSchedule.Reports.Builders;

public class WordBuilder
{
    private Body _body = new Body();

    public void AddTitle(string text)
    {
        var paragraph = new Paragraph();
        paragraph.ParagraphProperties = new ParagraphProperties(
            new Justification() { Val = JustificationValues.Center },
            new SpacingBetweenLines() { After = "200", Before = "200" });

        var run = new Run(new Text(text));
        // ИСПОЛЬЗОВАНИЕ .First()
        var firstRun = paragraph.Descendants<Run>().FirstOrDefault();
        if (firstRun != null)
        {
            firstRun.PrependChild(new RunProperties(new Bold(), new FontSize() { Val = "32" }, new Color() { Val = "2F5496" }));
        }
        else
        {
            run.PrependChild(new RunProperties(new Bold(), new FontSize() { Val = "32" }, new Color() { Val = "2F5496" }));
            paragraph.Append(run);
        }

        _body.Append(paragraph);
    }

    public void AddText(string text)
    {
        var paragraph = new Paragraph(new Run(new Text(text)));
        paragraph.ParagraphProperties = new ParagraphProperties(new SpacingBetweenLines() { After = "100" });
        _body.Append(paragraph);
    }

    public void AddTable<T>(IEnumerable<T> data, string[] headers, string[] propertyNames)
    {
        var table = new Table();
        table.AppendChild(new TableProperties(new TableBorders(
            new TopBorder() { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
            new BottomBorder() { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
            new LeftBorder() { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
            new RightBorder() { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
            new InsideHorizontalBorder() { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
            new InsideVerticalBorder() { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" }
        )
        { }, new TableWidth() { Width = "5000", Type = TableWidthUnitValues.Pct }));

        // ИСПОЛЬЗОВАНИЕ .Select()
        var headerRow = new TableRow();
        var headerCells = headers.Select(header =>
        {
            var cell = new TableCell();
            cell.AppendChild(new TableCellProperties(new Shading() { Fill = "D9E2F3", Val = ShadingPatternValues.Clear }));
            var paragraph = new Paragraph(new Run(new Text(header)));
            paragraph.ParagraphProperties = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });
            paragraph.Descendants<Run>().First().PrependChild(new RunProperties(new Bold()));
            cell.Append(paragraph);
            return cell;
        });
        headerRow.Append(headerCells);
        table.Append(headerRow);

        foreach (var item in data)
        {
            var row = new TableRow();
            // ИСПОЛЬЗОВАНИЕ .Select()
            var cells = propertyNames.Select(propName =>
            {
                var propValue = item.GetType().GetProperty(propName)?.GetValue(item, null)?.ToString() ?? "";
                var cell = new TableCell(new Paragraph(new Run(new Text(propValue))));
                cell.AppendChild(new TableCellProperties(new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }));
                return cell;
            });
            row.Append(cells);
            table.Append(row);
        }

        _body.Append(table);
        _body.Append(new Paragraph(new Run(new Text(""))));
    }

    // НОВЫЙ МЕТОД С ИСПОЛЬЗОВАНИЕМ .Where() И .GroupBy()
    public void AddGroupedTable<T>(IEnumerable<T> data, string groupPropertyName, string title)
    {
        // 1. Where - фильтруем данные (например, исключаем пустые значения)
        var filteredData = data.Where(item =>
        {
            var val = item.GetType().GetProperty(groupPropertyName)?.GetValue(item, null);
            return val != null && !string.IsNullOrWhiteSpace(val.ToString());
        });

        // 2. GroupBy - группируем по выбранному свойству
        var groupedData = filteredData.GroupBy(item =>
            item.GetType().GetProperty(groupPropertyName)?.GetValue(item, null)?.ToString());

        AddTitle(title);

        foreach (var group in groupedData)
        {
            AddText($"Группа: {group.Key} (Количество: {group.Count()})");

            // Выводим таблицу для каждой группы
            AddTable(group.ToList(),
                new[] { "Название", "Количество студентов" },
                new[] { "Name", "Size" });
        }
    }

    public void Save(string filePath)
    {
        using var wordDocument = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = new Document(_body, new SectionProperties(
            new PageSize() { Orient = PageOrientationValues.Portrait, Width = 11906, Height = 16838 },
            new PageMargin() { Top = 1134, Right = 850, Bottom = 1134, Left = 850 }
        ));
        mainPart.Document.Save();
    }
}