using System.Collections.Generic;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace AutoService.Reports.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder()
        {
            _document = new Document();
            _document.Styles["Normal"]!.Font.Name = "Arial";
            _document.Styles["Normal"]!.Font.Size = 11;

            _section = _document.AddSection();
        }

        public PdfBuilder AddTitle(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.Font.Name = "Arial";
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.5);
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.Font.Name = "Arial";
            paragraph.Format.Font.Size = 11;
            paragraph.Format.SpaceAfter = Unit.FromCentimeter(0.3);
            return this;
        }

        public PdfBuilder AddPieChart(string chartTitle, Dictionary<string, double> data)
        {
            if (data == null || data.Count == 0)
            {
                AddText("Нет данных для построения диаграммы.");
                return this;
            }

            AddText(chartTitle);

            var chart = new Chart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(11);

            var series = chart.SeriesCollection.AddSeries();
            series.HasDataLabel = true;
            series.DataLabel.Type = DataLabelType.Value;
            series.DataLabel.Position = DataLabelPosition.OutsideEnd;

            var xSeries = chart.XValues.AddXSeries();

            foreach (var item in data)
            {
                series.Add(item.Value);
                xSeries.Add($"{item.Key} ({item.Value})");
            }

            // Легенда справа
            chart.RightArea.AddLegend();
            chart.RightArea.Width = Unit.FromCentimeter(6);

            _section.Add(chart);
            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer();
            renderer.Document = _document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}
