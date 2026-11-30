using System.Drawing;
using System.Windows.Forms;

namespace Shop.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new Form
        {
            Text = "Shop Desktop",
            ClientSize = new Size(440, 180),
            StartPosition = FormStartPosition.CenterScreen
        };
        var label = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "Shop Desktop 1.0.0" + Environment.NewLine + "Учебный дистрибутив",
            Font = new Font("Segoe UI", 15)
        };
        form.Controls.Add(label);
        Application.Run(form);
    }
}