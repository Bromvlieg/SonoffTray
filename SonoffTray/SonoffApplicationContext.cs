using System.Drawing.Text;
using System.Windows.Forms;
using SonoffTray.Forms;
using SonoffTray.Helpers;
using SonoffTray.Properties;

namespace SonoffTray
{
    internal class SonoffApplicationContext : ApplicationContext
    {
        private FormEdit? formEdit;
        private readonly NotifyIcon trayIcon;
        private readonly Config config = new();
        private readonly List<Device> devices = [];

        public SonoffApplicationContext()
        {
            trayIcon = new NotifyIcon()
            {
                Icon = IconHelper.BytesToIcon(Resources.icon),
                Visible = true
            };

            config.Load();
            devices = [.. config.devices.Select((x) => new Device(x))];

            RebuildTray();
        }

        public void RebuildTray()
        {
            if (trayIcon.ContextMenuStrip != null)
            {
                trayIcon.ContextMenuStrip.Dispose();
                trayIcon.ContextMenuStrip = null;
            }


            var strip = new ContextMenuStrip();
            strip.Items.Add(new ToolStripMenuItem("Edit", null, Edit));
            strip.Items.Add(new ToolStripSeparator());

            foreach (var dev in devices)
            {
                var entry = new ToolStripMenuItem($"[ ? ] {dev}", null, Device.OnTogglePowerClick)
                {
                    Tag = dev
                };

                dev.UpdateLabel(entry);
                strip.Items.Add(entry);
            }

            strip.Items.Add(new ToolStripSeparator());
            strip.Items.Add(new ToolStripMenuItem("Exit", null, Exit));

            strip.Font = FontHelper.Find("Consolas", strip.Font.Size);
            foreach (var itm in strip.Items) (itm as ToolStripItem)!.Font = strip.Font;

            trayIcon.ContextMenuStrip = strip;
        }

        void Exit(object? sender, EventArgs e)
        {
            trayIcon.Visible = false;
            trayIcon.Dispose();

            Application.Exit();
        }

        void Edit(object? sender, EventArgs e)
        {
            if (formEdit != null)
            {
                formEdit.BringToFront();
                formEdit.Focus();
                return;
            }

            formEdit = new FormEdit(config, devices);
            formEdit.FormClosed += (_, __) =>
            {
                formEdit = null;
                RebuildTray();
            };

            formEdit.Show();
        }
    }
}
