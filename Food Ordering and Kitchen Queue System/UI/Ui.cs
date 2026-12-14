using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Models;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>One choice of a combo box: the text on the screen and the value behind it.</summary>
    public class Option<T>
    {
        public Option(string text, T value)
        {
            Text = text;
            Value = value;
        }

        public string Text { get; }
        public T Value { get; }

        public override string ToString()
        {
            return Text;
        }
    }

    /// <summary>Messages, error handling and combo boxes shared by all screens.</summary>
    public static class Ui
    {
        /// <summary>
        /// Runs an action of the user and shows a clear message when it fails.
        /// Returns true when the action was completed.
        /// </summary>
        public static bool Run(IWin32Window owner, Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception error)
            {
                ShowError(owner, error);
                return false;
            }
        }

        public static void ShowError(IWin32Window owner, Exception error)
        {
            if (error is BusinessRuleException)
            {
                MessageBox.Show(owner, error.Message, "Please check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (error is MySqlException)
            {
                MessageBox.Show(owner, "The database could not complete the action. Nothing was saved.\n\nDetails: " + error.Message,
                    "Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show(owner, "Something went wrong, but you can continue working.\n\nDetails: " + error.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ShowInfo(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, "OrderNamo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(IWin32Window owner, string question, string title)
        {
            return MessageBox.Show(owner, question, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void SetOptions<T>(ComboBox comboBox, IEnumerable<Option<T>> options)
        {
            comboBox.Items.Clear();
            comboBox.Items.AddRange(options.Cast<object>().ToArray());
            if (comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
            }
        }

        /// <summary>Fills a combo box with the values of an enum, after a first choice such as "All".</summary>
        public static void SetEnumFilter<T>(ComboBox comboBox, string allText) where T : struct
        {
            SetOptions(comboBox, new[] { new Option<T?>(allText, null) }.Concat(
                Enum.GetValues(typeof(T)).Cast<T>().Select(value => new Option<T?>(((Enum)(object)value).ToDisplay(), value))));
        }

        public static void SetEnumOptions<T>(ComboBox comboBox) where T : struct
        {
            SetOptions(comboBox, Enum.GetValues(typeof(T)).Cast<T>()
                .Select(value => new Option<T>(((Enum)(object)value).ToDisplay(), value)));
        }

        public static T GetValue<T>(ComboBox comboBox)
        {
            var option = comboBox.SelectedItem as Option<T>;
            return option == null ? default(T) : option.Value;
        }

        public static void SetValue<T>(ComboBox comboBox, T value)
        {
            comboBox.SelectedItem = comboBox.Items.Cast<Option<T>>()
                .FirstOrDefault(option => EqualityComparer<T>.Default.Equals(option.Value, value));
        }
    }
}
