using KJF_Xiaoman2.Model;
using System.Collections.Generic;
using System.Linq;

namespace KJF_Xiaoman2.ModbusCore
{
    public class ModbusDeviceManager
    {
        private readonly Dictionary<string, ModbusHelper> _deviceDict = new Dictionary<string, ModbusHelper>();

        public void AddDevice(ModbusDeviceCfg cfg)
        {
            if (_deviceDict.ContainsKey(cfg.DeviceId)) return;
            _deviceDict.Add(cfg.DeviceId, new ModbusHelper(cfg));
        }

        public ModbusHelper GetDevice(string deviceId)
        {
            _deviceDict.TryGetValue(deviceId, out var dev);
            return dev;
        }

        public void ConnectAll()
        {
            foreach (var dev in _deviceDict.Values) dev.Connect();
        }

        public void DisconnectAll()
        {
            foreach (var dev in _deviceDict.Values) dev.Disconnect();
            _deviceDict.Clear();
        }

        public List<ModbusHelper> GetAllDevices() => _deviceDict.Values.ToList();
    }
}