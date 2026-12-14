using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>
    /// Anchors can stretch one control, but not several controls that stand side by side.
    /// This shares the width of the parent between them in the same proportion as in the
    /// designer, while the left and right margins stay the same.
    /// </summary>
    public static class ResponsiveLayout
    {
        public static void ShareWidth(Control parent, params Control[] controls)
        {
            int left = controls.Min(control => control.Left);
            int right = parent.ClientSize.Width - controls.Max(control => control.Right);
            double designWidth = parent.ClientSize.Width - left - right;
            var places = controls.Select(control => new
            {
                Control = control,
                Start = (control.Left - left) / designWidth,
                End = (control.Right - left) / designWidth
            }).ToArray();

            EventHandler arrange = (sender, e) =>
            {
                int width = Math.Max(0, parent.ClientSize.Width - left - right);
                foreach (var place in places)
                {
                    int start = left + (int)Math.Round(place.Start * width);
                    int end = left + (int)Math.Round(place.End * width);
                    place.Control.SetBounds(start, 0, end - start, 0, BoundsSpecified.X | BoundsSpecified.Width);
                }
            };
            parent.ClientSizeChanged += arrange;
        }

        /// <summary>Keeps a group of controls in the middle of an area of the parent.</summary>
        public static void KeepCentered(Control parent, Func<Size> getArea, params Control[] controls)
        {
            int left = controls.Min(control => control.Left);
            int top = controls.Min(control => control.Top);
            int width = controls.Max(control => control.Right) - left;
            int height = controls.Max(control => control.Bottom) - top;
            var places = controls.Select(control => new
            {
                Control = control,
                X = control.Left - left,
                Y = control.Top - top
            }).ToArray();

            EventHandler arrange = (sender, e) =>
            {
                int startX = Math.Max(0, (getArea().Width - width) / 2);
                int startY = Math.Max(0, (getArea().Height - height) / 2);
                foreach (var place in places)
                {
                    place.Control.SetBounds(startX + place.X, startY + place.Y, 0, 0, BoundsSpecified.Location);
                }
            };
            parent.ClientSizeChanged += arrange;
            arrange(parent, EventArgs.Empty);
        }
    }
}
