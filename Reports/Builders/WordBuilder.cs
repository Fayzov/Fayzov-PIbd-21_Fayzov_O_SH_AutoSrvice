using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AutoService.Reports.Builders
{
    public class WordBuilder
    {
        private readonly List<OpenXmlElement> _elements = new();

        public WordBuilder AddTitle(string text)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "160", Before = "200" }
                ),
                new Run(
                    new RunProperties(
                        new Bold(),
                        new FontSize { Val = "28" }, // 14 pt
                        new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }
                    ),
                    new Text(text)
                )
            );
            _elements.Add(paragraph);
            return this;
        }

        public WordBuilder AddParagraph(string text)
        {
            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines { After = "120" }
                ),
                new Run(
                    new RunProperties(
                        new FontSize { Val = "24" }, // 12 pt
                        new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }
                    ),
                    new Text(text)
                )
            );
            _elements.Add(paragraph);
            return this;
        }

        public WordBuilder AddTable(List<string[]> rows, int[] columnWidths)
        {
            if (rows == null || rows.Count == 0)
                return this;

            var table = new Table();

            // Настройка границ таблицы
            var tblProps = new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 6 },
                    new BottomBorder { Val = BorderValues.Single, Size = 6 },
                    new LeftBorder { Val = BorderValues.Single, Size = 6 },
                    new RightBorder { Val = BorderValues.Single, Size = 6 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            );
            table.AppendChild(tblProps);

            var gridCols = columnWidths.Select(w => new GridColumn { Width = w.ToString() });
            table.AppendChild(new TableGrid(gridCols));

            var headerData = rows.First();
            var headerRow = CreateRow(headerData, columnWidths, isHeader: true);
            table.AppendChild(headerRow);

            var dataRows = rows.Skip(1).Select(r => CreateRow(r, columnWidths, isHeader: false));
            foreach (var row in dataRows)
            {
                table.AppendChild(row);
            }

            _elements.Add(table);
            return this;
        }

        private static TableRow CreateRow(string[] cellsData, int[] widths, bool isHeader)
        {
            var row = new TableRow();
            var cells = cellsData.Select((text, index) =>
            {
                int width = index < widths.Length ? widths[index] : 2000;
                var runProps = new RunProperties(
                    new FontSize { Val = "22" },
                    new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" }
                );
                if (isHeader)
                {
                    runProps.AppendChild(new Bold());
                }

                return new TableCell(
                    new TableCellProperties(
                        new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString() }
                    ),
                    new Paragraph(new Run(runProps, new Text(text ?? string.Empty)))
                );
            });

            foreach (var cell in cells)
            {
                row.AppendChild(cell);
            }
            return row;
        }

        public void Save(string filePath)
        {
            using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());

            foreach (var element in _elements)
            {
                mainPart.Document.Body!.AppendChild(element);
            }

            mainPart.Document.Save();
        }
    }
}
