using KJF_Xiaoman2.Common;

namespace KJF_Xiaoman2.Model
{
    public class ModbusDeviceCfg
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public ModbusType ModbusType { get; set; }
        // TCP参数
        public string Ip { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 502;
        // RTU串口
        public string ComPort { get; set; } = string.Empty;
        public int BaudRate { get; set; } = 9600;
        // 通讯参数
        public byte SlaveId { get; set; } = 1;
        public int TimeoutMs { get; set; } = 200;
        // 心跳配置
        public ushort HeartBeatRegAddr { get; set; } = 0;
        public int HeartBeatIntervalMs { get; set; } = 1000;
    }
}