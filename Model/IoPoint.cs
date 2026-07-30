using KJF_Xiaoman2.Common;

namespace KJF_Xiaoman2.Model
{
    public class IoPoint
    {
        public string PointName { get; set; } = string.Empty;
        public ushort Address { get; set; }
        public IoType IoType { get; set; }
        public bool Value { get; set; }
        public bool IsReverse { get; set; } // 硬件常闭信号反转
    }
}