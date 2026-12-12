using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using SpreadsheetFont = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace AutoService.Reports.Builders
{
    public class ExcelBuilder
    {
        private readonly List<(string[] Values, uint StyleIndex)> _rows = new();
        private int _expectedColumnCount;

        // Индексы стилей в Stylesheet:
        // 0 - обычный без границ
        // 1 - заголовок документа (жирный, крупный)
        // 2 - шапка таблицы (жирный, с границами, по центру)
        // 3 - обычная ячейка таблицы (с границами)
        // 4 - строка "Итого" (жирный, с границами, с переносом текста)

        public ExcelBuilder AddTitle(string title)
        {
            _rows.Add((new[] { title }, 1));
            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            _rows.Add((new[] { text }, 0));
            return this;
        }

        public ExcelBuilder AddSpacer()
        {
            _rows.Add((Array.Empty<string>(), 0));
            return this;
        }

        public ExcelBuilder AddTable(string[] headers, List<string[]> dataRows)
        {
            if (headers == null || headers.Length == 0)
                throw new ArgumentException("Заголовки таблицы не могут быть пустыми.");

            _expectedColumnCount = headers.Length;
            _rows.Add((headers, 2));

            foreach (var row in dataRows)
            {
                if (row.Length != _expectedColumnCount)
                {
                    throw new InvalidOperationException(
                        $"Несовпадение количества колонок: ожидалось {_expectedColumnCount}, получено {row.Length}.");
                }
                _rows.Add((row, 3));
            }

            return this;
        }

        public ExcelBuilder AddTotalRow(string[] totalValues)
        {
            if (_expectedColumnCount > 0 && totalValues.Length != _expectedColumnCount)
            {
                throw new InvalidOperationException(
                    $"Строка Итого должна содержать {_expectedColumnCount} колонок.");
            }
            _rows.Add((totalValues, 4));
            return this;
        }

        public void Save(string filePath)
        {
            using var spreadsheet = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheet.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();

            var columns = new Columns();
            int maxCols = _rows.Count > 0 ? _rows.Max(r => r.Values.Length) : 1;
            for (uint i = 1; i <= maxCols; i++)
            {
                columns.Append(new Column { Min = i, Max = i, Width = 26, CustomWidth = true });
            }

            worksheetPart.Worksheet = new Worksheet(columns, sheetData);

            uint rowIndex = 1;
            foreach (var (values, styleIndex) in _rows)
            {
                var row = new Row { RowIndex = rowIndex };
                for (int col = 0; col < values.Length; col++)
                {
                    string cellRef = GetColumnName(col) + rowIndex;
                    string val = values[col] ?? string.Empty;

                    if (styleIndex >= 3 && decimal.TryParse(val, out decimal numVal))
                    {
                        row.Append(new Cell
                        {
                            CellReference = cellRef,
                            DataType = CellValues.Number,
                            CellValue = new CellValue(numVal.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                            StyleIndex = styleIndex
                        });
                    }
                    else
                    {
                        row.Append(new Cell
                        {
                            CellReference = cellRef,
                            DataType = CellValues.String,
                            CellValue = new CellValue(val),
                            StyleIndex = styleIndex
                        });
                    }
                }
                sheetData.Append(row);
                rowIndex++;
            }

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });

            workbookPart.Workbook.Save();
        }

        private static string GetColumnName(int index)
        {
            string name = string.Empty;
            while (index >= 0)
            {
                name = (char)('A' + index % 26) + name;
                index = index / 26 - 1;
            }
            return name;
        }

        private static Stylesheet CreateStylesheet()
        {
            return new Stylesheet(
                new Fonts(
                    new SpreadsheetFont(new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
                    new SpreadsheetFont(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Arial" }),
                    new SpreadsheetFont(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" })
                ),
                new Fills(
                    new Fill(new PatternFill { PatternType = PatternValues.None }),
                    new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
                ),
                new Borders(
                    new Border(),
                    new Border(
                        new LeftBorder { Style = BorderStyleValues.Thin },
                        new RightBorder { Style = BorderStyleValues.Thin },
                        new TopBorder { Style = BorderStyleValues.Thin },
                        new BottomBorder { Style = BorderStyleValues.Thin }
                    )
                ),
                new CellFormats(
                    new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                    new CellFormat { FontId = 1, FillId = 0, BorderId = 0 },
                    new CellFormat
                    {
                        FontId = 2,
                        FillId = 0,
                        BorderId = 1,
                        ApplyFont = true,
                        ApplyBorder = true,
                        Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
                    },
                    new CellFormat
                    {
                        FontId = 0,
                        FillId = 0,
                        BorderId = 1,
                        ApplyFont = true,
                        ApplyBorder = true,
                        Alignment = new Alignment { Vertical = VerticalAlignmentValues.Center, WrapText = true }
                    },
                    new CellFormat
                    {
                        FontId = 2,
                        FillId = 0,
                        BorderId = 1,
                        ApplyFont = true,
                        ApplyBorder = true,
                        Alignment = new Alignment { Vertical = VerticalAlignmentValues.Center, WrapText = true }
                    }
                )
            );
        }
    }
}
