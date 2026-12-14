using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>
    /// Divides the width of a grid so short values, such as prices and order numbers, are
    /// never cut off. Only the columns with long text become smaller when there is no space.
    /// </summary>
    public static class ColumnFitter
    {
        private const int HeaderPadding = 14;
        private const int SmallestWidth = 5;

        public static void Fit(DataGridView grid)
        {
            List<DataGridViewColumn> columns = grid.Columns.Cast<DataGridViewColumn>().Where(column => column.Visible).ToList();
            int remainingWidth = grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
            if (columns.Count == 0 || remainingWidth < columns.Count * 10)
            {
                return;
            }

            DataGridViewColumn firstText = columns.First(column => !(column is DataGridViewImageColumn));

            // Pictures, order numbers and amounts come first. After them the smallest columns, so what
            // they do not use goes to the wider ones.
            var neededWidths = columns.Select(column => new
            {
                Column = column,
                Width = GetNeededWidth(grid, column),
                IsEssential = column == firstText || column is DataGridViewImageColumn || IsAmount(grid, column)
            }).OrderByDescending(needed => needed.IsEssential).ThenBy(needed => needed.Width).ToList();

            foreach (DataGridViewColumn column in columns)
            {
                column.MinimumWidth = SmallestWidth;
            }

            int remainingColumns = neededWidths.Count;
            foreach (var needed in neededWidths)
            {
                int fairShare = remainingWidth / remainingColumns;
                int width = Math.Min(needed.Width, needed.IsEssential ? fairShare * 3 / 2 : fairShare);
                
                // The columns fill the grid in proportion to their weight, so the width is the weight.
                needed.Column.FillWeight = Math.Max(SmallestWidth, width);
                remainingWidth -= width;
                remainingColumns--;
            }
        }

        private static bool IsAmount(DataGridView grid, DataGridViewColumn column)
        {
            return grid.Rows.Count > 0 && grid.Rows[0].Cells[column.Index].Value is string text && text.StartsWith(Money.Symbol);
        }

        private static int GetNeededWidth(DataGridView grid, DataGridViewColumn column)
        {
            int cells = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.DisplayedCellsExceptHeader, true);
            int header = column.HeaderText.Split(' ')
                .Max(word => TextRenderer.MeasureText(word, grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font).Width);
            return Math.Max(cells, header + HeaderPadding);
        }
    }
}
