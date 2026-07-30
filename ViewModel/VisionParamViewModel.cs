using System.ComponentModel;
using System.Runtime.CompilerServices;
using KJF_Xiaoman2.ModbusCore;
using KJF_Xiaoman2.Service;

namespace KJF_Xiaoman2.ViewModel
{
    public class VisionParamViewModel : INotifyPropertyChanged
    {
        private readonly ModbusHelper _modbus;
        private readonly DevicePollService _poll;
        public VisionParamViewModel(ModbusHelper modbus, DevicePollService poll)
        {
            _modbus = modbus;
            _poll = poll;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}