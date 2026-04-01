using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SonoffTray.Interfaces;

namespace SonoffTray
{
    public enum DeviceState
    {
        Unknown,
        On,
        Off,
    }

    internal class Device
    {
        public string name { get { return ToString(); } }

        public DeviceConfig config;
        private static readonly HttpClient httpClient = new();

        public Device()
        {
            config = new DeviceConfig()
            {
                ip = "127.0.0.1",
                name = "New Device"
            };
        }

        public Device(DeviceConfig config)
        {
            this.config = config;
        }

        public async Task<bool> TogglePower()
        {
            const string cmd = "cm?cmnd=Power%20TOGGLE";

            try
            {
                await httpClient.GetStringAsync($"http://{config.ip}/{cmd}");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<DeviceState> IsOn()
        {
            const string cmd = "ay";

            try
            {
                var ret = await httpClient.GetStringAsync($"http://{config.ip}/{cmd}");
                var filtered = Regex.Replace(ret, "<[^>]*>", "");
                return filtered.Trim().EndsWith("ON") ? DeviceState.On : DeviceState.Off;
            }
            catch
            {
                return DeviceState.Unknown;
            }
        }

        public async void UpdateLabel(ToolStripItem label)
        {
            var state = await IsOn() switch
            {
                DeviceState.Unknown => "???",
                DeviceState.On => " ON",
                DeviceState.Off => "OFF",
                _ => throw new NotImplementedException(),
            };

            label.Text = $"[{state}] {this}";
        }

        public static async void OnTogglePowerClick(object? sender, EventArgs e)
        {
            var itm = sender as ToolStripItem;
            if (itm == null) return;

            var device = itm.Tag as Device;
            if (device == null) return;

            var state = await device.IsOn();
            if (state == DeviceState.Unknown)
            {
                MessageBox.Show($"Failed to contact Sonoff device at `{device.config.ip}:80`");
                return;
            }

            if (state == DeviceState.On)
            {
                var result = MessageBox.Show($"Are you sure you want to turn `{device}` off?", "SonoffTray", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No) return;
            }

            if (await device.TogglePower())
            {
                device.UpdateLabel(itm);
            }
        }

        public override string ToString()
        {
            string[] ipParts = config.ip.Split('.', 4);
            if (ipParts.Length != 4) return config.name;

            return $"[{String.Join('.', ipParts.Select((x) => x.PadLeft(3, ' ')))}] {config.name}";
        }
    }
}
