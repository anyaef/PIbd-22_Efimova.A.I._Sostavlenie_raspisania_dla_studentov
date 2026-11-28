using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using ProjectSchedule.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectSchedule.Reports.Builders;

public class PdfBuilder
{
    private Document _document = new Document();
    private Section _section;

    public PdfBuilder()
    {
        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
        _section.PageSetup.Orientation = MigraDoc.DocumentObjectModel.Orientation.Portrait;
        _document.Styles["Normal"].Font.Name = "Arial";
        _document.Styles["Normal"].Font.Size = 11;
    }

    public void AddTitle(string text)
    {
        var paragraph = _section.AddParagraph();
        paragraph.Format.Alignment = ParagraphAlignment.Center;
        paragraph.Format.SpaceAfter = "20pt";
        var formattedText = paragraph.AddFormattedText(text, TextFormat.Bold);
        formattedText.Font.Size = 18;
    }

    public void AddText(string text)
    {
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.SpaceAfter = "10pt";
    }

    public void AddTeacherWorkloadChart(IEnumerable<Schedule> allSchedules, DateTime targetDate)
    {
        var chartData = allSchedules
            .Where(s => s.Date.Date == targetDate)
            .GroupBy(s => s.TeacherName)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToDictionary(x => x.Name, x => x.Count);

        if (!chartData.Any())
        {
            AddText($"На {targetDate:dd.MM.yyyy} занятий нет.");
            return;
        }

        AddTitle("Отчет по загруженности преподавателей");
        AddText($"Дата: {targetDate:dd.MM.yyyy}");
        AddText($"Всего занятий за день: {chartData.Values.Sum()}");
        AddText("Распределение занятий по преподавателям:");

        AddPieChart("Занятия по преподавателям", chartData);
    }

    private void AddPieChart(string chartTitle, Dictionary<string, int> data)
    {
        var titlePara = _section.AddParagraph();
        titlePara.Format.Alignment = ParagraphAlignment.Center;
        titlePara.Format.SpaceBefore = "10pt";
        titlePara.Format.SpaceAfter = "10pt";
        titlePara.AddFormattedText(chartTitle, TextFormat.Bold);

        var chart = _section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(15);
        chart.Height = Unit.FromCentimeter(10);

        var series = chart.SeriesCollection.AddSeries();
        var values = data.Select(kvp => (double)kvp.Value).ToList();
        foreach (var val in values) series.Add(val);

        var xSeries = chart.XValues.AddXSeries();
        var categories = data.Select(kvp => kvp.Key).ToList();
        foreach (var cat in categories) xSeries.Add(cat);

        var legend = chart.RightArea.AddLegend();
        legend.Format.Font.Name = "Arial";
        legend.Format.Font.Size = 10;
    }

    public void Save(string filePath)
    {
        _document.UseCmykColor = false;
        var renderer = new PdfDocumentRenderer(true) { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }
}