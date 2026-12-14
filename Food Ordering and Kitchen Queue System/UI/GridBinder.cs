using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>
    /// Shows a list of objects in a grid. The selected row and the scroll position stay the
    /// same when the list is refreshed.
    /// </summary>
    public class GridBinder<T> where T : class
    {
        private readonly DataGridView grid;
        private readonly Func<T, object> getKey;
        private readonly Func<T, object[]> getValues;
        private bool isFilling;

        public GridBinder(DataGridView grid, Func<T, object> getKey, Func<T, object[]> getValues)
        {
            this.grid = grid;
            this.getKey = getKey;
            this.getValues = getValues;
            grid.StandardTab = true;
            grid.SizeChanged += (sender, e) => ColumnFitter.Fit(grid);
            grid.SelectionChanged += (sender, e) =>
            {
                if (!isFilling)
                {
                    SelectedChanged?.Invoke(this, EventArgs.Empty);
                }
            };
        }

        public event EventHandler SelectedChanged;

        /// <summary>Selects the first row when nothing was selected before.</summary>
        public bool SelectFirst { get; set; }

        /// <summary>Optional colors for a row.</summary>
        public Action<DataGridViewRow, T> StyleRow { get; set; }

        public T Selected => grid.SelectedRows.Count == 0 ? null : grid.SelectedRows[0].Tag as T;

        public void Fill(IEnumerable<T> items)
        {
            object selectedKey = Selected == null ? null : getKey(Selected);
            int firstRow = grid.FirstDisplayedScrollingRowIndex;

            isFilling = true;
            grid.SuspendLayout();
            try
            {
                grid.Rows.Clear();
                DataGridViewRow rowToSelect = null;
                foreach (T item in items)
                {
                    DataGridViewRow row = grid.Rows[grid.Rows.Add(getValues(item))];
                    row.Tag = item;
                    StyleRow?.Invoke(row, item);
                    if (Equals(getKey(item), selectedKey))
                    {
                        rowToSelect = row;
                    }
                }

                grid.ClearSelection();
                if (rowToSelect == null && SelectFirst && grid.Rows.Count > 0)
                {
                    rowToSelect = grid.Rows[0];
                }
                grid.CurrentCell = rowToSelect?.Cells[0];
                if (rowToSelect != null)
                {
                    rowToSelect.Selected = true;
                }
                if (firstRow >= 0 && firstRow < grid.Rows.Count)
                {
                    grid.FirstDisplayedScrollingRowIndex = firstRow;
                }
                ColumnFitter.Fit(grid);
            }
            finally
            {
                grid.ResumeLayout();
                isFilling = false;
            }
            SelectedChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Updates the rows that are already shown, for example the elapsed time.</summary>
        public void RefreshRows()
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                var item = (T)row.Tag;
                row.SetValues(getValues(item));
                StyleRow?.Invoke(row, item);
            }
        }

        public void ClearSelection()
        {
            grid.CurrentCell = null;
            grid.ClearSelection();
        }
    }
}
