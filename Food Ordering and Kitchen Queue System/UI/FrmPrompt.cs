using System;
using System.Drawing;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System.UI
{
    /// <summary>A small window that asks for one value: a reason or a number.</summary>
    public class FrmPrompt : Form
    {
        private readonly Button btnOk;

        private FrmPrompt(string title, string question, Control input)
        {
            Text = title;
            Font = new Font("Georgia", 9F);
            BackColor = Color.FloralWhite;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(340, 138);

            var lblQuestion = new Label { Text = question, Location = new Point(18, 14), Size = new Size(304, 34) };
            input.Location = new Point(20, 52);
            input.Width = 300;

            btnOk = CreateButton("OK (Enter)", 20, Color.FromArgb(0, 64, 0), Color.White);
            Button btnCancel = CreateButton("Cancel (Esc)", 175, Color.White, Color.FromArgb(0, 64, 0));
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new[] { lblQuestion, input, btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        /// <summary>Returns null when the user cancels.</summary>
        public static string AskText(IWin32Window owner, string title, string question)
        {
            using (var textBox = new TextBox { MaxLength = 300 })
            using (var prompt = new FrmPrompt(title, question, textBox))
            {
                prompt.btnOk.Click += (sender, e) =>
                {
                    if (textBox.Text.Trim().Length == 0)
                    {
                        MessageBox.Show(prompt, "Please type an answer first.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBox.Focus();
                        return;
                    }
                    prompt.DialogResult = DialogResult.OK;
                };
                return prompt.ShowDialog(owner) == DialogResult.OK ? textBox.Text.Trim() : null;
            }
        }

        /// <summary>Returns null when the user cancels.</summary>
        public static decimal? AskNumber(IWin32Window owner, string title, string question, decimal maximum, decimal startValue)
        {
            using (var number = new NumericUpDown { DecimalPlaces = 2, Maximum = maximum, Value = Math.Min(startValue, maximum) })
            using (var prompt = new FrmPrompt(title, question, number))
            {
                prompt.btnOk.Click += (sender, e) => prompt.DialogResult = DialogResult.OK;
                return prompt.ShowDialog(owner) == DialogResult.OK ? number.Value : (decimal?)null;
            }
        }

        private static Button CreateButton(string text, int left, Color backColor, Color foreColor)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(left, 90),
                Size = new Size(145, 32),
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Georgia", 9F, FontStyle.Bold)
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(0, 64, 0);
            return button;
        }
    }
}
