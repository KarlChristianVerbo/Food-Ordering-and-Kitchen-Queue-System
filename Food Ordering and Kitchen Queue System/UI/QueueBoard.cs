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
        // Numbers in Segoe UI all have the same height, which is easier to read from far away.
        private const string NumberFont = "Segoe UI";
        private static readonly TimeSpan BlinkTime = TimeSpan.FromSeconds(10);

        private static readonly Color Green = Color.FromArgb(0, 64, 0);
        private static readonly Color ServingRed = Color.FromArgb(200, 30, 30);

        private readonly Timer blinkTimer = new Timer { Interval = 500 };
        private readonly Dictionary<int, DateTime> readySince = new Dictionary<int, DateTime>();
        private List<KeyValuePair<int, string>> preparing = new List<KeyValuePair<int, string>>();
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
            List<KitchenTicket> preparingList = inKitchen.OrderBy(ticket => ticket.PreparingAt ?? ticket.ReceivedAt).ToList();
            preparing = preparingList.Select(ticket => new KeyValuePair<int, string>(ticket.TicketId, ShortNumber(ticket.Order))).ToList();

            List<KitchenTicket> readyList = ready.OrderByDescending(ticket => ticket.ReadyAt).ToList();
            bool hasNewReady = TrackNewTickets(readyList, readySince);
            serving = readyList.Select(ticket => new KeyValuePair<int, string>(ticket.TicketId, ShortNumber(ticket.Order))).ToList();

            if (hasNewReady && PlaySound)
            {
                SystemSounds.Asterisk.Play();
            }
            hasShownOrders = true;
            Invalidate();
        }

        /// <summary>
        /// Remembers when each ticket first appeared in a column, so new ones blink.
        /// Returns true when a ticket is new since the last refresh.
        /// </summary>
        private bool TrackNewTickets(List<KitchenTicket> tickets, Dictionary<int, DateTime> since)
        {
            bool hasNew = false;
            foreach (KitchenTicket ticket in tickets)
            {
                if (!since.ContainsKey(ticket.TicketId))
                {
                    // Orders that were already there when the board opened do not blink.
                    since[ticket.TicketId] = hasShownOrders ? DateTime.Now : DateTime.MinValue;
                    hasNew |= hasShownOrders;
                }
            }
            foreach (int gone in since.Keys.Except(tickets.Select(ticket => ticket.TicketId)).ToList())
            {
                since.Remove(gone);
            }
            return hasNew;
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
            // Both columns are drawn the same way: the first number big, the others below it.
            DrawNumbers(g, new Rectangle(body.X, body.Y, dividerX, body.Height), preparing, null, Color.Black);
            DrawNumbers(g, new Rectangle(dividerX, body.Y, area.Width - dividerX, body.Height), serving, readySince, ServingRed);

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

        /// <summary>
        /// Draws one column of order numbers. The first one is shown biggest at the top
        /// (the oldest order in Preparing, the newest ready order in Now Serving);
        /// the others are listed below it in two columns. When since is given, new numbers blink
        /// red and gold (only Now Serving does this; Preparing passes null and never blinks).
        /// </summary>
        private void DrawNumbers(Graphics g, Rectangle area, List<KeyValuePair<int, string>> numbers, Dictionary<int, DateTime> since, Color numberColor)
        {
            if (numbers.Count == 0)
            {
                return;
            }

            int topHeight = area.Height * 2 / 5;
            int restRows = Math.Max(1, (area.Height - topHeight) / Math.Max(34, area.Height / 8));
            int restRowHeight = (area.Height - topHeight) / restRows;
            const int columns = 2;
            int capacity = 1 + restRows * columns;
            int columnWidth = area.Width / columns;
            // When there are too many, the last place says how many more are waiting.
            int shown = numbers.Count > capacity ? capacity - 1 : numbers.Count;

            using (var bigFont = new Font(NumberFont, topHeight * 0.6f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var smallFont = new Font(NumberFont, restRowHeight * 0.6f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                for (int i = 0; i < shown; i++)
                {
                    bool isNew = since != null && since.TryGetValue(numbers[i].Key, out DateTime firstSeen)
                        && DateTime.Now - firstSeen < BlinkTime;
                    Color color = isNew && !blinkOn ? Color.Gold : numberColor;
                    if (i == 0)
                    {
                        DrawCentered(g, numbers[i].Value, bigFont, color, new Rectangle(area.X, area.Y, area.Width, topHeight));
                        continue;
                    }
                    DrawCentered(g, numbers[i].Value, smallFont, color, RestCell(area, i, topHeight, restRows, restRowHeight, columnWidth));
                }
                if (numbers.Count > capacity)
                {
                    DrawCentered(g, "+" + (numbers.Count - shown) + " more", smallFont, Color.DimGray,
                        RestCell(area, capacity - 1, topHeight, restRows, restRowHeight, columnWidth));
                }
            }
        }

        private static Rectangle RestCell(Rectangle area, int i, int topHeight, int restRows, int restRowHeight, int columnWidth)
        {
            int index = i - 1;
            return new Rectangle(area.X + (index / restRows) * columnWidth,
                area.Y + topHeight + (index % restRows) * restRowHeight, columnWidth, restRowHeight);
        }

        private static void DrawCentered(Graphics g, string text, Font font, Color color, Rectangle bounds)
        {
            TextRenderer.DrawText(g, text, font, bounds, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }
}
