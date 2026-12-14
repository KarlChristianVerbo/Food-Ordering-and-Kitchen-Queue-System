using System;
using System.Drawing;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>Small visual behaviors shared by all screens.</summary>
    public static class VisualStyle
    {
        private const float SmallestFontSize = 8F;

        /// <summary>Makes the colored buttons gray while they cannot be used.</summary>
        public static void GrayDisabledButtons(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button button)
                {
                    GrayWhenDisabled(button);
                }
                GrayDisabledButtons(control);
            }
        }

        /// <summary>Uses a smaller font when a long amount does not fit in its card.</summary>
        public static void ShrinkToFit(Label label)
        {
            Font normalFont = label.Font;
            EventHandler fit = (sender, e) =>
            {
                int width = label.Parent.ClientSize.Width - label.Left - 4;
                float size = normalFont.Size;
                while (size > SmallestFontSize && MeasureWidth(label.Text, normalFont, size) > width)
                {
                    size--;
                }
                if (label.Font.Size != size)
                {
                    label.Font = new Font(normalFont.FontFamily, size, normalFont.Style);
                }
            };
            label.TextChanged += fit;
            label.Parent.ClientSizeChanged += fit;
        }

        private static int MeasureWidth(string text, Font normalFont, float size)
        {
            using (var font = new Font(normalFont.FontFamily, size, normalFont.Style))
            {
                return TextRenderer.MeasureText(text, font).Width;
            }
        }

        private static void GrayWhenDisabled(Button button)
        {
            Color normalColor = button.BackColor;
            EventHandler update = (sender, e) => button.BackColor = button.Enabled ? normalColor : Color.Gainsboro;
            button.EnabledChanged += update;
            update(button, EventArgs.Empty);
        }
    }
}
