using System.Drawing;
using System.Windows.Forms;

namespace JObjectVisualizer
{
    /// <summary>Resizable window with read-only, selectable text. Esc closes it.</summary>
    internal sealed class TextForm : Form
    {
        public TextForm(string text)
        {
            Text = "JObject Visualizer";
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterParent;
            ShowIcon = false;
            ShowInTaskbar = false;
            KeyPreview = true;

            var textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                WordWrap = false,
                ScrollBars = ScrollBars.Both,
                MaxLength = 0,
                BackColor = SystemColors.Window,
                Font = new Font("Consolas", 10F),
                // A Linux debuggee sends \n, which a TextBox does not show as a line break.
                Text = text.Replace("\r\n", "\n").Replace("\n", "\r\n"),
            };
            Controls.Add(textBox);
            Shown += (_, __) => textBox.Select(0, 0);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }

            base.OnKeyDown(e);
        }
    }
}
