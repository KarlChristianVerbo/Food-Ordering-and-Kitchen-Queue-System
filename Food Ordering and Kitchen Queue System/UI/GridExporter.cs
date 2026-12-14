using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>Saves a report grid as CSV or prints it.</summary>
    public static class GridExporter
    {
        public static void SaveCsv(DataGridView grid, string path)
        {
            var lines = new List<string> { ToCsvLine(grid.Columns.Cast<DataGridViewColumn>().Select(column => column.HeaderText)) };
            lines.AddRange(grid.Rows.Cast<DataGridViewRow>()
                .Select(row => ToCsvLine(row.Cells.Cast<DataGridViewCell>().Select(cell => Convert.ToString(cell.Value)))));

            // The BOM tells Excel that the file is UTF-8, so the peso sign is shown correctly.
            File.WriteAllLines(path, lines, new UTF8Encoding(true));
        }

        public static void ShowPrintPreview(IWin32Window owner, DataGridView grid, string title, string subtitle)
        {
            using (var document = new PrintDocument { DocumentName = title })
            using (var preview = new PrintPreviewDialog { Document = document, Width = 900, Height = 700 })
            {
                int nextRow = 0;
                document.DefaultPageSettings.Landscape = true;
                document.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
                document.BeginPrint += (sender, e) => nextRow = 0;
                document.PrintPage += (sender, e) => nextRow = PrintRows(e, grid, title, subtitle, nextRow);
                preview.ShowDialog(owner);
            }
        }

        private static int PrintRows(PrintPageEventArgs e, DataGridView grid, string title, string subtitle, int nextRow)
        {
            const int RowHeight = 24;
            using (var titleFont = new Font("Georgia", 14F, FontStyle.Bold))
            using (var headerFont = new Font("Georgia", 9F, FontStyle.Bold))
            using (var font = new Font("Georgia", 9F))
            using (var format = new StringFormat(StringFormatFlags.NoWrap)
                { Trimming = StringTrimming.EllipsisCharacter, LineAlignment = StringAlignment.Center })
            {
                float y = e.MarginBounds.Top;
                e.Graphics.DrawString(title, titleFont, Brushes.Black, e.MarginBounds.Left, y);
                y += 28;
                e.Graphics.DrawString(subtitle, font, Brushes.Black, e.MarginBounds.Left, y);
                y += 28;

                float columnWidth = (float)e.MarginBounds.Width / grid.Columns.Count;
                Action<IEnumerable<string>, Font> drawRow = (values, rowFont) =>
                {
                    float x = e.MarginBounds.Left;
                    foreach (string value in values)
                    {
                        e.Graphics.DrawString(value, rowFont, Brushes.Black, new RectangleF(x, y, columnWidth - 4, RowHeight), format);
                        x += columnWidth;
                    }
                    y += RowHeight;
                    e.Graphics.DrawLine(Pens.LightGray, e.MarginBounds.Left, y, e.MarginBounds.Right, y);
                };

                drawRow(grid.Columns.Cast<DataGridViewColumn>().Select(column => column.HeaderText), headerFont);
                while (nextRow < grid.Rows.Count && y + RowHeight <= e.MarginBounds.Bottom)
                {
                    drawRow(grid.Rows[nextRow].Cells.Cast<DataGridViewCell>().Select(cell => Convert.ToString(cell.Value)), font);
                    nextRow++;
                }
            }
            e.HasMorePages = nextRow < grid.Rows.Count;
            return nextRow;
        }

        private static string ToCsvLine(IEnumerable<string> values)
        {
            return string.Join(",", values.Select(value => "\"" + value.Replace("\"", "\"\"") + "\""));
        }
    }
}
