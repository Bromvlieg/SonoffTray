using System.Text.Json;
using SonoffTray.Interfaces;

namespace SonoffTray
{
    internal class Config
    {
        public List<DeviceConfig> devices = [];

        private string configFile;
        private readonly JsonSerializerOptions options = new()
        {
            IncludeFields = true,
            WriteIndented = true
        };

        public Config()
        {
            configFile = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath) ?? "", "config.json");
        }

        public void Save()
        {
            File.WriteAllText(configFile, JsonSerializer.Serialize(devices, options));
        }

        public void StoreDevices(List<Device> devices)
        {
            this.devices = [.. devices.Select((x) => x.config)];
        }

        public void Load()
        {
            if (!File.Exists(configFile)) return;

            var json = File.ReadAllText(configFile);
            List<DeviceConfig>? devices = JsonSerializer.Deserialize<List<DeviceConfig>>(json);
            if (devices == null) return;

            this.devices = devices;
        }
    }
}
