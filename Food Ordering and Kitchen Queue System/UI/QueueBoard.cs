using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>
    /// The "Preparing / Now Serving" board: order numbers that are being prepared on the left,
    /// and orders that are ready to be claimed on the right. Shown on the Kitchen page.
    /// Everything is drawn in code, so it scales to any size.
    /// </summary>
    public class QueueBoard : Control
    {
        private const int PreparingColumns = 2;
        // Numbers in Segoe UI all have the same height, which is easier to read from far away.
        private const string NumberFont = "Segoe UI";
        private static readonly TimeSpan BlinkTime = TimeSpan.FromSeconds(10);

        private static readonly Color Green = Color.FromArgb(0, 64, 0);
        private static readonly Color ServingRed = Color.FromArgb(200, 30, 30);

        private readonly Timer blinkTimer = new Timer { Interval = 500 };
        private readonly Dictionary<int, DateTime> readySince = new Dictionary<int, DateTime>();
        private List<string> preparing = new List<string>();
        private List<KeyValuePair<int, string>> serving = new List<KeyValuePair<int, string>>();
        private bool hasShownOrders;
        private bool blinkOn;

        public QueueBoard()
        {
            BackColor = Color.FloralWhite;
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(ControlStyles.Selectable, false);

            blinkTimer.Tick += (sender, e) =>
            {
                blinkOn = !blinkOn;
                if (IsBlinking())
                {
                    Invalidate();
                }
            };
            blinkTimer.Start();
        }

        /// <summary>Plays a chime when an order becomes ready.</summary>
        public bool PlaySound { get; set; } = true;

        /// <summary>Shows the footer line for customers. Off on the Kitchen page, where space is small.</summary>
        public bool ShowFooter { get; set; } = true;

        /// <summary>Shows the current orders. Called by the Kitchen window after every refresh.</summary>
        public void ShowOrders(IEnumerable<KitchenTicket> inKitchen, IEnumerable<KitchenTicket> ready)
        {
            preparing = inKitchen.OrderBy(ticket => ticket.ReceivedAt)
                .Select(ticket => ShortNumber(ticket.Order)).ToList();

            List<KitchenTicket> readyList = ready.OrderByDescending(ticket => ticket.ReadyAt).ToList();
            bool hasNewReady = false;
            foreach (KitchenTicket ticket in readyList)
            {
                if (!readySince.ContainsKey(ticket.TicketId))
                {
                    // Orders that were already ready when the board opened do not blink.
                    readySince[ticket.TicketId] = hasShownOrders ? DateTime.Now : DateTime.MinValue;
                    hasNewReady |= hasShownOrders;
                }
            }
            foreach (int gone in readySince.Keys.Except(readyList.Select(ticket => ticket.TicketId)).ToList())
            {
                readySince.Remove(gone);
            }
            serving = readyList.Select(ticket => new KeyValuePair<int, string>(ticket.TicketId, ShortNumber(ticket.Order))).ToList();

            if (hasNewReady && PlaySound)
            {
                SystemSounds.Asterisk.Play();
            }
            hasShownOrders = true;
            Invalidate();
        }

        /// <summary>ORD-0005 is shown as 0005, which is easier to read from far away.</summary>
        private static string ShortNumber(Order order)
        {
            string number = order.OrderNumber ?? string.Empty;
            int dash = number.LastIndexOf('-');
            return dash >= 0 ? number.Substring(dash + 1) : number;
        }

        private bool IsBlinking()
        {
            DateTime now = DateTime.Now;
            return readySince.Values.Any(since => now - since < BlinkTime + TimeSpan.FromSeconds(1));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                blinkTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            Rectangle area = ClientRectangle;
            if (area.Width < 50 || area.Height < 50)
            {
                return;
            }
            int headerHeight = Math.Max(36, area.Height / 9);
            int footerHeight = ShowFooter ? Math.Max(28, area.Height / 18) : 0;
            int dividerX = area.Width * 55 / 100;

            // Column headers.
            using (var headerBrush = new SolidBrush(Green))
            {
                g.FillRectangle(headerBrush, 0, 0, area.Width, headerHeight);
            }
            using (var headerFont = new Font("Georgia", headerHeight * 0.4f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                DrawCentered(g, "PREPARING", headerFont, Color.WhiteSmoke, new Rectangle(0, 0, dividerX, headerHeight));
                DrawCentered(g, "NOW SERVING", headerFont, Color.Gold, new Rectangle(dividerX, 0, area.Width - dividerX, headerHeight));
            }

            // Divider between the two columns.
            using (var dividerPen = new Pen(Green, Math.Max(3, area.Width / 300)))
            {
                g.DrawLine(dividerPen, dividerX, headerHeight, dividerX, area.Height - footerHeight);
            }

            var body = new Rectangle(0, headerHeight, area.Width, area.Height - headerHeight - footerHeight);
            DrawPreparing(g, new Rectangle(body.X, body.Y, dividerX, body.Height));
            DrawServing(g, new Rectangle(dividerX, body.Y, area.Width - dividerX, body.Height));

            if (ShowFooter)
            {
                using (var footerBrush = new SolidBrush(Green))
                {
                    g.FillRectangle(footerBrush, 0, area.Height - footerHeight, area.Width, footerHeight);
                }
                using (var footerFont = new Font("Georgia", footerHeight * 0.45f, FontStyle.Italic, GraphicsUnit.Pixel))
                {
                    DrawCentered(g, "OrderNamo  -  Please wait for your order number to appear under Now Serving.",
                        footerFont, Color.WhiteSmoke, new Rectangle(0, area.Height - footerHeight, area.Width, footerHeight));
                }
            }
        }

        private void DrawPreparing(Graphics g, Rectangle area)
        {
            int rows = Math.Max(1, area.Height / Math.Max(34, area.Height / 7));
            int capacity = rows * PreparingColumns;
            int rowHeight = area.Height / rows;
            int columnWidth = area.Width / PreparingColumns;

            List<string> shown = preparing.Count > capacity ? preparing.Take(capacity - 1).ToList() : preparing;
            using (var font = new Font(NumberFont, rowHeight * 0.55f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                for (int i = 0; i < shown.Count; i++)
                {
                    // Fill down the first column, then the second, like the boards in fast food places.
                    int column = i / rows;
                    int row = i % rows;
                    DrawCentered(g, shown[i], font, Color.FromArgb(40, 40, 40),
                        new Rectangle(area.X + column * columnWidth, area.Y + row * rowHeight, columnWidth, rowHeight));
                }
                if (preparing.Count > capacity)
                {
                    int i = capacity - 1;
                    DrawCentered(g, "+" + (preparing.Count - shown.Count) + " more", font, Color.DimGray,
                        new Rectangle(area.X + (i / rows) * columnWidth, area.Y + (i % rows) * rowHeight, columnWidth, rowHeight));
                }
            }
        }

        private void DrawServing(Graphics g, Rectangle area)
        {
            if (serving.Count == 0)
            {
                return;
            }

            // The newest ready order is shown biggest at the top; the others are listed below it.
            int topHeight = area.Height * 2 / 5;
            int restRows = Math.Max(1, (area.Height - topHeight) / Math.Max(34, area.Height / 8));
            int restRowHeight = (area.Height - topHeight) / restRows;
            const int columns = 2;
            int capacity = 1 + restRows * columns;
            int columnWidth = area.Width / columns;

            using (var bigFont = new Font(NumberFont, topHeight * 0.6f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var smallFont = new Font(NumberFont, restRowHeight * 0.6f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                for (int i = 0; i < serving.Count && i < capacity; i++)
                {
                    bool isNew = readySince.TryGetValue(serving[i].Key, out DateTime since)
                        && DateTime.Now - since < BlinkTime;
                    Color color = isNew && !blinkOn ? Color.Gold : ServingRed;
                    if (i == 0)
                    {
                        DrawCentered(g, serving[i].Value, bigFont, color, new Rectangle(area.X, area.Y, area.Width, topHeight));
                        continue;
                    }
                    int index = i - 1;
                    int column = index / restRows;
                    int row = index % restRows;
                    DrawCentered(g, serving[i].Value, smallFont, color, new Rectangle(
                        area.X + column * columnWidth, area.Y + topHeight + row * restRowHeight, columnWidth, restRowHeight));
                }
            }
        }

        private static void DrawCentered(Graphics g, string text, Font font, Color color, Rectangle bounds)
        {
            TextRenderer.DrawText(g, text, font, bounds, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }
}
